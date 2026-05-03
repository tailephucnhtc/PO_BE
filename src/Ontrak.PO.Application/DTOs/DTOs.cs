namespace Ontrak.PO.Application.DTOs;

// ─── App Role DTOs ──────────────────────────────────────────────
public record AppRoleDto(int Id, string RoleCode, string RoleName, string? Description, string? Permissions);

// ─── User Profile DTOs ──────────────────────────────────────────
public record UserProfileDto(
    int Id, string Username, string Email, string? FullName,
    int AppRoleId, string? Department, string Status, string? AvatarUrl, string? Phone, AppRoleDto? Role
);
public record LoginRequest(string Identifier, string Password);
public record RegisterRequest(string Username, string Email, string Password, string? FullName, int AppRoleId);
public record AuthResponse(string Token, string Username, string Email, string RoleCode, DateTime Expiration);

// ─── PO DTOs ────────────────────────────────────────────────────
public record PoListItemDto(
    int Id, int? Stt, string PoNumber, string? Department, string? DeliveryAddress,
    DateTime? OrderDate, DateTime? ConfirmDate, DateTime? DesiredDeliveryDate, string? ResponsiblePerson,
    int? LeadTimeDays, decimal TotalAmountUsd, decimal PaidAmountUsd, decimal RemainingAmountUsd,
    string DeliveryStatus, string PaymentStatus, string? Notes, string? PoFileLink,
    string? ConsigneeAddress, bool ShowConsignee, string? BuyerAddress, decimal DeductionAmount,
    int? CustomerId, string? TrackingNumber,
    List<PoDetailDto>? Details = null
);

public record PoDetailDto(
    int Id, string PoNumber, string? ProductName, string? Model,
    int Quantity, decimal UnitPrice, string? Discount, decimal TotalPrice,
    decimal DepositDeduction, bool IsSample
);

public record CreatePoRequest(
    string? Department, string? DeliveryAddress, string? ResponsiblePerson,
    DateTime? DesiredDeliveryDate, int? LeadTimeDays, string? PaymentStatus,
    string? Notes, bool IsDraft, decimal? DepositPercent, string? ManualPoNumber, DateTime? ManualOrderDate,
    int? CustomerId,
    List<CreatePoDetailRequest> Products
);

public record CreatePoDetailRequest(
    string ProductName, string? Model, int Quantity,
    decimal UnitPrice, string Discount, decimal Total,
    decimal? DepositDeduction, bool? IsSample
);

public record UpdatePoRequest(
    string? Department, string? DeliveryAddress, string? ResponsiblePerson,
    DateTime? DesiredDeliveryDate, DateTime? OrderDate, DateTime? ConfirmDate,
    int? LeadTimeDays, string? PaymentStatus, string? DeliveryStatus, string? Notes,
    decimal? PaidAmount, decimal? RemainingAmount,
    string? ConsigneeAddress, bool? ShowConsignee, string? BuyerAddress,
    string? NewPoNumber, int? CustomerId,
    List<CreatePoDetailRequest>? Products
);
public record UpdatePoLinkRequest(string Link);
public record UpdatePoStatusRequest(string Status);

// ─── Proforma Invoice DTOs ──────────────────────────────────────
public record ProformaInvoiceDto(
    int Id, string PiNumber, int PurchaseOrderId, DateTime PiDate,
    string? SellerInfo, string? BuyerInfo, decimal TotalAmount, string? PdfUrl
);
public record CreatePiRequest(
    string PiNumber, int PurchaseOrderId, DateTime PiDate,
    string? SellerInfo, string? BuyerInfo, decimal TotalAmount, string? PdfUrl
);

// ─── Invoice DTOs ───────────────────────────────────────────────
public record InvoiceRecordDto(
    int Id, string InvoiceNumber, int ProformaInvoiceId, int? FlightBatchId, int? DeclarationId,
    DateTime? InvoiceDate, string? CustomerName, decimal TotalAmount, string Currency,
    string? Status, string? Notes, string? PdfUrl, List<InvoiceDetailDto> Details, List<OtherCostDto> OtherCosts,
    string? PoNumber = null
);

public record InvoiceDetailDto(
    int Id, int InvoiceRecordId, string? ProductName, string? Model,
    int Quantity, decimal UnitPrice, decimal TotalPrice
);

