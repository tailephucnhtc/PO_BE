namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Shipment tracking — maps to Supabase DS_Tracking table.
/// </summary>
public class TrackingRecord : BaseEntity
{
    public string PoNumber { get; set; } = null!;           // "Số PO"
    public string TrackingNumber { get; set; } = null!;     // "Tracking Number"
    public string? ShippingUnit { get; set; }               // "shipping_unit"
    public DateTime? ShipDate { get; set; }                 // "Ngày đi"
    public DateTime? ArrivalDate { get; set; }              // "Ngày đến"
    public decimal? TotalCost { get; set; }                 // "Tổng tiền"
    public string? Notes { get; set; }                      // "Ghi chú"
    public string? InvoiceNumber { get; set; }              // "invoice_number"
    public int PurchaseOrderId { get; set; }

    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
}
