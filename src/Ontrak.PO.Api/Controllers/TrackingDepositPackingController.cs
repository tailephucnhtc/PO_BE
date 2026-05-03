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
public class TrackingController : ControllerBase
{
    private readonly ITrackingRecordRepository _repo;

    public TrackingController(ITrackingRecordRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrackingRecordDto>>> GetAll()
    {
        var records = await _repo.GetAllAsync();
        return Ok(records.Select(ToDto));
    }

    [HttpGet("by-po/{poNumber}")]
    public async Task<ActionResult<IEnumerable<TrackingRecordDto>>> GetByPo(string poNumber)
    {
        var records = await _repo.AsQueryable().Where(r => r.PoNumber == poNumber).ToListAsync();
        return Ok(records.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<TrackingRecordDto>> Create([FromBody] CreateTrackingRequest request)
    {
        var entity = new TrackingRecord
        {
            PoNumber = request.PoNumber,
            TrackingNumber = request.TrackingNumber,
            ShippingUnit = request.ShippingUnit,
            ShipDate = request.ShipDate,
            ArrivalDate = request.ArrivalDate,
            TotalCost = request.TotalCost,
            Notes = request.Notes,
            InvoiceNumber = request.InvoiceNumber
        };
        await _repo.AddAsync(entity);
        return Ok(ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateTrackingRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.TrackingNumber = request.TrackingNumber;
        entity.ShippingUnit = request.ShippingUnit;
        entity.ShipDate = request.ShipDate;
        entity.ArrivalDate = request.ArrivalDate;
        entity.TotalCost = request.TotalCost;
        entity.Notes = request.Notes;
        entity.InvoiceNumber = request.InvoiceNumber;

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

    private static TrackingRecordDto ToDto(TrackingRecord t) => new(
        t.Id, t.PoNumber, t.TrackingNumber, t.ShippingUnit,
        t.ShipDate, t.ArrivalDate, t.TotalCost,
        t.Notes, t.InvoiceNumber
    );
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepositController : ControllerBase
{
    private readonly IDepositRepository _repo;

    public DepositController(IDepositRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepositDto>>> GetAll()
    {
        var deposits = await _repo.AsQueryable().Include(d => d.PoItems).ToListAsync();
        return Ok(deposits.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepositDto>> GetById(int id)
    {
        var deposit = await _repo.AsQueryable().Include(d => d.PoItems).FirstOrDefaultAsync(d => d.Id == id);
        if (deposit == null) return NotFound();
        return Ok(ToDto(deposit));
    }

    [HttpPost]
    public async Task<ActionResult<DepositDto>> Create([FromBody] CreateDepositRequest request)
    {
        var entity = new Deposit
        {
            Amount = request.Amount,
            DepositDate = request.DepositDate,
            Quarter = request.Quarter,
            Notes = request.Notes
        };

        if (request.PoItems is { Count: > 0 })
        {
            entity.PoItems = request.PoItems.Select(i => new DepositPoItem
            {
                PoNumber = i.PoNumber,
                PoAmount = i.PoAmount
            }).ToList();
        }

        await _repo.AddAsync(entity);
        return Ok(ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateDepositRequest request)
    {
        var deposit = await _repo.AsQueryable().Include(d => d.PoItems).FirstOrDefaultAsync(d => d.Id == id);
        if (deposit == null) return NotFound();

        deposit.Amount = request.Amount;
        deposit.DepositDate = request.DepositDate;
        deposit.Quarter = request.Quarter;
        deposit.Notes = request.Notes;

        deposit.PoItems?.Clear();
        if (request.PoItems is { Count: > 0 })
        {
            deposit.PoItems ??= new List<DepositPoItem>();
            foreach (var i in request.PoItems)
            {
                deposit.PoItems.Add(new DepositPoItem
                {
                    PoNumber = i.PoNumber,
                    PoAmount = i.PoAmount
                });
            }
        }

        await _repo.UpdateAsync(deposit);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deposit = await _repo.GetByIdAsync(id);
        if (deposit == null) return NotFound();
        await _repo.DeleteAsync(deposit);
        return NoContent();
    }

    private static DepositDto ToDto(Deposit d) => new(
        d.Id, d.Amount, d.DepositDate, d.Quarter, d.Notes,
        d.PoItems?.Select(i => new DepositPoItemDto(i.Id, i.DepositId, i.PoNumber, i.PoAmount)).ToList() ?? new List<DepositPoItemDto>()
    );
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PackingListController : ControllerBase
{
    private readonly IPackingListRepository _repo;

    public PackingListController(IPackingListRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PackingListDto>>> GetAll()
    {
        var lists = await _repo.GetAllAsync();
        return Ok(lists.Select(ToDto));
    }

    [HttpGet("by-invoice/{invoiceId:int}")]
    public async Task<ActionResult<IEnumerable<PackingListDto>>> GetByInvoice(int invoiceId)
    {
        var lists = await _repo.AsQueryable().Where(p => p.InvoiceRecordId == invoiceId).ToListAsync();
        return Ok(lists.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<PackingListDto>> Create([FromBody] CreatePackingListRequest request)
    {
        // Must parse string from old request DTO to match new
        // For backwards compatibility during transition, assuming mapping can be done correctly. 
        // Here we just map to new properties.
        var entity = new PackingList
        {
            PackingNumber = request.PackingNumber,
            InvoiceRecordId = int.Parse(request.PoNumber), // Using old field name mapped to new Int Id temporarily
            ShipDate = request.ShipDate,
            ItemsInfo = request.Items,
            Notes = request.Notes,
            Status = request.Status
        };
        await _repo.AddAsync(entity);
        return Ok(ToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreatePackingListRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.PackingNumber = request.PackingNumber;
        entity.InvoiceRecordId = int.Parse(request.PoNumber);
        entity.ShipDate = request.ShipDate;
        entity.ItemsInfo = request.Items;
        entity.Notes = request.Notes;
        entity.Status = request.Status;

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

    private static PackingListDto ToDto(PackingList p) => new(
        p.Id, p.PackingNumber, p.InvoiceRecordId,
        p.ShipDate, p.ItemsInfo, p.Notes, p.Status, p.PdfUrl
    );
}
