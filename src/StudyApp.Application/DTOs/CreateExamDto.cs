namespace StudyApp.Application.DTOs;

public class CreateExamDto
{
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public string? Location { get; set; }
    public int? SubjectId { get; set; }
    public string? Notes { get; set; }
}
