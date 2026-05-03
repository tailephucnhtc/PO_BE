namespace Ontrak.PO.Domain.Enums;

public enum PoStatus
{
    Draft,              // Bản nháp
    PendingConfirmation,// Chờ xác nhận
    WaitingStock,       // Chờ hàng
    PendingAndWaiting,  // Chờ xác nhận & Chờ hàng
    Confirmed,          // Đã xác nhận
    Delivered,          // Đã giao
    Returned,           // Hàng đổi trả
    Sample,             // Hàng mẫu
    Cancelled           // Đã hủy
}
