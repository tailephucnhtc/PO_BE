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
public class SerialController : ControllerBase
{
    private readonly ISerialProductRepository _repo;

    public SerialController(ISerialProductRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SerialDto>>> GetAll()
    {
        var serials = await _repo.GetAllAsync();
        return Ok(serials.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SerialDto>> GetById(int id)
    {
        var serial = await _repo.GetByIdAsync(id);
        if (serial == null) return NotFound();
        return Ok(ToDto(serial));
    }

    [HttpGet("by-po/{poId:int}")]
    public async Task<ActionResult<IEnumerable<SerialDto>>> GetByPo(int poId)
    {
        var serials = await _repo.AsQueryable().Where(s => s.PurchaseOrderId == poId).ToListAsync();
        return Ok(serials.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<SerialDto>> Create([FromBody] CreateSerialRequest request)
    {
        var entity = new SerialProduct
        {
            PurchaseOrderId = request.PurchaseOrderId,
            DetailPackingListId = request.DetailPackingListId,
            ProductId = request.ProductId,
            SerialNumber = request.SerialNumber,
            Host = request.Host,
            DeviceId = request.DeviceId,
            LicenseKey = request.LicenseKey,
            WindowsKey = request.WindowsKey,
            Status = request.Status,
            ReceivedDate = request.ReceivedDate,
            ConfirmedById = request.ConfirmedById,
            WarrantyExpiry = request.WarrantyExpiry
        };

        await _repo.AddAsync(entity);
        return Ok(ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateSerialRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.PurchaseOrderId = request.PurchaseOrderId;
        entity.DetailPackingListId = request.DetailPackingListId;
        entity.ProductId = request.ProductId;
        entity.SerialNumber = request.SerialNumber;
        entity.Host = request.Host;
        entity.DeviceId = request.DeviceId;
        entity.LicenseKey = request.LicenseKey;
        entity.WindowsKey = request.WindowsKey;
        entity.Status = request.Status;
        entity.ReceivedDate = request.ReceivedDate;
        entity.ConfirmedById = request.ConfirmedById;
        entity.WarrantyExpiry = request.WarrantyExpiry;

        await _repo.UpdateAsync(entity);
        return NoContent();
    }

    [HttpPut("bulk-update-status")]
    public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkUpdateSerialStatusRequest request)
    {
        var serials = await _repo.AsQueryable().Where(s => request.Ids.Contains(s.Id)).ToListAsync();
        foreach (var s in serials)
        {
            s.Status = request.Status;
            s.ConfirmedById = request.ConfirmedById;
            
            if (request.Status == "Đã nhận")
                s.ReceivedDate = DateTime.UtcNow;
        }

        foreach (var s in serials) await _repo.UpdateAsync(s);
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

    private static SerialDto ToDto(SerialProduct s) => new(
        s.Id, s.PurchaseOrderId, s.DetailPackingListId, s.ProductId,
        s.SerialNumber, s.Host, s.DeviceId, s.LicenseKey, s.WindowsKey,
        s.Status, s.ReceivedDate, s.WarrantyExpiry, s.ConfirmedById
    );
}
