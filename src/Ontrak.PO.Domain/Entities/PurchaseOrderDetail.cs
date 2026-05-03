namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// PO line item — maps to Supabase Chi_tiet_PO table.
/// </summary>
public class PurchaseOrderDetail : BaseEntity
{
    public string PoNumber { get; set; } = null!;       // "Số PO" (FK)
    public string? ProductName { get; set; }             // "Sản phẩm"
    public string? Model { get; set; }                   // "Model"
    public int Quantity { get; set; }                    // "Số lượng"
    public decimal UnitPrice { get; set; }               // "Đơn giá"
    public string? Discount { get; set; }                // "Chiết khấu" (can be % or amount)
    public decimal TotalPrice { get; set; }              // "Thành tiền"
    public decimal DepositDeduction { get; set; }        // "Trừ tiền đặt cọc"
    public bool IsSample { get; set; }                   // "Hàng mẫu"

    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
}
