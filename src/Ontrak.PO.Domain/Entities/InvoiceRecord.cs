namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Invoice header — maps to Supabase Invoice_Records table.
/// </summary>
public class InvoiceRecord : BaseEntity
{
    public string InvoiceNumber { get; set; } = null!;
    public int ProformaInvoiceId { get; set; }          // FK to PI (1 PI -> Many Invoices)
    public int? FlightBatchId { get; set; }             // FK to FlightBatch
    public int? DeclarationId { get; set; }             // FK to CustomsDeclaration
    public DateTime? InvoiceDate { get; set; }
    public string? CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public string? Status { get; set; }
    public string? Notes { get; set; }
    public string? PdfUrl { get; set; }

    // Navigation
    public ProformaInvoice ProformaInvoice { get; set; } = null!;
    public FlightBatch? FlightBatch { get; set; }
    public CustomsDeclaration? CustomsDeclaration { get; set; }
    public PackingList? PackingList { get; set; }
    public ICollection<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();
    public ICollection<OtherCost> OtherCosts { get; set; } = new List<OtherCost>();
}
