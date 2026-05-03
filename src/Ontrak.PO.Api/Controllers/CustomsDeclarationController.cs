using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ontrak.PO.Application.DTOs;
using Ontrak.PO.Application.Interfaces;
using Ontrak.PO.Domain.Entities;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomsDeclarationController : ControllerBase
{
    private readonly ICustomsDeclarationRepository _declarationRepo;
    private readonly IInvoiceRecordRepository _invoiceRepo;

    public CustomsDeclarationController(
        ICustomsDeclarationRepository declarationRepo,
        IInvoiceRecordRepository invoiceRepo)
    {
        _declarationRepo = declarationRepo;
        _invoiceRepo = invoiceRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomsDeclarationDto>>> GetAll()
    {
        var declarations = await _declarationRepo.AsQueryable()
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        var declarationIds = declarations.Select(d => d.Id).ToHashSet();
        var invoices = await _invoiceRepo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Where(i => i.DeclarationId.HasValue && declarationIds.Contains(i.DeclarationId.Value))
            .ToListAsync();

        return Ok(declarations.Select(d => ToDto(d, invoices.Where(i => i.DeclarationId == d.Id).ToList())));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomsDeclarationDto>> GetById(int id)
    {
        var declaration = await _declarationRepo.GetByIdAsync(id);
        if (declaration == null) return NotFound();

        var invoices = await LoadInvoicesForDeclarationAsync(id);
        return Ok(ToDto(declaration, invoices));
    }

    [HttpPost]
    public async Task<ActionResult<CustomsDeclarationDto>> Create([FromBody] CreateCustomsDeclarationRequest request)
    {
        string declarationNumber;
        try
        {
            declarationNumber = await ResolveDeclarationNumberAsync(request.DeclarationNumber);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        var entity = new CustomsDeclaration
        {
            DeclarationNumber = declarationNumber,
            PdfUrl = request.PdfUrl,
            CreatedById = TryGetCurrentUserId()
        };

        await _declarationRepo.AddAsync(entity);

        try
        {
            await SyncInvoicesAsync(entity, request.InvoiceIds ?? new List<int>());
        }
        catch (InvalidOperationException ex)
        {
            await _declarationRepo.DeleteAsync(entity);
            return BadRequest(new { message = ex.Message });
        }

        var saved = await _declarationRepo.GetByIdAsync(entity.Id);
        var invoices = await LoadInvoicesForDeclarationAsync(entity.Id);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(saved!, invoices));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomsDeclarationDto>> Update(int id, [FromBody] CreateCustomsDeclarationRequest request)
    {
        var entity = await _declarationRepo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(request.DeclarationNumber))
        {
            var newNumber = request.DeclarationNumber.Trim().ToUpperInvariant();
            var duplicated = await _declarationRepo.AsQueryable()
                .AnyAsync(d => d.Id != id && d.DeclarationNumber == newNumber);
            if (duplicated)
            {
                return Conflict(new { message = $"Declaration number '{newNumber}' already exists." });
            }

            entity.DeclarationNumber = newNumber;
        }

        entity.PdfUrl = request.PdfUrl;
        entity.UpdatedAt = DateTime.UtcNow;
        await _declarationRepo.UpdateAsync(entity);

        try
        {
            await SyncInvoicesAsync(entity, request.InvoiceIds ?? new List<int>());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var saved = await _declarationRepo.GetByIdAsync(entity.Id);
        var invoices = await LoadInvoicesForDeclarationAsync(entity.Id);
        return Ok(ToDto(saved!, invoices));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _declarationRepo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await SyncInvoicesAsync(entity, new List<int>());
        await _declarationRepo.DeleteAsync(entity);
        return NoContent();
    }

    private async Task<List<InvoiceRecord>> LoadInvoicesForDeclarationAsync(int declarationId)
    {
        return await _invoiceRepo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Where(i => i.DeclarationId == declarationId)
            .ToListAsync();
    }

    private async Task<string> ResolveDeclarationNumberAsync(string? requestedNumber)
    {
        if (!string.IsNullOrWhiteSpace(requestedNumber))
        {
            var normalized = requestedNumber.Trim().ToUpperInvariant();
            var exists = await _declarationRepo.AsQueryable().AnyAsync(d => d.DeclarationNumber == normalized);
            if (exists)
            {
                throw new InvalidOperationException($"Declaration number '{normalized}' already exists.");
            }

            return normalized;
        }

        var baseNumber = $"NHTC-{DateTime.UtcNow:yyyyMMdd}";
        var candidate = baseNumber;
        var index = 2;

        while (await _declarationRepo.AsQueryable().AnyAsync(d => d.DeclarationNumber == candidate))
        {
            candidate = $"{baseNumber}-{index}";
            index++;
        }

        return candidate;
    }

    private async Task SyncInvoicesAsync(CustomsDeclaration declaration, IReadOnlyCollection<int> invoiceIds)
    {
        var normalizedInvoiceIds = invoiceIds.Distinct().ToHashSet();

        var candidateInvoices = await _invoiceRepo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Where(i => i.DeclarationId == declaration.Id || normalizedInvoiceIds.Contains(i.Id))
            .ToListAsync();

        var conflicts = candidateInvoices
            .Where(i => normalizedInvoiceIds.Contains(i.Id) && i.DeclarationId.HasValue && i.DeclarationId != declaration.Id)
            .Select(i => i.InvoiceNumber)
            .ToList();

        if (conflicts.Count > 0)
        {
            throw new InvalidOperationException($"Invoices already belong to another declaration: {string.Join(", ", conflicts)}");
        }

        var currentlyAssigned = candidateInvoices.Where(i => i.DeclarationId == declaration.Id).ToList();
        var toUnassign = currentlyAssigned.Where(i => !normalizedInvoiceIds.Contains(i.Id)).ToList();
        var toAssign = candidateInvoices.Where(i => normalizedInvoiceIds.Contains(i.Id)).ToList();

        foreach (var invoice in toUnassign)
        {
            invoice.DeclarationId = null;
            invoice.UpdatedAt = DateTime.UtcNow;
            await _invoiceRepo.UpdateAsync(invoice);
        }

        foreach (var invoice in toAssign)
        {
            invoice.DeclarationId = declaration.Id;
            invoice.UpdatedAt = DateTime.UtcNow;
            await _invoiceRepo.UpdateAsync(invoice);
        }
    }

    private int? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.TryParse(raw, out var id) ? id : null;
    }

    private static CustomsDeclarationDto ToDto(CustomsDeclaration declaration, IReadOnlyCollection<InvoiceRecord> declarationInvoices)
    {
        var invoices = declarationInvoices
            .OrderBy(i => i.InvoiceDate ?? i.CreatedAt)
            .ThenBy(i => i.InvoiceNumber)
            .Select(i => new CustomsDeclarationInvoiceDto(
                i.Id,
                i.InvoiceNumber,
                i.ProformaInvoice?.PurchaseOrder?.PoNumber ?? i.ProformaInvoice?.PiNumber ?? string.Empty,
                i.InvoiceDate,
                i.TotalAmount,
                string.IsNullOrWhiteSpace(i.Currency) ? "USD" : i.Currency
            ))
            .ToList();

        var sellerInfo = string.Join("\n\n", declarationInvoices
            .Select(i => i.ProformaInvoice?.SellerInfo?.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct());

        var buyerInfo = string.Join("\n\n", declarationInvoices
            .Select(i => i.ProformaInvoice?.BuyerInfo?.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct());

        return new CustomsDeclarationDto(
            declaration.Id,
            declaration.DeclarationNumber,
            declaration.CreatedById,
            declaration.PdfUrl,
            declaration.CreatedAt,
            invoices.Select(i => i.InvoiceId).ToList(),
            invoices,
            string.IsNullOrWhiteSpace(sellerInfo) ? null : sellerInfo,
            string.IsNullOrWhiteSpace(buyerInfo) ? null : buyerInfo,
            invoices.Sum(i => i.TotalAmount)
        );
    }
}
