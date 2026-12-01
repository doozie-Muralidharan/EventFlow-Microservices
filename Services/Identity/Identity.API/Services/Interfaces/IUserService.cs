using Identity.API.Contracts;

namespace Identity.API.Services.Interfaces;

public interface IUserService
{
    Task<UserResponse> CreateUserAsync(CreateUserRequest request);
    Task<List<UserResponse>> GetAllUsersAsync();
    Task<UserResponse?> GetUserByIdAsync(Guid userId);
    Task<UserResponse?> UpdateUserAsync(Guid id, UpdateUserRequest request);

    Task<bool> DeleteUserAsync(Guid id);
    Task<bool> VerifyCredentialsAsync(LoginRequest request);
    Task<UserResponse?> AuthenticateAsync(LoginRequest request);

}