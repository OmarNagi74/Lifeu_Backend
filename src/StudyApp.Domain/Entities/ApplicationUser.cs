namespace StudyApp.Domain.Entities;

public class ApplicationUser : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // "User", "Admin"
    public string University { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public int StudyHours { get; set; } = 0;
    public float DeansListProgress { get; set; } = 0;
    public double MonthlyIncome { get; set; } = 0;
    public double MonthlyBudgetLimit { get; set; } = 0;
}
