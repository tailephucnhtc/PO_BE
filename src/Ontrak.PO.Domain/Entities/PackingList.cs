namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Packing list — maps to Supabase Packing_Lists table.
/// </summary>
public class PackingList : BaseEntity
{
    public string PackingNumber { get; set; } = null!;
    public int InvoiceRecordId { get; set; }            // FK to Invoice
    public DateTime? ShipDate { get; set; }
    public string? ItemsInfo { get; set; }              // JSON array of packing items
    public string? Notes { get; set; }
    public string? Status { get; set; }
    public string? PdfUrl { get; set; }

    public InvoiceRecord InvoiceRecord { get; set; } = null!;
    public DetailPackingList? DetailPackingList { get; set; }
}
