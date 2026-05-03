namespace Ontrak.PO.Application.Interfaces;

/// <summary>
/// Interface for Google Chat webhook notification service
/// </summary>
public interface IGoogleChatService
{
    /// <summary>
    /// Send a notification to Google Chat when a new PO is created
    /// </summary>
    Task SendPONotificationAsync(PONotificationData data);

    /// <summary>
    /// Send a notification when goods are confirmed received
    /// </summary>
    Task SendGoodsReceivedNotificationAsync(GoodsReceivedNotificationData data);
}

/// <summary>
/// Data for PO creation notification
/// </summary>
public record PONotificationData(
    string PoNumber,
    string? Department,
    decimal TotalAmountUsd,
    DateTime? DesiredDeliveryDate,
    string? ResponsiblePerson,
    string? SystemLink
);

/// <summary>
/// Data for goods received confirmation notification
/// </summary>
public record GoodsReceivedNotificationData(
    string PoNumber,
    int ConfirmedCount,
    string ConfirmerEmail,
    DateTime ConfirmDate,
    string ProgressText,
    string? SystemLink
);
