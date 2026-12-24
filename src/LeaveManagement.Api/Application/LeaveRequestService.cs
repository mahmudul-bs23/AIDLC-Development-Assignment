using LeaveManagement.Api.Domain;

namespace LeaveManagement.Api.Application;

public sealed record SubmitLeaveRequestCommand(
    Guid EmployeeId,
    Guid AssignedManagerId,
    string LeaveType,
    DateOnly StartDate,
    DateOnly EndDate,
    string Reason);

public sealed record DecideLeaveRequestCommand(
    Guid RequestId,
    Guid DecidingUserId,
    string? Comment);

public sealed class LeaveRequestService(ILeaveRequestRepository repository)
{
    public async Task<LeaveRequest> SubmitAsync(SubmitLeaveRequestCommand cmd, CancellationToken ct = default)
    {
        var existing = await repository.GetByEmployeeAsync(cmd.EmployeeId, ct);
        var hasOverlap = existing.Any(r =>
            r.Status != LeaveRequestStatus.Rejected &&
            r.StartDate <= cmd.EndDate &&
            r.EndDate >= cmd.StartDate);

        if (hasOverlap)
            throw new DomainException("You already have an overlapping pending or approved leave request for these dates.");

        var request = LeaveRequest.Create(
            cmd.EmployeeId,
            cmd.AssignedManagerId,
            cmd.LeaveType,
            cmd.StartDate,
            cmd.EndDate,
            cmd.Reason);

        await repository.AddAsync(request, ct);
        return request;
    }

    public async Task<LeaveRequest> ApproveAsync(DecideLeaveRequestCommand cmd, CancellationToken ct = default)
    {
        var request = await GetOrThrowAsync(cmd.RequestId, ct);
        EnsureAssignedManager(request, cmd.DecidingUserId);

        request.Approve(cmd.DecidingUserId, cmd.Comment);
        await repository.UpdateAsync(request, ct);
        return request;
    }

    public async Task<LeaveRequest> RejectAsync(DecideLeaveRequestCommand cmd, CancellationToken ct = default)
    {
        var request = await GetOrThrowAsync(cmd.RequestId, ct);
        EnsureAssignedManager(request, cmd.DecidingUserId);

        request.Reject(cmd.DecidingUserId, cmd.Comment);
        await repository.UpdateAsync(request, ct);
        return request;
    }

    public Task<IReadOnlyList<LeaveRequest>> GetMyRequestsAsync(Guid employeeId, CancellationToken ct = default) =>
        repository.GetByEmployeeAsync(employeeId, ct);

    public Task<IReadOnlyList<LeaveRequest>> GetAssignedRequestsAsync(Guid managerId, CancellationToken ct = default) =>
        repository.GetByManagerAsync(managerId, ct);

    public Task<IReadOnlyList<LeaveRequest>> GetAllForHrAsync(string role, CancellationToken ct = default)
    {
        if (!string.Equals(role, "HR", StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenException("Only authorized HR users can view all organizational leave requests.");

        return repository.GetAllAsync(ct);
    }

    private async Task<LeaveRequest> GetOrThrowAsync(Guid requestId, CancellationToken ct) =>
        await repository.GetByIdAsync(requestId, ct)
        ?? throw new NotFoundException($"Leave request '{requestId}' was not found.");

    private static void EnsureAssignedManager(LeaveRequest request, Guid decidingUserId)
    {
        if (request.AssignedManagerId != decidingUserId)
            throw new ForbiddenException("You are not authorized to decide on this leave request.");
    }
}
