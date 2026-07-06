namespace StudyApp.Application.DTOs;

public class StudyTaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public bool IsCompleted { get; set; }
    public string Category { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
}

public class CreateStudyTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public string Category { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
}
