using System.ComponentModel.DataAnnotations.Schema;

namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Product Testing record — maps to Supabase Hachi table.
/// </summary>
[Table("Hachi")]
public class ProductTest : BaseEntity
{
    [Column("ID_Product")]
    public string ProductId { get; set; } = null!;

    [Column("ID_Lan")]
    public string? LanId { get; set; }

    [Column("ID_Jitter")]
    public string? JitterId { get; set; }

    [Column("ID_DW3000")]
    public string? Dw3000Id { get; set; }

    [Column("Noi_San_Xuat")]
    public string? ProductionSite { get; set; }

    public string? Status { get; set; }

    [Column("Vi_SAI")]
    public string? ViSai { get; set; }

    [Column("Create at")]
    public DateTime? CreatedAt { get; set; }

    [Column("Updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
