namespace StudyApp.Application.DTOs;

public class ExamDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public string? Location { get; set; }
    public int? SubjectId { get; set; }
    public string? Notes { get; set; }
}
