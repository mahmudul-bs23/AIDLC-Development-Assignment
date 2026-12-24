using LeaveManagement.Api.Domain;

namespace LeaveManagement.Api.Application;

public interface ILeaveRequestRepository
{
    Task AddAsync(LeaveRequest request, CancellationToken ct = default);
    Task<LeaveRequest?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequest>> GetByEmployeeAsync(Guid employeeId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequest>> GetByManagerAsync(Guid managerId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequest>> GetAllAsync(CancellationToken ct = default);
    Task UpdateAsync(LeaveRequest request, CancellationToken ct = default);
}
