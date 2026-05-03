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
public class PurchaseOrderController : ControllerBase
{
    private readonly IPurchaseOrderRepository _poRepo;
    private readonly IPurchaseOrderDetailRepository _detailRepo;
    private readonly ISerialProductRepository _serialRepo;
    private readonly IInvoiceRecordRepository _invoiceRepo;
    private readonly IGoogleChatService _googleChatService;
    private readonly ILogger<PurchaseOrderController> _logger;

    public PurchaseOrderController(
        IPurchaseOrderRepository poRepo,
        IPurchaseOrderDetailRepository detailRepo,
        ISerialProductRepository serialRepo,
        IInvoiceRecordRepository invoiceRepo,
        IGoogleChatService googleChatService,
        ILogger<PurchaseOrderController> logger)
    {
        _poRepo = poRepo;
        _detailRepo = detailRepo;
        _serialRepo = serialRepo;
        _invoiceRepo = invoiceRepo;
        _googleChatService = googleChatService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PoListItemDto>>> GetAll()
    {
        var pos = await _poRepo.AsQueryable()
            .Include(p => p.Details)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var result = pos.Select(p => new PoListItemDto(
            p.Id, p.Stt, p.PoNumber, p.Department, p.DeliveryAddress,
            p.OrderDate, p.ConfirmDate, p.DesiredDeliveryDate, p.ResponsiblePerson,
            p.LeadTimeDays, p.TotalAmountUsd, p.PaidAmountUsd, p.RemainingAmountUsd,
            p.DeliveryStatus, p.PaymentStatus, p.Notes, p.PoFileLink,
            p.ConsigneeAddress, p.ShowConsignee, p.BuyerAddress,
            p.Details?.Sum(d => d.Quantity * d.UnitPrice * d.DepositDeduction / 100m) ?? 0,
            p.CustomerId, p.TrackingNumber,
            p.Details?.Select(d => new PoDetailDto(
                d.Id, d.PurchaseOrder?.PoNumber ?? string.Empty, d.ProductName, d.Model, d.Quantity,
                d.UnitPrice, d.Discount, d.TotalPrice, d.DepositDeduction, d.IsSample
            )).ToList()
        ));

        return Ok(result);
    }

    [HttpGet("{poNumber}")]
    public async Task<ActionResult<PoListItemDto>> GetByPoNumber(string poNumber)
    {
        var po = await _poRepo.AsQueryable()
            .Include(p => p.Details)
            .Include(p => p.Serials)
            .FirstOrDefaultAsync(p => p.PoNumber == poNumber);

        if (po == null) return NotFound(new { message = $"PO {poNumber} not found" });

        return Ok(new PoListItemDto(
            po.Id, po.Stt, po.PoNumber, po.Department, po.DeliveryAddress,
            po.OrderDate, po.ConfirmDate, po.DesiredDeliveryDate, po.ResponsiblePerson,
            po.LeadTimeDays, po.TotalAmountUsd, po.PaidAmountUsd, po.RemainingAmountUsd,
            po.DeliveryStatus, po.PaymentStatus, po.Notes, po.PoFileLink,
            po.ConsigneeAddress, po.ShowConsignee, po.BuyerAddress,
            po.Details?.Sum(d => d.Quantity * d.UnitPrice * d.DepositDeduction / 100m) ?? 0,
            po.CustomerId, po.TrackingNumber,
            po.Details?.Select(d => new PoDetailDto(
                d.Id, po.PoNumber, d.ProductName, d.Model, d.Quantity,
                d.UnitPrice, d.Discount, d.TotalPrice, d.DepositDeduction, d.IsSample
            )).ToList()
        ));
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] CreatePoRequest request)
    {
        try
        {
            var poNumber = !string.IsNullOrWhiteSpace(request.ManualPoNumber) 
                ? request.ManualPoNumber 
                : $"PO-{DateTime.UtcNow:yyyyMMddHHmmss}"; // Replace with real generator later

            if (request.IsDraft && !poNumber.StartsWith("DF-"))
            {
                poNumber = "DF-" + poNumber;
            }

            var nextStt = await _poRepo.AsQueryable().MaxAsync(p => (int?)p.Stt) ?? 0;
            nextStt++;

            var status = request.IsDraft ? "Bản nháp" : "Chờ xác nhận";
            var totalAmount = request.Products.Sum(p => p.Total);

            if (request.PaymentStatus == "Hàng đổi trả" || request.PaymentStatus == "Hàng mẫu")
                totalAmount = 0;

            var depositPercent = request.DepositPercent ?? 1m;
            var depositAmount = totalAmount * depositPercent / 100;

            var po = new PurchaseOrder
            {
                Stt = nextStt,
                PoNumber = poNumber,
                Department = request.Department,
                DeliveryAddress = request.DeliveryAddress,
                OrderDate = request.ManualOrderDate ?? DateTime.UtcNow,
                DesiredDeliveryDate = request.DesiredDeliveryDate,
                ResponsiblePerson = request.ResponsiblePerson,
                LeadTimeDays = request.LeadTimeDays,
                TotalAmountUsd = totalAmount,
                PaidAmountUsd = depositAmount,
                RemainingAmountUsd = totalAmount - depositAmount,
                DeliveryStatus = status,
                PaymentStatus = request.PaymentStatus ?? "Chưa thanh toán",
                Notes = request.Notes,
                CustomerId = request.CustomerId,
                Details = request.Products.Select(p => new PurchaseOrderDetail
                {
                    PoNumber = poNumber,
                    ProductName = p.ProductName,
                    Model = p.Model,
                    Quantity = p.Quantity,
                    UnitPrice = p.UnitPrice,
                    Discount = p.Discount,
                    TotalPrice = p.Total,
                    DepositDeduction = p.DepositDeduction ?? 0,
                    IsSample = p.IsSample ?? false
                }).ToList()
            };

            await _poRepo.AddAsync(po);

            // Send Google Chat notification for non-draft orders
            if (!request.IsDraft)
            {
                try
                {
                    var baseUrl = Request.Scheme + "://" + Request.Host;
                    var notificationData = new PONotificationData(
                        PoNumber: poNumber,
                        Department: request.Department,
                        TotalAmountUsd: totalAmount,
                        DesiredDeliveryDate: request.DesiredDeliveryDate,
                        ResponsiblePerson: request.ResponsiblePerson,
                        SystemLink: $"{baseUrl}/dashboard/purchase-order"
                    );
                    await _googleChatService.SendPONotificationAsync(notificationData);
                }
                catch (Exception ex)
                {
                    // Log but don't fail the request if notification fails
                    _logger.LogWarning(ex, "Failed to send Google Chat notification for PO {PoNumber}", poNumber);
                }
            }

            return CreatedAtAction(nameof(GetByPoNumber), new { poNumber }, new { poNumber });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal Server Error during PO creation", details = ex.Message });
        }
    }