public record CreateInvoiceRequest(
    string InvoiceNumber, int ProformaInvoiceId, int? FlightBatchId, int? DeclarationId,
    DateTime? InvoiceDate, string? CustomerName, decimal TotalAmount, string? Currency,
    string? Status, string? Notes, string? PdfUrl,
    List<CreateInvoiceDetailRequest>? Details, List<CreateOtherCostRequest>? OtherCosts
);

public record CreateInvoiceDetailRequest(
    string? ProductName, string? Model, int Quantity,
    decimal UnitPrice, decimal TotalPrice
);

// ─── Other Cost DTOs ────────────────────────────────────────────
public record OtherCostDto(
    int Id, int InvoiceRecordId, string CostType, decimal Amount,
    bool IsRequirePayment, string PaymentStatus, string? Notes
);
public record CreateOtherCostRequest(
    string CostType, decimal Amount, bool IsRequirePayment,
    string PaymentStatus, string? Notes
);

// ─── Batch Tracking & Customs DTOs ──────────────────────────────
public record FlightBatchInvoiceDto(
    int InvoiceId, string InvoiceNumber, string PoNumber,
    DateTime? InvoiceDate, decimal TotalAmount
);
public record FlightBatchDto(
    int Id, string TrackingNumber, string? Carrier,
    DateTime? DepartureDate, DateTime? ArrivalDate,
    List<int> InvoiceIds, List<FlightBatchInvoiceDto> Invoices
);
public record CreateFlightBatchRequest(
    string TrackingNumber, string? Carrier,
    DateTime? DepartureDate, DateTime? ArrivalDate,
    List<int>? InvoiceIds
);
public record AssignFlightBatchInvoicesRequest(List<int> InvoiceIds);
public record CustomsDeclarationInvoiceDto(
    int InvoiceId, string InvoiceNumber, string PoNumber,
    DateTime? InvoiceDate, decimal TotalAmount, string Currency
);
public record CustomsDeclarationDto(
    int Id, string DeclarationNumber, int? CreatedById, string? PdfUrl,
    DateTime CreatedAt, List<int> InvoiceIds, List<CustomsDeclarationInvoiceDto> Invoices,
    string? SellerInfo, string? BuyerInfo, decimal TotalAmount
);
public record CreateCustomsDeclarationRequest(
    string? DeclarationNumber, List<int>? InvoiceIds, string? PdfUrl
);

// ─── Config DTOs (Product, Dept) ────────────────────────────────
public record ProductDto(
    int Id, string ProductCode, string ProductName, string? Model,
    decimal? ListPrice, int? StockQuantity, string? Condition, string? Notes,
    string? Description, string? ImagePath, decimal? ImportTax, decimal? DomesticTax,
    decimal? LocalTax, string? HsCode
);
public record CreateProductRequest(
    string ProductCode, string ProductName, string? Model,
    decimal? ListPrice, int? StockQuantity, string? Condition, string? Notes,
    string? Description, string? ImagePath, decimal? ImportTax = null,
    decimal? DomesticTax = null, decimal? LocalTax = null, string? HsCode = null
);
public record DepartmentDto(
    int Id, string DepartmentCode, string DepartmentName,
    string? ResponsiblePerson, string? Phone, string? Email,
    string? DeliveryAddress, string? Status
);

// ─── Packing & Detail Packing DTOs ──────────────────────────────
public record PackingListDto(
    int Id, string PackingNumber, int InvoiceRecordId,
    DateTime? ShipDate, string? ItemsInfo, string? Notes, string? Status, string? PdfUrl
);
public record CreatePackingListRequest(
    string PackingNumber, string PoNumber,
    DateTime? ShipDate, string? Items, string? Notes, string? Status
);
public record DetailPackingListDto(
    int Id, string DetailPlNumber, int PackingListId, string? PdfUrl
);
public record CreateDetailPackingListRequest(
    string DetailPlNumber, int PackingListId, string? PdfUrl,
    List<CreateSerialRequest> Serials
);

// ─── Serial DTOs ────────────────────────────────────────────────
public record SerialDto(
    int Id, int PurchaseOrderId, int? DetailPackingListId, int? ProductId,
    string SerialNumber, string? Host, string? DeviceId, string? LicenseKey,
    string? WindowsKey, string? Status, DateTime? ReceivedDate,
    DateTime? WarrantyExpiry, int? ConfirmedById
);
// For auto-insert from DetailPackingList
public record CreateSerialRequest(
    int PurchaseOrderId, int? DetailPackingListId, int? ProductId, string SerialNumber, string? Host, string? DeviceId,
    string? LicenseKey, string? WindowsKey,
    string? Status, DateTime? ReceivedDate, DateTime? WarrantyExpiry, int? ConfirmedById
);
public record BulkUpdateSerialStatusRequest(
    List<int> Ids, string Status, int? ConfirmedById
);
public record AssignSerialsRequest(List<int> Ids);
public record UnassignSerialsRequest(List<int> Ids);

