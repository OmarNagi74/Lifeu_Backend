namespace StudyApp.Domain.Entities;

public class StudyNote : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
}
