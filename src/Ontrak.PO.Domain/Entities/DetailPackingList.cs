namespace Ontrak.PO.Domain.Entities;

public class DetailPackingList : BaseEntity
{
    public string DetailPlNumber { get; set; } = null!;
    public int PackingListId { get; set; }
    public string? PdfUrl { get; set; }

    // Navigation
    public PackingList PackingList { get; set; } = null!;
    public ICollection<SerialProduct> Serials { get; set; } = new List<SerialProduct>();
}
