using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ontrak.PO.Application.DTOs;
using Ontrak.PO.Domain.Entities;
using Ontrak.PO.Persistence;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductTestController : ControllerBase
{
    private readonly OntrakPODbContext _context;

    public ProductTestController(OntrakPODbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductTestDto>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? keyword,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool? isViSai)
    {
        var query = _context.ProductTests.AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrEmpty(keyword))
            query = query.Where(t => t.ProductId.Contains(keyword));

        if (from.HasValue)
            query = query.Where(t => t.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(t => t.CreatedAt <= to.Value);

        if (isViSai.HasValue)
        {
            if (isViSai.Value)
                query = query.Where(t => !string.IsNullOrEmpty(t.ViSai));
            else
                query = query.Where(t => string.IsNullOrEmpty(t.ViSai));
        }

        var results = await query
            .OrderByDescending(t => t.CreatedAt)
            .Take(50000)
            .ToListAsync();

        return Ok(results.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<ProductTestDto>> Create([FromBody] CreateProductTestRequest request)
    {
        var entity = new ProductTest
        {
            ProductId = request.ProductId,
            LanId = request.LanId,
            JitterId = request.JitterId,
            Dw3000Id = request.Dw3000Id,
            ProductionSite = request.ProductionSite,
            Status = request.Status,
            ViSai = request.ViSai,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductTests.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(ToDto(entity));
    }

    [HttpPost("bulk")]
    public async Task<ActionResult<IEnumerable<ProductTestDto>>> CreateBulk([FromBody] List<CreateProductTestRequest> requests)
    {
        var entities = requests.Select(request => new ProductTest
        {
            ProductId = request.ProductId,
            LanId = request.LanId,
            JitterId = request.JitterId,
            Dw3000Id = request.Dw3000Id,
            ProductionSite = request.ProductionSite,
            Status = request.Status,
            ViSai = request.ViSai,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        _context.ProductTests.AddRange(entities);
        await _context.SaveChangesAsync();

        return Ok(entities.Select(ToDto));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateProductTestRequest request)
    {
        var entity = await _context.ProductTests.FindAsync(id);
        if (entity == null) return NotFound();

        entity.ProductId = request.ProductId;
        entity.LanId = request.LanId;
        entity.JitterId = request.JitterId;
        entity.Dw3000Id = request.Dw3000Id;
        entity.ProductionSite = request.ProductionSite;
        entity.Status = request.Status;
        entity.ViSai = request.ViSai;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.ProductTests.FindAsync(id);
        if (entity == null) return NotFound();

        _context.ProductTests.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static ProductTestDto ToDto(ProductTest t) => new(
        t.Id, t.ProductId, t.LanId, t.JitterId, t.Dw3000Id,
        t.ProductionSite, t.Status, t.ViSai, t.CreatedAt, t.UpdatedAt
    );
}
