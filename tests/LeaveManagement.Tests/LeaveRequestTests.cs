using LeaveManagement.Api.Application;
using LeaveManagement.Api.Domain;
using LeaveManagement.Api.Infrastructure;

namespace LeaveManagement.Tests;

public sealed class LeaveRequestTests
{
    private readonly LeaveRequestService _service = new(new InMemoryLeaveRequestRepository());
    private readonly Guid _employeeId = Guid.NewGuid();
    private readonly Guid _otherEmployeeId = Guid.NewGuid();
    private readonly Guid _managerId = Guid.NewGuid();
    private readonly Guid _otherManagerId = Guid.NewGuid();

    [Fact]
    public async Task Submit_ValidRequest_CreatesPendingRequestVisibleToEmployee()
    {
        var created = await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _employeeId,
            _managerId,
            "Annual",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 30),
            "Family trip"));

        Assert.Equal(LeaveRequestStatus.Pending, created.Status);

        var myRequests = await _service.GetMyRequestsAsync(_employeeId);
        Assert.Single(myRequests);
        Assert.Equal(created.Id, myRequests[0].Id);
    }

    [Fact]
    public async Task Submit_EndDateBeforeStartDate_ThrowsClearValidationError()
    {
        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            _service.SubmitAsync(new SubmitLeaveRequestCommand(
                _employeeId,
                _managerId,
                "Annual",
                new DateOnly(2026, 12, 30),
                new DateOnly(2026, 12, 28),
                "Invalid range")));

        Assert.Equal("End date cannot be earlier than start date.", ex.Message);
    }

    [Fact]
    public async Task Approve_ByAssignedManager_UpdatesStatusAndRecordsDecision()
    {
        var created = await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _employeeId,
            _managerId,
            "Sick",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 29),
            "Doctor visit"));

        var approved = await _service.ApproveAsync(new DecideLeaveRequestCommand(created.Id, _managerId, "Approved"));

        Assert.Equal(LeaveRequestStatus.Approved, approved.Status);
        Assert.Equal(_managerId, approved.DecidedByUserId);
        Assert.NotNull(approved.DecidedAtUtc);
    }

    [Fact]
    public async Task Reject_ByAssignedManager_UpdatesStatusAndRecordsDecision()
    {
        var created = await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _employeeId,
            _managerId,
            "Annual",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 29),
            "Trip"));

        var rejected = await _service.RejectAsync(new DecideLeaveRequestCommand(created.Id, _managerId, "Busy sprint"));

        Assert.Equal(LeaveRequestStatus.Rejected, rejected.Status);
        Assert.Equal(_managerId, rejected.DecidedByUserId);
        Assert.NotNull(rejected.DecidedAtUtc);
        Assert.Equal("Busy sprint", rejected.DecisionComment);
    }

    [Fact]
    public async Task Decide_ByAnotherEmployee_ThrowsForbidden()
    {
        var created = await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _employeeId,
            _managerId,
            "Annual",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 29),
            "Trip"));

        var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.ApproveAsync(new DecideLeaveRequestCommand(created.Id, _otherEmployeeId, null)));

        Assert.Equal("You are not authorized to decide on this leave request.", ex.Message);
    }

    [Fact]
    public async Task Decide_ByUnassignedManager_ThrowsForbidden()
    {
        var created = await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _employeeId,
            _managerId,
            "Annual",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 29),
            "Trip"));

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.RejectAsync(new DecideLeaveRequestCommand(created.Id, _otherManagerId, null)));
    }

    [Fact]
    public async Task View_HrCanViewAll_NonHrIsForbidden()
    {
        await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _employeeId,
            _managerId,
            "Annual",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 29),
            "Trip"));

        await _service.SubmitAsync(new SubmitLeaveRequestCommand(
            _otherEmployeeId,
            _otherManagerId,
            "Sick",
            new DateOnly(2026, 12, 28),
            new DateOnly(2026, 12, 28),
            "Rest"));

        var allForHr = await _service.GetAllForHrAsync("HR");
        Assert.Equal(2, allForHr.Count);

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.GetAllForHrAsync("Employee"));
    }
}
