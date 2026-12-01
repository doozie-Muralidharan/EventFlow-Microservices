using Identity.API.Contracts;

namespace Identity.API.Services.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(UserResponse user);
}