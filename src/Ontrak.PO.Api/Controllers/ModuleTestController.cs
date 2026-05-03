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
public class ModuleTestController : ControllerBase
{
    private readonly OntrakPODbContext _context;

    public ModuleTestController(OntrakPODbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ModuleTestDto>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? status,
        [FromQuery] string? searchText,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var query = _context.ModuleTests.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            if (category == "Vota-Ecard")
                query = query.Where(t => t.Category == "Vota-02" || t.Category == "Ecard");
            else
                query = query.Where(t => t.Category == category);
        }

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrEmpty(searchText))
            query = query.Where(t => t.ModuleId.Contains(searchText));

        if (from.HasValue)
            query = query.Where(t => t.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(t => t.CreatedAt <= to.Value);

        var results = await query
            .OrderByDescending(t => t.CreatedAt)
            .Take(50000)
            .ToListAsync();

        return Ok(results.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<ModuleTestDto>> Create([FromBody] CreateModuleTestRequest request)
    {
        var entity = new ModuleTest
        {
            ModuleId = request.ModuleId,
            Category = request.Category,
            Status = request.Status,
            Value384 = request.Value384,
            Value2 = request.Value2,
            ProductionSite = request.ProductionSite,
            VotaEcardId = request.VotaEcardId,
            Tester = request.Tester,
            CreatedAt = request.CreatedAt ?? DateTime.UtcNow
        };

        _context.ModuleTests.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(ToDto(entity));
    }

    [HttpPost("bulk")]
    public async Task<ActionResult<IEnumerable<ModuleTestDto>>> CreateBulk([FromBody] List<CreateModuleTestRequest> requests)
    {
        var entities = requests.Select(request => new ModuleTest
        {
            ModuleId = request.ModuleId,
            Category = request.Category,
            Status = request.Status,
            Value384 = request.Value384,
            Value2 = request.Value2,
            ProductionSite = request.ProductionSite,
            VotaEcardId = request.VotaEcardId,
            Tester = request.Tester,
            CreatedAt = request.CreatedAt ?? DateTime.UtcNow
        }).ToList();

        _context.ModuleTests.AddRange(entities);
        await _context.SaveChangesAsync();

        return Ok(entities.Select(ToDto));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateModuleTestRequest request)
    {
        var entity = await _context.ModuleTests.FindAsync(id);
        if (entity == null) return NotFound();

        entity.ModuleId = request.ModuleId;
        entity.Category = request.Category;
        entity.Status = request.Status;
        entity.Value384 = request.Value384;
        entity.Value2 = request.Value2;
        entity.ProductionSite = request.ProductionSite;
        entity.VotaEcardId = request.VotaEcardId;
        entity.Tester = request.Tester;
        if (request.CreatedAt.HasValue) entity.CreatedAt = request.CreatedAt.Value;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.ModuleTests.FindAsync(id);
        if (entity == null) return NotFound();

        _context.ModuleTests.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static ModuleTestDto ToDto(ModuleTest t) => new(
        t.Id, t.ModuleId, t.Category, t.Status,
        t.Value384, t.Value2, t.ProductionSite,
        t.VotaEcardId, t.Tester, t.CreatedAt
    );
}
