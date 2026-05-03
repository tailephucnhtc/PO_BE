namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Tax / customs / freight record per PO — maps to Supabase PO_Tax table.
/// </summary>
public class TaxRecord : BaseEntity
{
    public string PoNumber { get; set; } = null!;                   // "Số PO"
    public string? CcjOrder { get; set; }                           // "CCJ Order"
    public string? InvoiceNumber { get; set; }                      // "Invoice Number"
    public decimal? OrderValueHardware { get; set; }                // "Order value (Hardware)"
    public decimal? OrderDevices { get; set; }                      // "Order (Devices)"
    public decimal? OrderValue { get; set; }                        // "Order Value"
    public string? TrackingNumber { get; set; }                     // "Tracking Number"
    public DateTime? ArrivalDate { get; set; }                      // "Arrival Date"
    public decimal? FreightVnd { get; set; }                        // "Freight (VND)"
    public decimal? FreightUsd { get; set; }                        // "Freight (USD)"
    public decimal? TaxVnd { get; set; }                            // "Tax (VND)"
    public decimal? TaxUsd { get; set; }                            // "Tax (USD)"
    public decimal? TotalVnd { get; set; }                          // "Total (VND)"
    public decimal? TotalUsd { get; set; }                          // "Total (USD)"
    public string? TaxPaymentStatus { get; set; }                   // "Payment Status"
    public decimal? ExchangeRate { get; set; }                      // "Exchange Rate"
    public string? DisbursementDetails { get; set; }                // JSON string for breakdown
    public string? TaxBreakdown { get; set; }                       // JSON string for breakdown
    public string? FreightBreakdown { get; set; }                   // JSON string for breakdown

    // Navigation
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
}
