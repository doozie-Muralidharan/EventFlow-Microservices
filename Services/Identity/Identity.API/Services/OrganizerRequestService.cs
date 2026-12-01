
using Identity.API.Contracts;
using Identity.API.Data;
using Identity.API.Entities;
using Identity.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.API.Services;

public class OrganizerRequestService : IOrganizerRequestService
{
    private readonly ApplicationDbContext _dbContext;

    public OrganizerRequestService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> CreateRequestAsync(Guid userId)
    {
        // Check whether the user exists.
        var userExists = await _dbContext.Users
            .AnyAsync(user => user.Id == userId);

        if (!userExists)
            throw new KeyNotFoundException("User not found.");

        // Prevent duplicate pending requests.
        var alreadyPending = await _dbContext.OrganizerRequests
            .AnyAsync(request =>
                request.UserId == userId &&
                request.Status == "PENDING");

        if (alreadyPending)
            throw new InvalidOperationException(
                "You already have a pending organizer request.");

        var request = new OrganizerRequest
        {
            UserId = userId,
            Status = "PENDING",
            RequestedAt = DateTime.UtcNow
        };

        _dbContext.OrganizerRequests.Add(request);

        await _dbContext.SaveChangesAsync();

        return request.Id;
    }

    public async Task ApproveRequestAsync(
        Guid requestId,
        Guid adminUserId)
    {
        var request = await _dbContext.OrganizerRequests
            .FirstOrDefaultAsync(request => request.Id == requestId);

        if (request == null)
            throw new KeyNotFoundException(
                "Organizer request not found.");

        if (request.Status != "PENDING")
            throw new InvalidOperationException(
                "Only pending requests can be approved.");

        var organizerRole = await _dbContext.Roles
            .SingleAsync(role => role.Name == "ORGANIZER");

        var alreadyHasRole = await _dbContext.UserRoles
            .AnyAsync(userRole =>
                userRole.UserId == request.UserId &&
                userRole.RoleId == organizerRole.Id);

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();

        request.Status = "APPROVED";
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewedByUserId = adminUserId;

        if (!alreadyHasRole)
        {
            _dbContext.UserRoles.Add(new UserRole
            {
                UserId = request.UserId,
                RoleId = organizerRole.Id
            });
        }

        await _dbContext.SaveChangesAsync();

        await transaction.CommitAsync();
    }
    public async Task<List<OrganizerRequestResponse>> GetPendingRequestsAsync()
    {
        var pendingRequests = await _dbContext.OrganizerRequests
            .Where(request => request.Status == "PENDING")
            .OrderBy(request => request.RequestedAt)
            .Select(request => new OrganizerRequestResponse
            {
                Id = request.Id,
                UserId = request.UserId,
                FirstName = request.User.FirstName,
                LastName = request.User.LastName,
                Email = request.User.Email,
                Status = request.Status,
                RequestedAt = request.RequestedAt
            })
            .ToListAsync();

        return pendingRequests;
    }
    public async Task RejectRequestAsync(
    Guid requestId,
    Guid adminUserId,
    string reviewNotes)
    {
        var request = await _dbContext.OrganizerRequests
            .FirstOrDefaultAsync(request => request.Id == requestId);

        if (request == null)
            throw new KeyNotFoundException(
                "Organizer request not found.");

        if (request.Status != "PENDING")
            throw new InvalidOperationException(
                "Only pending requests can be rejected.");

        request.Status = "REJECTED";
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewedByUserId = adminUserId;
        request.ReviewNotes = reviewNotes;

        await _dbContext.SaveChangesAsync();
    }

}
