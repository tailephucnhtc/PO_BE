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
public class FlightBatchController : ControllerBase
{
    private readonly IFlightBatchRepository _flightBatchRepo;
    private readonly IInvoiceRecordRepository _invoiceRepo;
    private readonly ITrackingRecordRepository _trackingRepo;
    private readonly IPurchaseOrderRepository _purchaseOrderRepo;

    public FlightBatchController(
        IFlightBatchRepository flightBatchRepo,
        IInvoiceRecordRepository invoiceRepo,
        ITrackingRecordRepository trackingRepo,
        IPurchaseOrderRepository purchaseOrderRepo)
    {
        _flightBatchRepo = flightBatchRepo;
        _invoiceRepo = invoiceRepo;
        _trackingRepo = trackingRepo;
        _purchaseOrderRepo = purchaseOrderRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FlightBatchDto>>> GetAll()
    {
        var batches = await _flightBatchRepo.AsQueryable()
            .Include(f => f.Invoices)
                .ThenInclude(i => i.ProformaInvoice)
                    .ThenInclude(pi => pi.PurchaseOrder)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(batches.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FlightBatchDto>> GetById(int id)
    {
        var batch = await _flightBatchRepo.AsQueryable()
            .Include(f => f.Invoices)
                .ThenInclude(i => i.ProformaInvoice)
                    .ThenInclude(pi => pi.PurchaseOrder)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (batch == null) return NotFound();
        return Ok(ToDto(batch));
    }

    [HttpPost]
    public async Task<ActionResult<FlightBatchDto>> Create([FromBody] CreateFlightBatchRequest request)
    {
        var entity = new FlightBatch
        {
            TrackingNumber = request.TrackingNumber.Trim(),
            Carrier = request.Carrier?.Trim(),
            DepartureDate = request.DepartureDate,
            ArrivalDate = request.ArrivalDate
        };

        await _flightBatchRepo.AddAsync(entity);
        try
        {
            await SyncBatchInvoicesAsync(entity, request.InvoiceIds ?? new List<int>());
        }
        catch (InvalidOperationException ex)
        {
            await _flightBatchRepo.DeleteAsync(entity);
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
        {
            await _flightBatchRepo.DeleteAsync(entity);
            var message = ex.InnerException?.Message ?? ex.Message;
            return StatusCode(500, new { message = "Database error: " + message });
        }

        var saved = await LoadBatchAsync(entity.Id);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(saved!));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FlightBatchDto>> Update(int id, [FromBody] CreateFlightBatchRequest request)
    {
        var entity = await _flightBatchRepo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.TrackingNumber = request.TrackingNumber.Trim();
        entity.Carrier = request.Carrier?.Trim();
        entity.DepartureDate = request.DepartureDate;
        entity.ArrivalDate = request.ArrivalDate;

        await _flightBatchRepo.UpdateAsync(entity);
        try
        {
            await SyncBatchInvoicesAsync(entity, request.InvoiceIds ?? new List<int>());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
        {
            var message = ex.InnerException?.Message ?? ex.Message;
            return StatusCode(500, new { message = "Database error: " + message });
        }

        var saved = await LoadBatchAsync(entity.Id);
        return Ok(ToDto(saved!));
    }

    [HttpPost("{id:int}/assign-invoices")]
    public async Task<ActionResult<FlightBatchDto>> AssignInvoices(int id, [FromBody] AssignFlightBatchInvoicesRequest request)
    {
        var entity = await _flightBatchRepo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        try
        {
            await SyncBatchInvoicesAsync(entity, request.InvoiceIds ?? new List<int>());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        var saved = await LoadBatchAsync(entity.Id);
        return Ok(ToDto(saved!));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _flightBatchRepo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await SyncBatchInvoicesAsync(entity, new List<int>());
        await _flightBatchRepo.DeleteAsync(entity);
        return NoContent();
    }

    private async Task<FlightBatch?> LoadBatchAsync(int id)
    {
        return await _flightBatchRepo.AsQueryable()
            .Include(f => f.Invoices)
                .ThenInclude(i => i.ProformaInvoice)
                    .ThenInclude(pi => pi.PurchaseOrder)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    private async Task SyncBatchInvoicesAsync(FlightBatch batch, IReadOnlyCollection<int> invoiceIds)
    {
        var normalizedInvoiceIds = invoiceIds.Distinct().ToHashSet();

        var candidateInvoices = await _invoiceRepo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Where(i => i.FlightBatchId == batch.Id || normalizedInvoiceIds.Contains(i.Id))
            .ToListAsync();

        var conflicts = candidateInvoices
            .Where(i => normalizedInvoiceIds.Contains(i.Id) && i.FlightBatchId.HasValue && i.FlightBatchId != batch.Id)
            .Select(i => i.InvoiceNumber)
            .ToList();

        if (conflicts.Count > 0)
        {
            throw new InvalidOperationException($"Invoices already belong to another flight batch: {string.Join(", ", conflicts)}");
        }

        var currentlyAssigned = candidateInvoices.Where(i => i.FlightBatchId == batch.Id).ToList();
        var toUnassign = currentlyAssigned.Where(i => !normalizedInvoiceIds.Contains(i.Id)).ToList();
        var toAssign = candidateInvoices.Where(i => normalizedInvoiceIds.Contains(i.Id)).ToList();

        foreach (var invoice in toUnassign)
        {
            invoice.FlightBatchId = null;
            await _invoiceRepo.UpdateAsync(invoice);
            await RemoveTrackingForInvoiceAsync(batch, invoice);
            await RefreshPurchaseOrderTrackingAsync(invoice.ProformaInvoice?.PurchaseOrder);
        }

        foreach (var invoice in toAssign)
        {
            invoice.FlightBatchId = batch.Id;
            await _invoiceRepo.UpdateAsync(invoice);
            await UpsertTrackingForInvoiceAsync(batch, invoice);
            await RefreshPurchaseOrderTrackingAsync(invoice.ProformaInvoice?.PurchaseOrder, batch.TrackingNumber);
        }
    }

    private async Task UpsertTrackingForInvoiceAsync(FlightBatch batch, InvoiceRecord invoice)
    {
        var purchaseOrder = invoice.ProformaInvoice?.PurchaseOrder;
        var poNumber = purchaseOrder?.PoNumber;
        if (string.IsNullOrWhiteSpace(poNumber)) return;

        var tracking = await _trackingRepo.AsQueryable()
            .FirstOrDefaultAsync(t => t.PoNumber == poNumber && t.InvoiceNumber == invoice.InvoiceNumber);

        if (tracking == null)
        {
            tracking = new TrackingRecord
            {
                PoNumber = poNumber,
                PurchaseOrderId = purchaseOrder!.Id,
                TrackingNumber = batch.TrackingNumber,
                ShippingUnit = batch.Carrier,
                ShipDate = batch.DepartureDate,
                ArrivalDate = batch.ArrivalDate,
                TotalCost = invoice.TotalAmount,
                InvoiceNumber = invoice.InvoiceNumber,
                Notes = $"Auto-synced from flight batch {batch.TrackingNumber}"
            };

            await _trackingRepo.AddAsync(tracking);
            return;
        }

        tracking.TrackingNumber = batch.TrackingNumber;
        tracking.ShippingUnit = batch.Carrier;
        tracking.ShipDate = batch.DepartureDate;
        tracking.ArrivalDate = batch.ArrivalDate;
        tracking.TotalCost = invoice.TotalAmount;
        tracking.Notes = $"Auto-synced from flight batch {batch.TrackingNumber}";
        await _trackingRepo.UpdateAsync(tracking);
    }

    private async Task RemoveTrackingForInvoiceAsync(FlightBatch batch, InvoiceRecord invoice)
    {
        var poNumber = invoice.ProformaInvoice?.PurchaseOrder?.PoNumber;
        if (string.IsNullOrWhiteSpace(poNumber)) return;

        var trackingRows = await _trackingRepo.AsQueryable()
            .Where(t => t.PoNumber == poNumber
                && t.InvoiceNumber == invoice.InvoiceNumber
                && t.TrackingNumber == batch.TrackingNumber)
            .ToListAsync();

        foreach (var row in trackingRows)
        {
            await _trackingRepo.DeleteAsync(row);
        }
    }

    private async Task RefreshPurchaseOrderTrackingAsync(PurchaseOrder? purchaseOrder, string? preferredTrackingNumber = null)
    {
        if (purchaseOrder == null) return;

        var latestTracking = await _trackingRepo.AsQueryable()
            .Where(t => t.PoNumber == purchaseOrder.PoNumber)
            .OrderByDescending(t => t.ArrivalDate ?? t.ShipDate ?? t.CreatedAt)
            .FirstOrDefaultAsync();

        purchaseOrder.TrackingNumber = preferredTrackingNumber ?? latestTracking?.TrackingNumber;
        await _purchaseOrderRepo.UpdateAsync(purchaseOrder);
    }

    private static FlightBatchDto ToDto(FlightBatch batch)
    {
        var invoices = (batch.Invoices ?? new List<InvoiceRecord>())
            .OrderByDescending(i => i.InvoiceDate ?? i.CreatedAt)
            .Select(i => new FlightBatchInvoiceDto(
                i.Id,
                i.InvoiceNumber,
                i.ProformaInvoice?.PurchaseOrder?.PoNumber ?? string.Empty,
                i.InvoiceDate,
                i.TotalAmount
            ))
            .ToList();

        return new FlightBatchDto(
            batch.Id,
            batch.TrackingNumber,
            batch.Carrier,
            batch.DepartureDate,
            batch.ArrivalDate,
            invoices.Select(i => i.InvoiceId).ToList(),
            invoices
        );
    }
}
