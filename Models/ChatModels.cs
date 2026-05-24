namespace SukukCompliance.Models;

public class ChatRequest
{
    public int DocumentId { get; set; }
    public string Query { get; set; } = "";
    public List<ChatHistoryItem> History { get; set; } = new();
}

public class ChatResponse
{
    public string Answer { get; set; } = "";
    public List<ChatSource> Sources { get; set; } = new();
    public string? Error { get; set; }
}

public class ChatSource
{
    public int? Page { get; set; }
    public string? Section { get; set; }
    public double Score { get; set; }
    public string? DocName { get; set; }
}

public class ChatHistoryItem
{
    public string Role { get; set; } = "";   // "user" or "assistant"
    public string Content { get; set; } = "";
}

// View model that bundles everything the Chat view needs
public class ChatViewModel
{
    public DocumentSummary Document { get; set; } = new();
    public List<ChatHistoryItem> History { get; set; } = new();
}
