namespace StudyApp.Application.DTOs;

public class UpdateProfileDto
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? University { get; set; }
    public string? Faculty { get; set; }
    public int? StudyHours { get; set; }
    public float? DeansListProgress { get; set; }
    public double? MonthlyIncome { get; set; }
    public double? MonthlyBudgetLimit { get; set; }
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class UserSettingsDto
{
    public string Theme { get; set; } = "system";
    public string Language { get; set; } = "en";
    public bool NotificationsEnabled { get; set; } = true;
}

public class ChatMessageRequestDto
{
    public string Message { get; set; } = string.Empty;
}

public class ChatResponseDto
{
    public int Id { get; set; }
    public string UserMessage { get; set; } = string.Empty;
    public string BotResponse { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class SystemPromptDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
}

public class FocusSessionDto
{
    public int Id { get; set; }
    public int Duration { get; set; }
    public string Type { get; set; } = "completed";
    public string CompletedAt { get; set; } = string.Empty;
}

public class CreateFocusSessionDto
{
    public int Duration { get; set; }
    public string Type { get; set; } = "focus";
}

public class FocusStatsDto
{
    public int TotalSessions { get; set; }
    public int TotalMinutes { get; set; }
    public double AverageSessionLength { get; set; }
    public int CurrentStreak { get; set; }
}

public class NotificationSettingsDto
{
    public bool TaskReminders { get; set; } = true;
    public bool ClassReminders { get; set; } = true;
    public bool GradeUpdates { get; set; } = true;
    public bool StudyReminders { get; set; } = true;
}

public class NotificationRegistrationDto
{
    public string Token { get; set; } = string.Empty;
    public string Platform { get; set; } = "android";
}

public class FinanceSummaryDto
{
    public double TotalIncome { get; set; }
    public double TotalExpenses { get; set; }
    public double Balance { get; set; }
    public string BudgetStatus { get; set; } = string.Empty;
}

public class DashboardStatsDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int TotalClasses { get; set; }
    public double CurrentGpa { get; set; }
    public double TotalStudyHours { get; set; }
    public int UpcomingDeadlines { get; set; }
}

public class SyncDeltaDto
{
    public List<object> Tasks { get; set; } = new();
    public List<object> Classes { get; set; } = new();
    public List<object> Notes { get; set; } = new();
    public List<object> Grades { get; set; } = new();
    public List<object> Resources { get; set; } = new();
    public List<object> Transactions { get; set; } = new();
    public string ServerTimestamp { get; set; } = string.Empty;
}

public class SyncBatchRequestDto
{
    public List<object>? Tasks { get; set; }
    public List<object>? Classes { get; set; }
    public List<object>? Notes { get; set; }
    public List<object>? Grades { get; set; }
    public List<object>? Resources { get; set; }
    public List<object>? Transactions { get; set; }
}

public class SyncBatchResponseDto
{
    public int SyncedCount { get; set; }
    public string ServerTimestamp { get; set; } = string.Empty;
}

public class AvatarUrlDto
{
    public string Url { get; set; } = string.Empty;
}
