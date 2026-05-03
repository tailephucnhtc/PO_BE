namespace Ontrak.PO.Domain.Entities;

public class ProformaInvoice : BaseEntity
{
    public string PiNumber { get; set; } = null!;
    public int PurchaseOrderId { get; set; }
    public DateTime PiDate { get; set; }
    public string? SellerInfo { get; set; }
    public string? BuyerInfo { get; set; }
    public decimal TotalAmount { get; set; }
    public string? PdfUrl { get; set; }

    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public ICollection<InvoiceRecord> Invoices { get; set; } = new List<InvoiceRecord>();
}
