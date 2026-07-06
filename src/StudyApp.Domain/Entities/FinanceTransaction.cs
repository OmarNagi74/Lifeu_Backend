namespace StudyApp.Domain.Entities;

public class FinanceTransaction : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public double Amount { get; set; } // Negative for expense, positive for income
    public string Category { get; set; } = string.Empty; // "Housing", "Food", etc.
    public string DateText { get; set; } = string.Empty; // e.g. "Today • 12:45 PM"
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}
