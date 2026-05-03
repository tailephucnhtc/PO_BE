namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Deposit (payment) record — maps to Supabase deposit_history table.
/// </summary>
public class Deposit : BaseEntity
{
    public decimal Amount { get; set; }
    public DateTime DepositDate { get; set; }
    public string? Quarter { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public ICollection<DepositPoItem> PoItems { get; set; } = new List<DepositPoItem>();
}
