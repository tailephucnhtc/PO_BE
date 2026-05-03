namespace Ontrak.PO.Domain.Entities;

public class CustomsDeclaration : BaseEntity
{
    public string DeclarationNumber { get; set; } = null!;
    public int? CreatedById { get; set; }
    public string? PdfUrl { get; set; }

    // Navigation
    public UserProfile? CreatedBy { get; set; }
    public ICollection<InvoiceRecord> Invoices { get; set; } = new List<InvoiceRecord>();
}
