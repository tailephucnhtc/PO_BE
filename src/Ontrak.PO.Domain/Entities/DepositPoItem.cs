namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Link between deposit and PO — maps to Supabase deposit_po_items table.
/// </summary>
public class DepositPoItem : BaseEntity
{
    public int DepositId { get; set; }
    public string PoNumber { get; set; } = null!;
    public decimal PoAmount { get; set; }

    // Navigation
    public Deposit Deposit { get; set; } = null!;
}
