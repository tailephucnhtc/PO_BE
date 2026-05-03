namespace Ontrak.PO.Domain.Entities;

public class AppRole : BaseEntity
{
    public string RoleCode { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Permissions { get; set; } // JSON list of permissions

    public ICollection<UserProfile> Users { get; set; } = new List<UserProfile>();
}