// ─── Deposit & Tax DTOs (Preserved) ─────────────────────────────
public record TaxRecordDto(
    int Id, string PoNumber, string? CcjOrder, string? InvoiceNumber,
    decimal? OrderValueHardware, decimal? OrderDevices, decimal? OrderValue,
    string? TrackingNumber, DateTime? ArrivalDate,
    decimal? FreightVnd, decimal? FreightUsd, decimal? TaxVnd, decimal? TaxUsd,
    decimal? TotalVnd, decimal? TotalUsd, string? TaxPaymentStatus, decimal? ExchangeRate,
    string? DisbursementDetails, string? TaxBreakdown, string? FreightBreakdown
);
public record DepositDto(
    int Id, decimal Amount, DateTime DepositDate, string? Quarter,
    string? Notes, List<DepositPoItemDto> PoItems
);
public record DepositPoItemDto(int Id, int DepositId, string PoNumber, decimal PoAmount);

// ─── Product Testing (Hachi) DTOs ───────────────────────────────
public record ProductTestDto(
    int Id, string ProductId, string? LanId, string? JitterId,
    string? Dw3000Id, string? ProductionSite, string? Status,
    string? ViSai, DateTime? CreatedAt, DateTime? UpdatedAt
);

// ─── Module Testing DTOs ────────────────────────────────────────
public record ModuleTestDto(
    int Id, string ModuleId, string? Category, string? Status,
    string? Value384, string? Value2, string? ProductionSite,
    string? VotaEcardId, string? Tester, DateTime? CreatedAt
);
public record CreateModuleTestRequest(
    string ModuleId, string? Category, string? Status,
    string? Value384, string? Value2, string? ProductionSite,
    string? VotaEcardId, string? Tester, DateTime? CreatedAt = null
);
public record CreateProductTestRequest(
    string ProductId, string? LanId, string? JitterId,
    string? Dw3000Id, string? ProductionSite, string? Status,
    string? ViSai
);
public record CreateTaxRequest(
    string PoNumber, string? CcjOrder, string? InvoiceNumber,
    decimal? OrderValueHardware, decimal? OrderDevices, decimal? OrderValue,
    string? TrackingNumber, DateTime? ArrivalDate,
    decimal? FreightVnd, decimal? FreightUsd, decimal? TaxVnd, decimal? TaxUsd,
    decimal? TotalVnd, decimal? TotalUsd, string? TaxPaymentStatus, decimal? ExchangeRate,
    string? DisbursementDetails = null, string? TaxBreakdown = null, string? FreightBreakdown = null
);
public record CreateDepositRequest(
    decimal Amount, DateTime DepositDate, string? Quarter,
    string? Notes, List<CreateDepositPoItemRequest>? PoItems
);
public record CreateDepositPoItemRequest(string PoNumber, decimal PoAmount);
public record CreateTrackingRequest(
    string PoNumber, string TrackingNumber, string? ShippingUnit,
    DateTime? ShipDate, DateTime? ArrivalDate, decimal? TotalCost,
    string? Notes, string? InvoiceNumber
);
public record TrackingRecordDto(
    int Id, string PoNumber, string TrackingNumber, string? ShippingUnit,
    DateTime? ShipDate, DateTime? ArrivalDate, decimal? TotalCost,
    string? Notes, string? InvoiceNumber
);

// ─── Dashboard & Exchange DTOs ──────────────────────────────────
public record DashboardSummaryDto(
    decimal TotalAmount, decimal PaidAmount, decimal UnpaidAmount,
    int TotalCount, int ThisMonthCount, int ReturnCount, decimal ReturnAmount
);
public record MonthlyTotalsDto(List<string> Labels, List<decimal> Totals, List<decimal> Paid);
public record PaymentDistributionDto(List<string> Labels, List<decimal> Data, List<string> Colors);
public record ProductStatsDto(List<string> Labels, List<int> Data);
public record ExchangeRateDto(decimal Rate, DateTime Timestamp);
