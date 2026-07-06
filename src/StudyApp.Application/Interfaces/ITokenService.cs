using StudyApp.Domain.Entities;

namespace StudyApp.Application.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(ApplicationUser user);
}
