namespace StudyApp.Domain.Entities;

public class StudyResource : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // "Textbooks", "Study Materials", "Academic Articles", "Other"
    public string Notes { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string DateAdded { get; set; } = string.Empty;
}