    [HttpPut("{poNumber}")]
    public async Task<IActionResult> Update(string poNumber, [FromBody] UpdatePoRequest request)
    {
        var po = await _poRepo.AsQueryable()
            .Include(p => p.Details)
            .FirstOrDefaultAsync(p => p.PoNumber == poNumber);
            
        if (po == null) return NotFound(new { message = $"PO {poNumber} not found" });

        var oldStatus = po.DeliveryStatus;
        var newStatus = request.DeliveryStatus ?? po.DeliveryStatus;

        if (oldStatus == "Bản nháp" && newStatus != "Bản nháp")
        {
            var cleanPoNumber = po.PoNumber.StartsWith("DF-") ? po.PoNumber[3..] : po.PoNumber;
            po.PoNumber = cleanPoNumber;
            po.DeliveryStatus = newStatus;
            po.Stt = (await _poRepo.AsQueryable().MaxAsync(p => (int?)p.Stt) ?? 0) + 1;
        }
        else if (newStatus != null)
        {
            po.DeliveryStatus = newStatus;
        }

        if (!string.IsNullOrEmpty(request.NewPoNumber) && request.NewPoNumber != po.PoNumber)
        {
            var existing = await _poRepo.AsQueryable().FirstOrDefaultAsync(p => p.PoNumber == request.NewPoNumber);
            if (existing != null && existing.Id != po.Id)
                return BadRequest(new { message = $"Số PO {request.NewPoNumber} đã tồn tại" });
            
            po.PoNumber = request.NewPoNumber;
        }

        if (request.PaymentStatus != null) po.PaymentStatus = request.PaymentStatus;
        if (request.Department != null) po.Department = request.Department;
        if (request.DeliveryAddress != null) po.DeliveryAddress = request.DeliveryAddress;
        if (request.ResponsiblePerson != null) po.ResponsiblePerson = request.ResponsiblePerson;
        if (request.DesiredDeliveryDate.HasValue) po.DesiredDeliveryDate = request.DesiredDeliveryDate;
        if (request.OrderDate.HasValue) po.OrderDate = request.OrderDate;
        if (request.ConfirmDate.HasValue) po.ConfirmDate = request.ConfirmDate;
        if (request.LeadTimeDays.HasValue) po.LeadTimeDays = request.LeadTimeDays;
        
        if (request.ConsigneeAddress != null) po.ConsigneeAddress = request.ConsigneeAddress;
        if (request.ShowConsignee.HasValue) po.ShowConsignee = request.ShowConsignee.Value;
        if (request.BuyerAddress != null) po.BuyerAddress = request.BuyerAddress;
        if (request.CustomerId.HasValue) po.CustomerId = request.CustomerId.Value;

        if (request.Products is { Count: > 0 })
        {
            var totalAmount = request.Products.Sum(p => p.Total);
            if (po.PaymentStatus == "Hàng đổi trả" || po.PaymentStatus == "Hàng mẫu")
                totalAmount = 0;
            po.TotalAmountUsd = totalAmount;

            _detailRepo.AsQueryable().Where(d => d.PoNumber == po.PoNumber).ExecuteDelete();
            
            po.Details = request.Products.Select(p => new PurchaseOrderDetail
            {
                ProductName = p.ProductName,
                Model = p.Model,
                Quantity = p.Quantity,
                UnitPrice = p.UnitPrice,
                Discount = p.Discount,
                TotalPrice = p.Total,
                DepositDeduction = p.DepositDeduction ?? 0,
                IsSample = p.IsSample ?? false
            }).ToList();
        }

        if (request.PaidAmount.HasValue) po.PaidAmountUsd = Math.Max(0, Math.Min(request.PaidAmount.Value, po.TotalAmountUsd));
        if (request.RemainingAmount.HasValue) po.RemainingAmountUsd = Math.Max(0, Math.Min(request.RemainingAmount.Value, po.TotalAmountUsd));

        await _poRepo.UpdateAsync(po);
        return NoContent();
    }

