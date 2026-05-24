namespace SukukCompliance.Models;

public class ComplianceCheckRequest
{
    public List<int> DocumentIds { get; set; } = new();
    public List<string>? QuestionIds { get; set; }
}

public class ComplianceSummary
{
    public int Total { get; set; }
    public int Compliant { get; set; }
    public int NonCompliant { get; set; }
    public int NotApplicable { get; set; }
    public int NeedsReview { get; set; }
    public double Score { get; set; }
    public List<int> DocumentIds { get; set; } = new();
    public List<string> DocumentNames { get; set; } = new();
}

public class ComplianceResult
{
    public string QuestionId { get; set; } = "";
    public string Section { get; set; } = "";
    public string Subsection { get; set; } = "";
    public string Question { get; set; } = "";
    public string Status { get; set; } = "";
    public string Reasoning { get; set; } = "";
    public double Confidence { get; set; }
    public List<string> Sources { get; set; } = new();
}

public class ComplianceCheckResponse
{
    public int CheckId { get; set; }
    public ComplianceSummary Summary { get; set; } = new();
    public List<ComplianceResult> Results { get; set; } = new();
    public string? Error { get; set; }
}

public class AsyncJobResponse
{
    public string JobId { get; set; } = "";
    public string Status { get; set; } = "";   // processing / completed / failed
    public string? StartedAt { get; set; }
    public ComplianceCheckResponse? Result { get; set; }
    public string? Error { get; set; }
}

public class ComplianceHistoryItem
{
    public int Id { get; set; }
    public string CheckType { get; set; } = "";
    public string CreatedAt { get; set; } = "";
    public ComplianceSummary? Summary { get; set; }
}

// View model for the run-check page
public class RunComplianceViewModel
{
    public List<DocumentSummary> Documents { get; set; } = new();
    public List<ChecklistQuestionModel> Questions { get; set; } = new();
}
