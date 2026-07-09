using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;
using StudyApp.Domain.Entities;
using StudyApp.Domain.Interfaces;
using System.Security.Claims;

namespace StudyApp.API.Controllers;

public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;
    private readonly IGenericRepository<ApplicationUser> _userRepo;
    private readonly IPasswordHasher _passwordHasher;

    public AuthController(IAuthService authService, IGenericRepository<ApplicationUser> userRepo, IPasswordHasher passwordHasher)
    {
        _authService = authService;
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        try
        {
            var result = await _authService.RegisterAsync(dto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        try
        {
            var result = await _authService.LoginAsync(dto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("google-login")]
    public async Task<ActionResult<AuthResponseDto>> GoogleLogin(GoogleLoginDto dto)
    {
        try
        {
            var result = await _authService.GoogleLoginAsync(dto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<UserDto>> GetProfile()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var user = await _authService.GetUserByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        return Ok(user);
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<UserDto>> UpdateProfile(UpdateProfileDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var user = await _userRepo.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        if (!string.IsNullOrWhiteSpace(dto.Username))
        {
            user.Username = dto.Username.Trim();
        }

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            user.Email = dto.Email.Trim().ToLowerInvariant();
        }

        if (!string.IsNullOrWhiteSpace(dto.University))
        {
            user.University = dto.University.Trim();
        }

        if (!string.IsNullOrWhiteSpace(dto.Faculty))
        {
            user.Faculty = dto.Faculty.Trim();
        }

        if (dto.StudyHours.HasValue)
        {
            user.StudyHours = dto.StudyHours.Value;
        }

        if (dto.DeansListProgress.HasValue)
        {
            user.DeansListProgress = dto.DeansListProgress.Value;
        }

        if (dto.MonthlyIncome.HasValue)
        {
            user.MonthlyIncome = dto.MonthlyIncome.Value;
        }

        if (dto.MonthlyBudgetLimit.HasValue)
        {
            user.MonthlyBudgetLimit = dto.MonthlyBudgetLimit.Value;
        }

        await _userRepo.UpdateAsync(user);

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            University = user.University,
            Faculty = user.Faculty,
            StudyHours = user.StudyHours,
            DeansListProgress = user.DeansListProgress,
            MonthlyIncome = user.MonthlyIncome,
            MonthlyBudgetLimit = user.MonthlyBudgetLimit
        });
    }

    [Authorize]
    [HttpPut("password")]
    public async Task<IActionResult> ChangePasswordPut(ChangePasswordDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var user = await _userRepo.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        if (!_passwordHasher.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(new { message = "Current password is incorrect." });
        }

        user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
        await _userRepo.UpdateAsync(user);

        return Ok(new { message = "Password changed successfully." });
    }

    [Authorize]
    [HttpDelete("account")]
    public async Task<IActionResult> DeleteAccount()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var user = await _userRepo.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        await _userRepo.DeleteAsync(user);
        return Ok(new { message = "Account deleted successfully." });
    }

    [Authorize]
    [HttpGet("avatar")]
    public IActionResult GetAvatar()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var avatarUrl = AvatarStore.GetValueOrDefault(userId.Value, "https://example.com/default-avatar.png");
        return Ok(new AvatarUrlDto { Url = avatarUrl });
    }

    [Authorize]
    [HttpPost("avatar")]
    public IActionResult UploadAvatar(AvatarUrlDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        AvatarStore[userId.Value] = dto.Url;
        return Ok(new AvatarUrlDto { Url = dto.Url });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            return BadRequest(new { message = "Email and new password are required." });
        }

        var users = await _userRepo.GetAsync(u =>
            u.Email != null && u.Email.ToLower() == dto.Email.Trim().ToLower());
        var user = users.FirstOrDefault();

        if (user == null)
        {
            return NotFound(new { message = "User not found with that email." });
        }

        user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
        await _userRepo.UpdateAsync(user);

        return Ok(new { message = "Password reset successfully." });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out successfully." });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var user = await _userRepo.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        if (!_passwordHasher.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(new { message = "Current password is incorrect." });
        }

        user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
        await _userRepo.UpdateAsync(user);

        return Ok(new { message = "Password changed successfully." });
    }

    [Authorize]
    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        var settings = SettingsStore.GetValueOrDefault(userId.Value, new UserSettingsDto());
        return Ok(settings);
    }

    [Authorize]
    [HttpPost("settings")]
    public IActionResult UpdateSettings(UserSettingsDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token claims." });
        }

        SettingsStore[userId.Value] = dto;
        return Ok(dto);
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return null;
        }

        return int.TryParse(userIdClaim.Value, out var userId) ? userId : null;
    }

    private static readonly Dictionary<int, string> AvatarStore = new();
    private static readonly Dictionary<int, UserSettingsDto> SettingsStore = new();
}
