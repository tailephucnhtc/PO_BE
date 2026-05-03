namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Serial/device tracking per PO — maps to Supabase Serial_SP table.
/// </summary>
public class SerialProduct : BaseEntity
{
    public int PurchaseOrderId { get; set; }           // FK to PurchaseOrder
    public int? DetailPackingListId { get; set; }      // FK to DetailPackingList
    public int? ProductId { get; set; }                // FK to Product
    public string SerialNumber { get; set; } = null!;  
    public string? Host { get; set; }                           
    public string? DeviceId { get; set; }                       
    public string? LicenseKey { get; set; }
    public string? WindowsKey { get; set; }
    public string? Status { get; set; }                 
    public DateTime? ReceivedDate { get; set; }          
    public DateTime? WarrantyExpiry { get; set; }
    public int? ConfirmedById { get; set; }                    

    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public DetailPackingList? DetailPackingList { get; set; }
    public Product? Product { get; set; }
    public UserProfile? ConfirmedBy { get; set; }
}
