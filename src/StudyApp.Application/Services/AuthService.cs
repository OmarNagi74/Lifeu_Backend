using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;
using StudyApp.Domain.Entities;
using StudyApp.Domain.Interfaces;

namespace StudyApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IGenericRepository<ApplicationUser> _userRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IGenericRepository<ApplicationUser> userRepo,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Username, Email, and Password are required.");
        }

        // Check if username already exists (null-safe)
        var usernameLower = dto.Username.Trim().ToLower();
        var existingUsersByUsername = await _userRepo.GetAsync(u =>
            u.Username != null && u.Username.ToLower() == usernameLower);
        if (existingUsersByUsername.Any())
        {
            throw new InvalidOperationException("Username is already taken.");
        }

        // Check if email already exists
        var emailLower = dto.Email.Trim().ToLower();
        var existingUsersByEmail = await _userRepo.GetAsync(u =>
            u.Email != null && u.Email.ToLower() == emailLower);
        if (existingUsersByEmail.Any())
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        // Hash password and create user
        var hashedPassword = _passwordHasher.HashPassword(dto.Password);
        var user = new ApplicationUser
        {
            Username = dto.Username.Trim(),
            Email = dto.Email.Trim().ToLower(),
            PasswordHash = hashedPassword,
            Role = "User"
        };

        var createdUser = await _userRepo.AddAsync(user);
        var token = _tokenService.GenerateJwtToken(createdUser);

        return new AuthResponseDto
        {
            Token = token,
            Username = createdUser.Username,
            Email = createdUser.Email,
            Role = createdUser.Role,
            ExpiresAt = DateTime.UtcNow.AddDays(1) // Consistent with default 1440 mins expiry
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var effectiveIdentifier = dto.EffectiveIdentifier;
        if (string.IsNullOrWhiteSpace(effectiveIdentifier) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Username/Email and Password are required.");
        }

        var lowerIdentifier = effectiveIdentifier.Trim().ToLower();

        // Search by username or email (null-safe checks)
        var users = await _userRepo.GetAsync(u =>
            (u.Username != null && u.Username.ToLower() == lowerIdentifier) ||
            (u.Email != null && u.Email.ToLower() == lowerIdentifier));

        var user = users.FirstOrDefault();
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid username, email, or password.");
        }

        // Verify password
        var isPasswordValid = _passwordHasher.VerifyPassword(dto.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Invalid username, email, or password.");
        }

        // Generate token
        var token = _tokenService.GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = DateTime.UtcNow.AddDays(1)
        };
    }

    public async Task<AuthResponseDto> GoogleLoginAsync(GoogleLoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            throw new ArgumentException("Email is required for Google login.");
        }

        var lowerEmail = dto.Email.Trim().ToLower();
        var users = await _userRepo.GetAsync(u => u.Email != null && u.Email.ToLower() == lowerEmail);
        var user = users.FirstOrDefault();

        if (user == null)
        {
            // Create a new user for Google login
            user = new ApplicationUser
            {
                Username = dto.Name ?? lowerEmail.Split('@')[0],
                Email = lowerEmail,
                PasswordHash = "GOOGLE_AUTH", // Marker for Google auth
                Role = "User"
            };
            user = await _userRepo.AddAsync(user);
        }

        var token = _tokenService.GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = DateTime.UtcNow.AddDays(1)
        };
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return null;

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role
        };
    }
}
