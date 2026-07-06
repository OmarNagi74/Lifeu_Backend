namespace StudyApp.Application.DTOs;

public class CourseGradeDto
{
    public int Id { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string GradeLetter { get; set; } = string.Empty;
    public int CreditHours { get; set; }
    public string Term { get; set; } = string.Empty;
}

public class CreateCourseGradeDto
{
    public string CourseName { get; set; } = string.Empty;
    public string GradeLetter { get; set; } = string.Empty;
    public int CreditHours { get; set; }
    public string Term { get; set; } = string.Empty;
}
