namespace Bookstore2k9.Models.ViewModels;

public class ChatbotAskRequest
{
    public string Message { get; set; } = string.Empty;
}

public class ChatbotCardDto
{
    public string Type { get; set; } = "book"; // book | usedbook | document | contact
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string PriceText { get; set; } = string.Empty;
    public string? OriginalPriceText { get; set; }
    public string ImageUrl { get; set; } = "/images/placeholder-book.svg";
    public string Url { get; set; } = "/";
    public string ActionLabel { get; set; } = "Xem / Mua ngay";
    public string? Badge { get; set; }
}

public class ChatbotAskResponse
{
    public string Reply { get; set; } = string.Empty;
    public string Mode { get; set; } = "smart-local"; // gemini | smart-local
    public List<ChatbotCardDto> Items { get; set; } = new();
    public List<string> SuggestedPrompts { get; set; } = new();
}
