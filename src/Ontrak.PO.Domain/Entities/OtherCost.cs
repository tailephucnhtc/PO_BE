namespace Ontrak.PO.Domain.Entities;

public class OtherCost : BaseEntity
{
    public int InvoiceRecordId { get; set; }
    public string CostType { get; set; } = null!;
    public decimal Amount { get; set; }
    public bool IsRequirePayment { get; set; }
    public string PaymentStatus { get; set; } = "Chưa thanh toán"; // Chưa thanh toán, Đã thanh toán
    public string? Notes { get; set; }

    // Navigation
    public InvoiceRecord InvoiceRecord { get; set; } = null!;
}
