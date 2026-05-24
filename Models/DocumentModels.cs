namespace SukukCompliance.Models;

public class DocumentSummary
{
    public int Id { get; set; }
    public string Filename { get; set; } = "";
    public string UploadedAt { get; set; } = "";
    public int ChunkCount { get; set; }
}

public class DocumentDetail
{
    public int DocumentId { get; set; }
    public int ChunkCount { get; set; }
    public List<DocumentChunk> Chunks { get; set; } = new();
}

public class DocumentChunk
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public int? PageNumber { get; set; }
    public string? SectionHeading { get; set; }
}

public class UploadResult
{
    public int DocumentId { get; set; }
    public string Filename { get; set; } = "";
    public int ChunkCount { get; set; }
    public string? Error { get; set; }
}
