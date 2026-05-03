namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Product catalog — maps to Supabase DM_SP table.
/// </summary>
public class Product : BaseEntity
{
    public string ProductCode { get; set; } = null!;    // "Mã SP"
    public string ProductName { get; set; } = null!;    // "Tên sản phẩm"
    public string? Model { get; set; }                  // "Model"
    public decimal? ListPrice { get; set; }             // "Giá niêm yết"
    public int? StockQuantity { get; set; }             // "SL hàng tồn"
    public string? Condition { get; set; }              // "Tình trạng"
    public string? Notes { get; set; }                  // "Ghi chú"
    public string? Description { get; set; }            // "Mô tả"
    public string? ImagePath { get; set; }              // "Hình ảnh"
    public decimal? ImportTax { get; set; }
    public decimal? DomesticTax { get; set; }
    public decimal? LocalTax { get; set; }
    public string? HsCode { get; set; }
}
