namespace StudyApp.Application.DTOs;

public class StudyResourceDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string DateAdded { get; set; } = string.Empty;
}

public class CreateStudyResourceDto
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
}
