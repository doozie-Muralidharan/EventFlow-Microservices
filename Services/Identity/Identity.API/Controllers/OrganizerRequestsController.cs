
using System.Security.Claims;
using Identity.API.Contracts;
using Identity.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Identity.API.Controllers;

[ApiController]
[Route("api/organizer-requests")]
public class OrganizerRequestsController : ControllerBase
{
    private readonly IOrganizerRequestService _organizerRequestService;

    public OrganizerRequestsController(
        IOrganizerRequestService organizerRequestService)
    {
        _organizerRequestService = organizerRequestService;
    }

    // CUSTOMER: Submit organizer request.
    [Authorize(Roles = "CUSTOMER")]
    [HttpPost]
    public async Task<IActionResult> CreateRequest()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var requestId =
            await _organizerRequestService.CreateRequestAsync(userId);

        return Created(
            $"/api/organizer-requests/{requestId}",
            new
            {
                RequestId = requestId,
                Status = "PENDING",
                Message = "Organizer request submitted successfully."
            });
    }

    // ADMIN: Approve organizer request.
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{requestId:guid}/approve")]
    public async Task<IActionResult> ApproveRequest(Guid requestId)
    {
        var adminUserIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(adminUserIdValue, out var adminUserId))
            return Unauthorized();

        await _organizerRequestService.ApproveRequestAsync(
            requestId,
            adminUserId);

        return Ok(new
        {
            RequestId = requestId,
            Status = "APPROVED",
            Message = "Organizer request approved successfully."
        });
    }

    [Authorize(Roles = "ADMIN")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingRequests()
    {
        var requests =
            await _organizerRequestService.GetPendingRequestsAsync();

        return Ok(requests);
    }
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{requestId:guid}/reject")]
    public async Task<IActionResult> RejectRequest(
    Guid requestId,
    RejectOrganizerRequest request)
    {
        var adminUserIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(adminUserIdValue, out var adminUserId))
            return Unauthorized();

        await _organizerRequestService.RejectRequestAsync(
            requestId,
            adminUserId,
            request.ReviewNotes.Trim());

        return Ok(new
        {
            RequestId = requestId,
            Status = "REJECTED",
            Message = "Organizer request rejected successfully."
        });
    }
}
