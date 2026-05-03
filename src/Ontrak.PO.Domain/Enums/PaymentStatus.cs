namespace Ontrak.PO.Domain.Enums;

public enum PaymentStatus
{
    Unpaid,         // Chưa thanh toán
    PartiallyPaid,  // Thanh toán 1 phần
    FullyPaid,      // Đã thanh toán đủ
    Returned,       // Hàng đổi trả
    Sample          // Hàng mẫu
}
