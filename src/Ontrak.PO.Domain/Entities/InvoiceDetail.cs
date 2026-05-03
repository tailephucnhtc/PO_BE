namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Invoice line item — maps to Supabase Invoice_Details table.
/// </summary>
public class InvoiceDetail : BaseEntity
{
    public int InvoiceRecordId { get; set; }
    public string? ProductName { get; set; }
    public string? Model { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    // Navigation
    public InvoiceRecord InvoiceRecord { get; set; } = null!;
}
