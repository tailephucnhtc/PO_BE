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
public class TaxController : ControllerBase
{
    private readonly ITaxRecordRepository _repo;
    private readonly IPurchaseOrderRepository _poRepo;

    public TaxController(ITaxRecordRepository repo, IPurchaseOrderRepository poRepo)
    {
        _repo = repo;
        _poRepo = poRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaxRecordDto>>> GetAll()
    {
        var records = await _repo.GetAllAsync();
        return Ok(records.Select(ToDto));
    }

    [HttpGet("by-po/{poNumber}")]
    public async Task<ActionResult<IEnumerable<TaxRecordDto>>> GetByPo(string poNumber)
    {
        var records = await _repo.AsQueryable().Where(r => r.PoNumber == poNumber).ToListAsync();
        return Ok(records.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<TaxRecordDto>> Create([FromBody] CreateTaxRequest request)
    {
        // Resolve PoNumber string → PurchaseOrderId (FK)
        var po = await _poRepo.AsQueryable().FirstOrDefaultAsync(p => p.PoNumber == request.PoNumber);
        if (po == null)
            return BadRequest(new { message = $"PO '{request.PoNumber}' không tồn tại." });

        var entity = new TaxRecord
        {
            PoNumber = request.PoNumber,
            PurchaseOrderId = po.Id,
            CcjOrder = request.CcjOrder,
            InvoiceNumber = request.InvoiceNumber,
            OrderValueHardware = request.OrderValueHardware,
            OrderDevices = request.OrderDevices,
            OrderValue = request.OrderValue,
            TrackingNumber = request.TrackingNumber,
            ArrivalDate = request.ArrivalDate,
            FreightVnd = request.FreightVnd,
            FreightUsd = request.FreightUsd,
            TaxVnd = request.TaxVnd,
            TaxUsd = request.TaxUsd,
            TotalVnd = request.TotalVnd,
            TotalUsd = request.TotalUsd,
            TaxPaymentStatus = request.TaxPaymentStatus,
            ExchangeRate = request.ExchangeRate,
            DisbursementDetails = request.DisbursementDetails,
            TaxBreakdown = request.TaxBreakdown,
            FreightBreakdown = request.FreightBreakdown
        };
        await _repo.AddAsync(entity);
        return Ok(ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateTaxRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.CcjOrder = request.CcjOrder;
        entity.InvoiceNumber = request.InvoiceNumber;
        entity.OrderValueHardware = request.OrderValueHardware;
        entity.OrderDevices = request.OrderDevices;
        entity.OrderValue = request.OrderValue;
        entity.TrackingNumber = request.TrackingNumber;
        entity.ArrivalDate = request.ArrivalDate;
        entity.FreightVnd = request.FreightVnd;
        entity.FreightUsd = request.FreightUsd;
        entity.TaxVnd = request.TaxVnd;
        entity.TaxUsd = request.TaxUsd;
        entity.TotalVnd = request.TotalVnd;
        entity.TotalUsd = request.TotalUsd;
        entity.TaxPaymentStatus = request.TaxPaymentStatus;
        entity.ExchangeRate = request.ExchangeRate;
        entity.DisbursementDetails = request.DisbursementDetails;
        entity.TaxBreakdown = request.TaxBreakdown;
        entity.FreightBreakdown = request.FreightBreakdown;

        await _repo.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();
        await _repo.DeleteAsync(entity);
        return NoContent();
    }

    private static TaxRecordDto ToDto(TaxRecord t) => new(
        t.Id, t.PoNumber, t.CcjOrder, t.InvoiceNumber,
        t.OrderValueHardware, t.OrderDevices, t.OrderValue,
        t.TrackingNumber, t.ArrivalDate,
        t.FreightVnd, t.FreightUsd, t.TaxVnd, t.TaxUsd,
        t.TotalVnd, t.TotalUsd, t.TaxPaymentStatus, t.ExchangeRate,
        t.DisbursementDetails, t.TaxBreakdown, t.FreightBreakdown
    );
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvoiceController : ControllerBase
{
    private readonly IInvoiceRecordRepository _repo;
    private readonly IProformaInvoiceRepository _piRepo;
    private readonly IPurchaseOrderRepository _poRepo;

    public InvoiceController(
        IInvoiceRecordRepository repo,
        IProformaInvoiceRepository piRepo,
        IPurchaseOrderRepository poRepo)
    {
        _repo = repo;
        _piRepo = piRepo;
        _poRepo = poRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvoiceRecordDto>>> GetAll()
    {
        var records = await _repo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Include(i => i.Details)
            .Include(i => i.OtherCosts)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
        return Ok(records.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvoiceRecordDto>> GetById(int id)
    {
        var record = await _repo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Include(i => i.Details)
            .Include(i => i.OtherCosts)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (record == null) return NotFound();
        return Ok(ToDto(record));
    }

    [HttpGet("by-proforma/{piId:int}")]
    public async Task<ActionResult<IEnumerable<InvoiceRecordDto>>> GetByProforma(int piId)
    {
        var records = await _repo.AsQueryable()
            .Include(i => i.ProformaInvoice)
                .ThenInclude(pi => pi.PurchaseOrder)
            .Include(i => i.Details)
            .Include(i => i.OtherCosts)
            .Where(i => i.ProformaInvoiceId == piId || i.ProformaInvoice.PurchaseOrderId == piId)
            .ToListAsync();

        return Ok(records.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceRecordDto>> Create([FromBody] CreateInvoiceRequest request)
    {
        var proformaInvoice = await ResolveProformaInvoiceAsync(request.ProformaInvoiceId);
        if (proformaInvoice == null)
        {
            return BadRequest(new { message = "Proforma invoice / PO không hợp lệ" });
        }

        var entity = new InvoiceRecord
        {
            InvoiceNumber = request.InvoiceNumber,
            ProformaInvoiceId = proformaInvoice.Id,
            FlightBatchId = request.FlightBatchId,
            DeclarationId = request.DeclarationId,
            InvoiceDate = request.InvoiceDate,
            CustomerName = request.CustomerName,
            TotalAmount = request.TotalAmount,
            Currency = request.Currency ?? "USD",
            Status = request.Status,
            Notes = request.Notes,
            PdfUrl = request.PdfUrl
        };

        if (request.Details is { Count: > 0 })
        {
            entity.Details = request.Details.Select(d => new InvoiceDetail
            {
                ProductName = d.ProductName,
                Model = d.Model,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                TotalPrice = d.TotalPrice
            }).ToList();
        }

        if (request.OtherCosts is { Count: > 0 })
        {
            entity.OtherCosts = request.OtherCosts.Select(c => new OtherCost
            {
                CostType = c.CostType,
                Amount = c.Amount,
                IsRequirePayment = c.IsRequirePayment,
                PaymentStatus = c.PaymentStatus,
                Notes = c.Notes
            }).ToList();
        }

        await _repo.AddAsync(entity);

        // Fetch again to ensure ID populates correctly for children
        entity.ProformaInvoice = proformaInvoice;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateInvoiceRequest request)
    {
        var entity = await _repo.AsQueryable()
            .Include(i => i.Details)
            .Include(i => i.OtherCosts)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (entity == null) return NotFound();

        var proformaInvoice = await ResolveProformaInvoiceAsync(request.ProformaInvoiceId);
        if (proformaInvoice == null)
        {
            return BadRequest(new { message = "Proforma invoice / PO không hợp lệ" });
        }

        entity.InvoiceNumber = request.InvoiceNumber;
        entity.ProformaInvoiceId = proformaInvoice.Id;
        entity.FlightBatchId = request.FlightBatchId;
        entity.DeclarationId = request.DeclarationId;
        entity.InvoiceDate = request.InvoiceDate;
        entity.CustomerName = request.CustomerName;
        entity.TotalAmount = request.TotalAmount;
        entity.Currency = request.Currency ?? "USD";
        entity.Status = request.Status;
        entity.Notes = request.Notes;
        entity.PdfUrl = request.PdfUrl;

        // Replace details
        entity.Details.Clear();
        if (request.Details is { Count: > 0 })
        {
            foreach (var d in request.Details)
            {
                entity.Details.Add(new InvoiceDetail
                {
                    ProductName = d.ProductName,
                    Model = d.Model,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    TotalPrice = d.TotalPrice
                });
            }
        }

        // Replace other costs
        entity.OtherCosts.Clear();
        if (request.OtherCosts is { Count: > 0 })
        {
            foreach (var c in request.OtherCosts)
            {
                entity.OtherCosts.Add(new OtherCost
                {
                    CostType = c.CostType,
                    Amount = c.Amount,
                    IsRequirePayment = c.IsRequirePayment,
                    PaymentStatus = c.PaymentStatus,
                    Notes = c.Notes
                });
            }
        }

        await _repo.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();
        await _repo.DeleteAsync(entity);
        return NoContent();
    }

    private async Task<ProformaInvoice?> ResolveProformaInvoiceAsync(int proformaOrPurchaseOrderId)
    {
        var purchaseOrder = await _poRepo.GetByIdAsync(proformaOrPurchaseOrderId);
        if (purchaseOrder == null)
        {
            return await _piRepo.AsQueryable()
                .Include(pi => pi.PurchaseOrder)
                .FirstOrDefaultAsync(pi => pi.Id == proformaOrPurchaseOrderId);
        }

        var proformaInvoice = await _piRepo.AsQueryable()
            .Include(pi => pi.PurchaseOrder)
            .FirstOrDefaultAsync(pi => pi.PurchaseOrderId == purchaseOrder.Id);

        if (proformaInvoice != null) return proformaInvoice;

        proformaInvoice = new ProformaInvoice
        {
            PiNumber = purchaseOrder.PoNumber,
            PurchaseOrderId = purchaseOrder.Id,
            PiDate = purchaseOrder.OrderDate ?? DateTime.UtcNow,
            BuyerInfo = purchaseOrder.BuyerAddress,
            TotalAmount = purchaseOrder.TotalAmountUsd,
            PurchaseOrder = purchaseOrder
        };

        await _piRepo.AddAsync(proformaInvoice);
        return proformaInvoice;
    }

    private static InvoiceRecordDto ToDto(InvoiceRecord i) => new(
        i.Id, i.InvoiceNumber, i.ProformaInvoice?.PurchaseOrderId ?? i.ProformaInvoiceId, i.FlightBatchId, i.DeclarationId, i.InvoiceDate,
        i.CustomerName, i.TotalAmount, i.Currency,
        i.Status, i.Notes, i.PdfUrl,
        i.Details?.Select(d => new InvoiceDetailDto(
            d.Id, d.InvoiceRecordId, d.ProductName, d.Model,
            d.Quantity, d.UnitPrice, d.TotalPrice
        )).ToList() ?? new List<InvoiceDetailDto>(),
        i.OtherCosts?.Select(c => new OtherCostDto(
            c.Id, c.InvoiceRecordId, c.CostType, c.Amount,
            c.IsRequirePayment, c.PaymentStatus, c.Notes
        )).ToList() ?? new List<OtherCostDto>(),
        i.ProformaInvoice?.PurchaseOrder?.PoNumber ?? i.ProformaInvoice?.PiNumber
    );
}
