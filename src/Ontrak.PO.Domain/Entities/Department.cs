namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Department / usage unit — maps to Supabase BoPhan_sudung table.
/// </summary>
public class Department : BaseEntity
{
    public string DepartmentCode { get; set; } = null!;     // "Mã BP"
    public string DepartmentName { get; set; } = null!;     // "Tên bộ phận"
    public string? ResponsiblePerson { get; set; }          // "Người phụ trách"
    public string? Phone { get; set; }                      // "Điện thoại"
    public string? Email { get; set; }                      // "Email"
    public string? DeliveryAddress { get; set; }            // "Địa chỉ giao hàng"
    public string? Status { get; set; }                     // "Trạng thái"
}
