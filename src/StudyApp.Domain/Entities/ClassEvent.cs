namespace StudyApp.Domain.Entities;

public class ClassEvent : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string TimeRange { get; set; } = string.Empty; // e.g., "10:00 AM - 11:30 AM"
    public string DayOfWeek { get; set; } = string.Empty; // e.g., "Mon", "Tue"
    public string Type { get; set; } = "Lecture"; // "Lecture", "Lab", "Seminar"
}
