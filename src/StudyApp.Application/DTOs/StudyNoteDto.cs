namespace StudyApp.Application.DTOs;

public class StudyNoteDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
}

public class CreateStudyNoteDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
}
