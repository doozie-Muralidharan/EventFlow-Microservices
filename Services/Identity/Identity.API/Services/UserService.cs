
using Identity.API.Contracts;
using Identity.API.Data;
using Identity.API.Entities;
using Identity.API.Exceptions;
using Identity.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Identity.API.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<UserService> _logger;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
    ApplicationDbContext dbContext,
    ILogger<UserService> logger,
    IPasswordHasher<User> passwordHasher)
    {
        _dbContext = dbContext;
        _logger = logger;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> CreateUserAsync(
        CreateUserRequest request)
    {
        var emailExists = await _dbContext.Users
            .AnyAsync(user => user.Email == request.Email);

        if (emailExists)
        {
            throw new DuplicateEmailException(
                        "An account with this email already exists.");
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email
        };

        var customerRole = await _dbContext.Roles
            .SingleAsync(role => role.Name == "CUSTOMER");

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password
        );

        user.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = customerRole.Id
        });

        _dbContext.Users.Add(user);

        try
        {
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation(
                    "User {UserId} created successfully.",
                     user.Id);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException postgresException
                  && postgresException.SqlState ==
                     PostgresErrorCodes.UniqueViolation)
        {
            throw new InvalidOperationException(
                "An account with this email already exists.", ex);
        }

        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<List<UserResponse>> GetAllUsersAsync()
    {
        return await _dbContext.Users
            .Select(user => new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<UserResponse?> GetUserByIdAsync(Guid userId)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(user => user.Id == userId);

        if (user == null)
        {
            return null;
        }

        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
    public async Task<UserResponse?> UpdateUserAsync(
    Guid id,
    UpdateUserRequest request)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(user => user.Id == id);

        if (user == null)
            return null;

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        await _dbContext.SaveChangesAsync();

        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(user => user.Id == id);

        if (user == null)
            return false;

        _dbContext.Users.Remove(user);

        await _dbContext.SaveChangesAsync();

        return true;
    }
    public async Task<bool> VerifyCredentialsAsync(LoginRequest request)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(user => user.Email == request.Email);

        if (user == null)
            return false;

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        return result != PasswordVerificationResult.Failed;
    }
    public async Task<UserResponse?> AuthenticateAsync(LoginRequest request)
    {
        var user = await _dbContext.Users
                    .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role)
                    .FirstOrDefaultAsync(user => user.Email == request.Email);

        if (user == null)
            return null;

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
            return null;

        var Roles = user.UserRoles
            .Select(userRole => userRole.Role.Name)
            .ToList();

        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            Roles = Roles
        };
    }

}
