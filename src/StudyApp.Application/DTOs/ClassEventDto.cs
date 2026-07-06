namespace StudyApp.Application.DTOs;

public class ClassEventDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TimeRange { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string Type { get; set; } = "Lecture";
}

public class CreateClassEventDto
{
    public string Name { get; set; } = string.Empty;
    public string TimeRange { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string Type { get; set; } = "Lecture";
}
