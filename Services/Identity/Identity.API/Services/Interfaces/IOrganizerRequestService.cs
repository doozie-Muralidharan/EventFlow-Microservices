using Identity.API.Contracts;

namespace Identity.API.Services.Interfaces;

public interface IOrganizerRequestService
{
    Task<Guid> CreateRequestAsync(Guid userId);
    Task ApproveRequestAsync(
    Guid requestId,
    Guid adminUserId);
    Task<List<OrganizerRequestResponse>> GetPendingRequestsAsync();
    Task RejectRequestAsync(
    Guid requestId,
    Guid adminUserId,
    string reviewNotes);
}