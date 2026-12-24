namespace LeaveManagement.Api.Domain;

public sealed class LeaveRequest
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public Guid AssignedManagerId { get; private set; }
    public string LeaveType { get; private set; } = string.Empty;
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public LeaveRequestStatus Status { get; private set; }
    public Guid? DecidedByUserId { get; private set; }
    public DateTime? DecidedAtUtc { get; private set; }
    public string? DecisionComment { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private LeaveRequest() { }

    public static LeaveRequest Create(
        Guid employeeId,
        Guid assignedManagerId,
        string leaveType,
        DateOnly startDate,
        DateOnly endDate,
        string reason,
        DateTime? utcNow = null)
    {
        if (employeeId == Guid.Empty)
            throw new DomainException("Employee ID is required.");
        if (assignedManagerId == Guid.Empty)
            throw new DomainException("Assigned manager ID is required.");
        if (string.IsNullOrWhiteSpace(leaveType))
            throw new DomainException("Leave type is required.");
        if (endDate < startDate)
            throw new DomainException("End date cannot be earlier than start date.");

        return new LeaveRequest
        {
            Id = Guid.NewGuid(),
            EmployeeId = employeeId,
            AssignedManagerId = assignedManagerId,
            LeaveType = leaveType.Trim(),
            StartDate = startDate,
            EndDate = endDate,
            Reason = reason?.Trim() ?? string.Empty,
            Status = LeaveRequestStatus.Pending,
            CreatedAtUtc = utcNow ?? DateTime.UtcNow
        };
    }

    public void Approve(Guid decidingUserId, string? comment = null, DateTime? utcNow = null)
    {
        EnsurePending("approve");
        Status = LeaveRequestStatus.Approved;
        DecidedByUserId = decidingUserId;
        DecidedAtUtc = utcNow ?? DateTime.UtcNow;
        DecisionComment = comment?.Trim();
    }

    public void Reject(Guid decidingUserId, string? comment = null, DateTime? utcNow = null)
    {
        EnsurePending("reject");
        Status = LeaveRequestStatus.Rejected;
        DecidedByUserId = decidingUserId;
        DecidedAtUtc = utcNow ?? DateTime.UtcNow;
        DecisionComment = comment?.Trim();
    }

    private void EnsurePending(string action)
    {
        if (Status != LeaveRequestStatus.Pending)
            throw new DomainException($"Cannot {action} a leave request that is already {Status}.");
    }
}
