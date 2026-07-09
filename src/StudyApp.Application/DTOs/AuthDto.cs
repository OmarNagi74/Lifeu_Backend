using System.Text.Json.Serialization;

namespace StudyApp.Application.DTOs;

public class RegisterDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    [JsonPropertyName("usernameOrEmail")]
    public string? UsernameOrEmail { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    [JsonIgnore]
    public string? EffectiveIdentifier => !string.IsNullOrWhiteSpace(Identifier)
        ? Identifier
        : !string.IsNullOrWhiteSpace(UsernameOrEmail)
            ? UsernameOrEmail
            : Email;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

public class GoogleLoginDto
{
    [JsonPropertyName("idToken")]
    public string IdToken { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string University { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public int StudyHours { get; set; } = 0;
    public float DeansListProgress { get; set; } = 0;
    public double MonthlyIncome { get; set; } = 0;
    public double MonthlyBudgetLimit { get; set; } = 0;
}

public class ResetPasswordDto
{
    public string Email { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
