
using Identity.API.Contracts;
using Identity.API.Exceptions;
using Identity.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Identity.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IJwtTokenService _jwtTokenService;

    public UsersController(
     IUserService userService,
     IJwtTokenService jwtTokenService)
    {
        _userService = userService;
        _jwtTokenService = jwtTokenService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
        CreateUserRequest request)
    {
        var user = await _userService.CreateUserAsync(request);

        return Created($"/api/users/{user.Id}", user);

    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                Message = "User not found."
            });
        }

        return Ok(user);
    }
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(
    Guid id,
    UpdateUserRequest request)
    {
        var user = await _userService.UpdateUserAsync(id, request);

        if (user == null)
            return NotFound(new { Message = "User not found." });

        return Ok(user);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var deleted = await _userService.DeleteUserAsync(id);

        if (!deleted)
            return NotFound(new { Message = "User not found." });

        return NoContent();
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userService.AuthenticateAsync(request);

        if (user == null)
        {
            return Unauthorized(new
            {
                Message = "Invalid email or password."
            });
        }

        var token = _jwtTokenService.GenerateToken(user);

        return Ok(new
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresIn = 1800
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);
        var roles = User.FindAll(ClaimTypes.Role)
            .Select(claim => claim.Value)
            .ToList();

        return Ok(new
        {
            UserId = userId,
            Email = email,
            Roles = roles
        });
    }

    [Authorize(Roles = "CUSTOMER")]
    [HttpGet("customer-area")]
    public IActionResult CustomerArea()
    {
        return Ok(new
        {
            Message = "Welcome to the customer area!"
        });
    }

    [Authorize(Roles = "ORGANIZER")]
    [HttpGet("organizer-area")]
    public IActionResult OrganizerArea()
    {
        return Ok(new
        {
            Message = "Welcome to the organizer area!"
        });
    }
}
