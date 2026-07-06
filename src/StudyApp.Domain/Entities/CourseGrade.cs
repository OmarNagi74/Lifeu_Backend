namespace StudyApp.Domain.Entities;

public class CourseGrade : BaseEntity
{
    public string CourseName { get; set; } = string.Empty;
    public string GradeLetter { get; set; } = string.Empty; // "A+", "B", etc.
    public int CreditHours { get; set; } // e.g. 3, 4
    public string Term { get; set; } = string.Empty; // e.g. "Fall 2025"
}
