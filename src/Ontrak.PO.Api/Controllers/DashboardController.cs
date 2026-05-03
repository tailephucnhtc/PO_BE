using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ontrak.PO.Application.DTOs;
using Ontrak.PO.Application.Interfaces;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IPurchaseOrderRepository _poRepo;

    public DashboardController(IPurchaseOrderRepository poRepo) => _poRepo = poRepo;

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary([FromQuery] int? year)
    {
        var records = await _poRepo.AsQueryable().Include(p => p.Details).ToListAsync();

        // Financial filter: exclude drafts, samples, and returns
        var financialRecords = records.Where(r =>
        {
            if (r.DeliveryStatus == "Bản nháp" || r.DeliveryStatus == "Hàng mẫu" || r.DeliveryStatus == "Hàng đổi trả" ||
                r.PaymentStatus == "Hàng mẫu" || r.PaymentStatus == "Hàng đổi trả")
                return false;
            if (year.HasValue && r.OrderDate.HasValue)
                return r.OrderDate.Value.Year == year.Value;
            return true;
        }).ToList();

        // Count filter: include returns, exclude drafts
        var countRecords = records.Where(r =>
        {
            if (r.DeliveryStatus == "Bản nháp") return false;
            if (year.HasValue && r.OrderDate.HasValue)
                return r.OrderDate.Value.Year == year.Value;
            return true;
        }).ToList();

        var totalAmount = financialRecords.Sum(r => r.TotalAmountUsd);
        var paidAmount = financialRecords.Sum(r => r.PaidAmountUsd);
        var unpaidAmount = financialRecords.Sum(r => Math.Max(0, r.TotalAmountUsd - r.PaidAmountUsd));

        var totalCount = countRecords.Count;
        var now = DateTime.UtcNow;
        var thisMonthCount = countRecords.Count(r =>
            r.OrderDate.HasValue && r.OrderDate.Value.Year == now.Year && r.OrderDate.Value.Month == now.Month);

        var returnCount = countRecords.Count(r => r.DeliveryStatus == "Hàng đổi trả" || r.PaymentStatus == "Hàng đổi trả");
        var returnAmount = countRecords
            .Where(r => r.DeliveryStatus == "Hàng đổi trả" || r.PaymentStatus == "Hàng đổi trả")
            .Sum(r => r.Details?.Sum(d => d.TotalPrice) ?? 0);

        return Ok(new DashboardSummaryDto(totalAmount, paidAmount, unpaidAmount,
            totalCount, thisMonthCount, returnCount, returnAmount));
    }

    [HttpGet("monthly-totals")]
    public async Task<ActionResult<MonthlyTotalsDto>> GetMonthlyTotals([FromQuery] int? year, [FromQuery] int months = 12)
    {
        var allPOs = await _poRepo.AsQueryable().Include(p => p.Details).ToListAsync();
        var records = allPOs.Where(r =>
            r.DeliveryStatus != "Bản nháp" && r.DeliveryStatus != "Hàng mẫu" && r.DeliveryStatus != "Hàng đổi trả" &&
            r.PaymentStatus != "Hàng mẫu" && r.PaymentStatus != "Hàng đổi trả"
        ).ToList();

        var now = DateTime.UtcNow;
        var targetYear = year ?? now.Year;

        var buckets = Enumerable.Range(1, 12).Select(m => new
        {
            Key = $"{targetYear}-{m}",
            Label = m.ToString(),
            Total = 0m,
            Paid = 0m
        }).ToList();

        var bucketMap = buckets.ToDictionary(b => b.Key, b => (Total: b.Total, Paid: b.Paid));

        foreach (var r in records.Where(r => r.OrderDate.HasValue && r.OrderDate.Value.Year == targetYear))
        {
            var key = $"{r.OrderDate!.Value.Year}-{r.OrderDate.Value.Month}";
            if (bucketMap.ContainsKey(key))
            {
                var current = bucketMap[key];
                bucketMap[key] = (current.Total + r.TotalAmountUsd, current.Paid + r.PaidAmountUsd);
            }
        }

        var labels = Enumerable.Range(1, 12).Select(m => m.ToString()).ToList();
        var totals = labels.Select(l => Math.Round(bucketMap[$"{targetYear}-{l}"].Total, 2)).ToList();
        var paid = labels.Select(l => Math.Round(bucketMap[$"{targetYear}-{l}"].Paid, 2)).ToList();

        return Ok(new MonthlyTotalsDto(labels, totals, paid));
    }

    [HttpGet("payment-distribution")]
    public async Task<ActionResult<PaymentDistributionDto>> GetPaymentDistribution([FromQuery] int? year)
    {
        var allPOs = await _poRepo.AsQueryable().ToListAsync();
        var records = allPOs.Where(r =>
            r.DeliveryStatus != "Bản nháp" && r.DeliveryStatus != "Hàng mẫu" && r.DeliveryStatus != "Hàng đổi trả" &&
            r.PaymentStatus != "Hàng mẫu" && r.PaymentStatus != "Hàng đổi trả"
        );

        if (year.HasValue)
            records = records.Where(r => r.OrderDate.HasValue && r.OrderDate.Value.Year == year.Value);

        decimal paidTotal = 0, partialTotal = 0, unpaidTotal = 0;

        foreach (var r in records)
        {
            var remaining = Math.Max(0, r.TotalAmountUsd - r.PaidAmountUsd);

            if (r.PaymentStatus == "Đã thanh toán đủ")
                paidTotal += r.TotalAmountUsd;
            else if (r.PaymentStatus == "Thanh toán 1 phần")
            {
                partialTotal += r.PaidAmountUsd;
                unpaidTotal += remaining;
            }
            else
                unpaidTotal += remaining;
        }

        return Ok(new PaymentDistributionDto(
            ["Đã TT đủ", "TT 1 phần", "Chưa TT"],
            [paidTotal, partialTotal, unpaidTotal],
            ["#16a34a", "#f59e0b", "#ef4444"]
        ));
    }

    [HttpGet("product-stats")]
    public async Task<ActionResult<ProductStatsDto>> GetProductStats([FromQuery] int? year)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;
        var allPOs = await _poRepo.AsQueryable().Include(p => p.Details).ToListAsync();

        var statsMap = new Dictionary<string, int>();

        foreach (var po in allPOs.Where(r =>
            r.DeliveryStatus != "Bản nháp" && r.OrderDate.HasValue && r.OrderDate.Value.Year == targetYear))
        {
            if (po.Details == null) continue;
            
            foreach (var detail in po.Details)
            {
                var name = (detail.ProductName ?? "Unknown").Trim().ToUpper();
                if (!name.StartsWith("ONTRAK"))
                    name = $"ONTRAK {name}";
                else if (name.StartsWith("ONTRAK") && !name.StartsWith("ONTRAK "))
                    name = name.Replace("ONTRAK", "ONTRAK ").Trim();

                statsMap[name] = statsMap.GetValueOrDefault(name) + detail.Quantity;
            }
        }

        var sorted = statsMap.OrderByDescending(kv => kv.Value).ToList();

        return Ok(new ProductStatsDto(
            sorted.Select(s => s.Key).ToList(),
            sorted.Select(s => s.Value).ToList()
        ));
    }
}
