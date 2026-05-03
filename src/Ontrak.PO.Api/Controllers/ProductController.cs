using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ontrak.PO.Application.DTOs;
using Ontrak.PO.Application.Interfaces;
using Ontrak.PO.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductController(IProductRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
    {
        var products = await _repo.GetAllAsync();
        return Ok(products.Select(p => ToDto(p)));
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> Search([FromQuery] string? keyword)
    {
        var query = _repo.AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lowerKeyword = keyword.ToLower();
            query = query.Where(p => 
                (p.ProductCode != null && p.ProductCode.ToLower().Contains(lowerKeyword)) || 
                (p.ProductName != null && p.ProductName.ToLower().Contains(lowerKeyword)));
        }
        var products = await query.ToListAsync();
        return Ok(products.Select(p => ToDto(p)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product == null) return NotFound();
        return Ok(ToDto(product));
    }

    [HttpGet("code/{code}")]
    public async Task<ActionResult<ProductDto>> GetByCode(string code)
    {
        var product = await _repo.AsQueryable().FirstOrDefaultAsync(p => p.ProductCode == code);
        if (product == null) return NotFound();
        return Ok(ToDto(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
    {
        var existing = await _repo.AsQueryable().FirstOrDefaultAsync(p => p.ProductCode == request.ProductCode);
        if (existing != null) return Conflict(new { message = "Product code already exists" });

        var product = new Product
        {
            ProductCode = request.ProductCode,
            ProductName = request.ProductName,
            Model = request.Model,
            ListPrice = request.ListPrice,
            StockQuantity = request.StockQuantity,
            Condition = request.Condition,
            Notes = request.Notes,
            Description = request.Description,
            ImagePath = request.ImagePath,
            ImportTax = request.ImportTax,
            DomesticTax = request.DomesticTax,
            LocalTax = request.LocalTax,
            HsCode = request.HsCode
        };
        await _repo.AddAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(product));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateProductRequest request)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product == null) return NotFound();

        product.ProductCode = request.ProductCode;
        product.ProductName = request.ProductName;
        product.Model = request.Model;
        product.ListPrice = request.ListPrice;
        product.StockQuantity = request.StockQuantity;
        product.Condition = request.Condition;
        product.Notes = request.Notes;
        product.Description = request.Description;
        product.ImagePath = request.ImagePath;
        product.ImportTax = request.ImportTax;
        product.DomesticTax = request.DomesticTax;
        product.LocalTax = request.LocalTax;
        product.HsCode = request.HsCode;

        await _repo.UpdateAsync(product);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product == null) return NotFound();
        await _repo.DeleteAsync(product);
        return NoContent();
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id, p.ProductCode, p.ProductName, p.Model,
        p.ListPrice, p.StockQuantity, p.Condition, p.Notes,
        p.Description, p.ImagePath, p.ImportTax, p.DomesticTax,
        p.LocalTax, p.HsCode
    );
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentRepository _repo;

    public DepartmentController(IDepartmentRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAll()
    {
        var departments = await _repo.GetAllAsync();
        return Ok(departments.Select(d => new DepartmentDto(
            d.Id, d.DepartmentCode, d.DepartmentName,
            d.ResponsiblePerson, d.Phone, d.Email,
            d.DeliveryAddress, d.Status
        )));
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<DepartmentDto>> GetByCode(string code)
    {
        var dept = await _repo.AsQueryable().FirstOrDefaultAsync(d => d.DepartmentCode == code);
        if (dept == null) return NotFound();
        return Ok(new DepartmentDto(
            dept.Id, dept.DepartmentCode, dept.DepartmentName,
            dept.ResponsiblePerson, dept.Phone, dept.Email,
            dept.DeliveryAddress, dept.Status
        ));
    }
}
