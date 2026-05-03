namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// User profile for authentication — maps to Supabase user_profiles table.
/// </summary>
public class UserProfile : BaseEntity
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? FullName { get; set; }
    public int AppRoleId { get; set; }
    public int? DepartmentId { get; set; }
    public string Status { get; set; } = "active";
    public string? AvatarUrl { get; set; }
    public string? Phone { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public AppRole AppRole { get; set; } = null!;
    public Department? Department { get; set; }
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    public ICollection<SerialProduct> ConfirmedSerials { get; set; } = new List<SerialProduct>();
    public ICollection<CustomsDeclaration> Declarations { get; set; } = new List<CustomsDeclaration>();
}
