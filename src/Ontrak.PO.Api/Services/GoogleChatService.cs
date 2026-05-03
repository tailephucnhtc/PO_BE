using System.Text;
using System.Text.Json;
using Ontrak.PO.Application.Interfaces;

namespace Ontrak.PO.Api.Services;

/// <summary>
/// Google Chat webhook notification service implementation
/// Sends notifications to Google Chat spaces via webhook URLs
/// </summary>
public class GoogleChatService : IGoogleChatService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<GoogleChatService> _logger;
    private readonly string? _webhookUrl;

    public GoogleChatService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<GoogleChatService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _webhookUrl = configuration["GoogleChat:WebhookUrl"];
    }

    public async Task SendPONotificationAsync(PONotificationData data)
    {
        if (string.IsNullOrEmpty(_webhookUrl))
        {
            _logger.LogWarning("Google Chat webhook URL is not configured. Skipping PO notification for {PoNumber}", data.PoNumber);
            return;
        }

        var message = BuildPONotificationMessage(data);
        await SendToGoogleChatAsync(message);
    }

    public async Task SendGoodsReceivedNotificationAsync(GoodsReceivedNotificationData data)
    {
        if (string.IsNullOrEmpty(_webhookUrl))
        {
            _logger.LogWarning("Google Chat webhook URL is not configured. Skipping goods received notification for {PoNumber}", data.PoNumber);
            return;
        }

        var message = BuildGoodsReceivedNotificationMessage(data);
        await SendToGoogleChatAsync(message);
    }

    private async Task SendToGoogleChatAsync(GoogleChatMessage message)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("GoogleChat");
            var json = JsonSerializer.Serialize(message, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(_webhookUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to send Google Chat notification. Status: {StatusCode}, Response: {Response}",
                    response.StatusCode, responseBody);
            }
            else
            {
                _logger.LogInformation("Google Chat notification sent successfully");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending Google Chat notification");
        }
    }

    private GoogleChatMessage BuildPONotificationMessage(PONotificationData data)
    {
        var desiredDate = data.DesiredDeliveryDate.HasValue
            ? data.DesiredDeliveryDate.Value.ToString("dd/MM/yyyy")
            : "Chưa xác định";

        var amount = data.TotalAmountUsd.ToString("N2");
        var department = data.Department ?? "Không xác định";
        var responsible = data.ResponsiblePerson ?? "Không xác định";

        var card = new GoogleChatCard
        {
            Header = new GoogleChatCardHeader
            {
                Title = "🛒 Đơn hàng mới được tạo",
                Subtitle = $"PO: {data.PoNumber}",
                ImageUrl = "https://img.icons8.com/color/96/0000/shopping-cart.png"
            },
            Sections = new List<GoogleChatCardSection>
            {
                new()
                {
                    Header = "Thông tin đơn hàng",
                    Widgets = new List<GoogleChatCardWidget>
                    {
                        new() { KeyValue = new GoogleChatKeyValue("Số PO", data.PoNumber) },
                        new() { KeyValue = new GoogleChatKeyValue("Bộ phận", department) },
                        new() { KeyValue = new GoogleChatKeyValue("Tổng tiền", $"${amount} USD") },
                        new() { KeyValue = new GoogleChatKeyValue("Ngày giao mong muốn", desiredDate) },
                        new() { KeyValue = new GoogleChatKeyValue("Người phụ trách", responsible) }
                    }
                }
            }
        };

        if (!string.IsNullOrEmpty(data.SystemLink))
        {
            card.Sections.Add(new GoogleChatCardSection
            {
                Widgets = new List<GoogleChatCardWidget>
                {
                    new()
                    {
                        Buttons = new List<GoogleChatButton>
                        {
                            new()
                            {
                                TextButton = new GoogleChatTextButton
                                {
                                    Text = "Xem chi tiết đơn hàng",
                                    OnClick = new GoogleChatOnClick { OpenLink = new GoogleChatOpenLink { Url = data.SystemLink } }
                                }
                            }
                        }
                    }
                }
            });
        }

        return new GoogleChatMessage { Cards = new List<GoogleChatCard> { card } };
    }

    private GoogleChatMessage BuildGoodsReceivedNotificationMessage(GoodsReceivedNotificationData data)
    {
        var confirmDate = data.ConfirmDate.ToString("dd/MM/yyyy HH:mm");

        var card = new GoogleChatCard
        {
            Header = new GoogleChatCardHeader
            {
                Title = "✅ Xác nhận nhận hàng",
                Subtitle = $"PO: {data.PoNumber}",
                ImageUrl = "https://img.icons8.com/color/96/0000/checkmark.png"
            },
            Sections = new List<GoogleChatCardSection>
            {
                new()
                {
                    Header = "Thông tin xác nhận",
                    Widgets = new List<GoogleChatCardWidget>
                    {
                        new() { KeyValue = new GoogleChatKeyValue("Số PO", data.PoNumber) },
                        new() { KeyValue = new GoogleChatKeyValue("Số lượng đã xác nhận", data.ConfirmedCount.ToString()) },
                        new() { KeyValue = new GoogleChatKeyValue("Người xác nhận", data.ConfirmerEmail) },
                        new() { KeyValue = new GoogleChatKeyValue("Ngày xác nhận", confirmDate) },
                        new() { KeyValue = new GoogleChatKeyValue("Tiến độ", data.ProgressText) }
                    }
                }
            }
        };

        if (!string.IsNullOrEmpty(data.SystemLink))
        {
            card.Sections.Add(new GoogleChatCardSection
            {
                Widgets = new List<GoogleChatCardWidget>
                {
                    new()
                    {
                        Buttons = new List<GoogleChatButton>
                        {
                            new()
                            {
                                TextButton = new GoogleChatTextButton
                                {
                                    Text = "Xem chi tiết",
                                    OnClick = new GoogleChatOnClick { OpenLink = new GoogleChatOpenLink { Url = data.SystemLink } }
                                }
                            }
                        }
                    }
                }
            });
        }

        return new GoogleChatMessage { Cards = new List<GoogleChatCard> { card } };
    }
}

// Google Chat API message structures
public class GoogleChatMessage
{
    public List<GoogleChatCard> Cards { get; set; } = new();
}

public class GoogleChatCard
{
    public GoogleChatCardHeader Header { get; set; } = new();
    public List<GoogleChatCardSection> Sections { get; set; } = new();
}

public class GoogleChatCardHeader
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ImageUrl { get; set; }
}

public class GoogleChatCardSection
{
    public string? Header { get; set; }
    public List<GoogleChatCardWidget> Widgets { get; set; } = new();
}

public class GoogleChatCardWidget
{
    public GoogleChatKeyValue? KeyValue { get; set; }
    public List<GoogleChatButton>? Buttons { get; set; }
}

public class GoogleChatKeyValue
{
    public string TopLabel { get; set; }
    public string Content { get; set; }
    public string? BottomLabel { get; set; }
    public string? Icon { get; set; }

    public GoogleChatKeyValue(string topLabel, string content)
    {
        TopLabel = topLabel;
        Content = content;
    }
}

public class GoogleChatButton
{
    public GoogleChatTextButton? TextButton { get; set; }
}

public class GoogleChatTextButton
{
    public string Text { get; set; } = string.Empty;
    public GoogleChatOnClick OnClick { get; set; } = new();
}

public class GoogleChatOnClick
{
    public GoogleChatOpenLink? OpenLink { get; set; }
}

public class GoogleChatOpenLink
{
    public string Url { get; set; } = string.Empty;
}
