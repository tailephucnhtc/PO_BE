using System.ComponentModel.DataAnnotations.Schema;

namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Module Testing record — maps to Supabase Module_test table.
/// </summary>
[Table("Module_test")]
public class ModuleTest : BaseEntity
{
    [Column("ID_Module")]
    public string ModuleId { get; set; } = null!;

    public string? Category { get; set; }

    public string? Status { get; set; }

    [Column("Value_38.4")]
    public string? Value384 { get; set; }

    [Column("Value_2")]
    public string? Value2 { get; set; }

    [Column("Noi_San_Xuat")]
    public string? ProductionSite { get; set; }

    [Column("ID_Vota/Ecard")]
    public string? VotaEcardId { get; set; }

    public string? Tester { get; set; }

    [Column("Create at")]
    public DateTime? CreatedAt { get; set; }
}
