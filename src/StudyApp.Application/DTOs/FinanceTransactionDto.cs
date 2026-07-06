namespace StudyApp.Application.DTOs;

public class FinanceTransactionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public long Timestamp { get; set; }
}

public class CreateFinanceTransactionDto
{
    public string Title { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
}
