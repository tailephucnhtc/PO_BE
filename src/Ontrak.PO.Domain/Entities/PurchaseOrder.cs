namespace Ontrak.PO.Domain.Entities;

/// <summary>
/// Purchase Order header — maps to Supabase DS_PO table.
/// </summary>
public class PurchaseOrder : BaseEntity
{
    public int? Stt { get; set; }
    public string PoNumber { get; set; } = null!;          // "Số PO"
    public int? CustomerId { get; set; }                    // Requesting User (Customer)
    public string? Department { get; set; }                 // "Bộ phận"
    public string? DeliveryAddress { get; set; }            // "Địa chỉ giao"
    public DateTime? OrderDate { get; set; }                // "Ngày đặt"
    public DateTime? ConfirmDate { get; set; }              // "Ngày xác nhận" - BR-03
    public DateTime? DesiredDeliveryDate { get; set; }      // "Ngày giao mong muốn"
    public string? ResponsiblePerson { get; set; }          // "Người phụ trách"
    public int? LeadTimeDays { get; set; }                  // "Lead Time"
    public decimal TotalAmountUsd { get; set; }             // "Tổng tiền (USD)"
    public decimal PaidAmountUsd { get; set; }              // "Đã thanh toán (USD)"
    public decimal RemainingAmountUsd { get; set; }         // "Còn phải trả (USD)"
    public string DeliveryStatus { get; set; } = "Chờ xác nhận"; // "Trạng thái giao hàng"
    public string PaymentStatus { get; set; } = "Chưa thanh toán"; // "Thanh toán"
    public string? Notes { get; set; }                      // "Ghi chú"
    public string? PoFileLink { get; set; }                 // "Link file PO"
    public string? TrackingNumber { get; set; }             // "Tracking Number"
    public string? ConsigneeAddress { get; set; }
    public bool ShowConsignee { get; set; }
    public string? BuyerAddress { get; set; }

    // Navigation properties
    public UserProfile? Customer { get; set; }
    public ProformaInvoice? ProformaInvoice { get; set; }
    public ICollection<PurchaseOrderDetail> Details { get; set; } = new List<PurchaseOrderDetail>();
    public ICollection<SerialProduct> Serials { get; set; } = new List<SerialProduct>();
    public ICollection<TaxRecord> TaxRecords { get; set; } = new List<TaxRecord>();
    public ICollection<TrackingRecord> TrackingRecords { get; set; } = new List<TrackingRecord>();
}
