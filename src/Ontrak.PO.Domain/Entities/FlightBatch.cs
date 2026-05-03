namespace Ontrak.PO.Domain.Entities;

public class FlightBatch : BaseEntity
{
    public string TrackingNumber { get; set; } = null!;
    public string? Carrier { get; set; }
    public DateTime? DepartureDate { get; set; }
    public DateTime? ArrivalDate { get; set; }

    // Navigation
    public ICollection<InvoiceRecord> Invoices { get; set; } = new List<InvoiceRecord>();
}