    [HttpPut("{poNumber}/link")]
    public async Task<IActionResult> UpdateLink(string poNumber, [FromBody] UpdatePoLinkRequest request)
    {
        var po = await _poRepo.AsQueryable().FirstOrDefaultAsync(p => p.PoNumber == poNumber);
        if (po == null) return NotFound();

        po.PoFileLink = request.Link;
        if (po.DeliveryStatus.Contains("Chờ hàng"))
            po.DeliveryStatus = "Chờ xác nhận & Chờ hàng";
        else
            po.DeliveryStatus = "Chờ xác nhận";

        await _poRepo.UpdateAsync(po);
        return NoContent();
    }

    [HttpPut("{poNumber}/status")]
    public async Task<IActionResult> UpdateStatus(string poNumber, [FromBody] UpdatePoStatusRequest request)
    {
        var po = await _poRepo.AsQueryable().FirstOrDefaultAsync(p => p.PoNumber == poNumber);
        if (po == null) return NotFound();

        po.DeliveryStatus = request.Status;
        await _poRepo.UpdateAsync(po);
        return NoContent();
    }

    [HttpDelete("{poNumber}")]
    public async Task<IActionResult> Delete(string poNumber)
    {
        var po = await _poRepo.AsQueryable().FirstOrDefaultAsync(p => p.PoNumber == poNumber);
        if (po == null) return NotFound();

        await _poRepo.DeleteAsync(po);
        return NoContent();
    }
}
