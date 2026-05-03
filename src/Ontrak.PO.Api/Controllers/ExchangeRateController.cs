using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ontrak.PO.Application.DTOs;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExchangeRateController : ControllerBase
{
    private static decimal _cachedRate;
    private static DateTime _cacheTimestamp;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);
    private const decimal DefaultRate = 25000m;

    [HttpGet]
    public async Task<ActionResult<ExchangeRateDto>> GetRate()
    {
        // Return cached rate if valid
        if (_cachedRate > 0 && DateTime.UtcNow - _cacheTimestamp < CacheDuration)
            return Ok(new ExchangeRateDto(_cachedRate, _cacheTimestamp));

        try
        {
            using var client = new HttpClient();
            var response = await client.GetFromJsonAsync<ExchangeRateApiResponse>(
                "https://api.exchangerate-api.com/v4/latest/USD");

            if (response?.Rates?.TryGetValue("VND", out var vndRate) == true && vndRate > 0)
            {
                _cachedRate = (decimal)vndRate;
                _cacheTimestamp = DateTime.UtcNow;
                return Ok(new ExchangeRateDto(_cachedRate, _cacheTimestamp));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exchange rate API error: {ex.Message}");
        }

        // Fallback to default rate
        return Ok(new ExchangeRateDto(DefaultRate, DateTime.UtcNow));
    }

    private record ExchangeRateApiResponse(Dictionary<string, double>? Rates);
}
