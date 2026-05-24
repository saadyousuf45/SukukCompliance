namespace SukukCompliance.Models;

public class ChecklistQuestionModel
{
    public string Id { get; set; } = "";
    public string Section { get; set; } = "";
    public string Subsection { get; set; } = "";
    public string Question { get; set; } = "";
    public string StatusType { get; set; } = "Weighted";
    public int Weight { get; set; }
    public string Reference { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class ChecklistStats
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public Dictionary<string, int> BySection { get; set; } = new();
}
