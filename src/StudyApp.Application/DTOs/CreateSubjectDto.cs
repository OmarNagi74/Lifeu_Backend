namespace StudyApp.Application.DTOs;

public class CreateSubjectDto
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Color { get; set; }
    public string? Icon { get; set; }
}
