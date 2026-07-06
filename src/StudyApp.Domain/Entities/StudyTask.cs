namespace StudyApp.Domain.Entities;

public class StudyTask : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium"; // "High", "Medium", "Done"
    public bool IsCompleted { get; set; }
    public string Category { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
}
