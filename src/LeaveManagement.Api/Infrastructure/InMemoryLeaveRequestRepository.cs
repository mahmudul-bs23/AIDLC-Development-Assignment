using System.Collections.Concurrent;
using LeaveManagement.Api.Application;
using LeaveManagement.Api.Domain;

namespace LeaveManagement.Api.Infrastructure;

public sealed class InMemoryLeaveRequestRepository : ILeaveRequestRepository
{
    private readonly ConcurrentDictionary<Guid, LeaveRequest> _store = new();

    public Task AddAsync(LeaveRequest request, CancellationToken ct = default)
    {
        _store[request.Id] = request;
        return Task.CompletedTask;
    }

    public Task<LeaveRequest?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(id, out var req) ? req : null);

    public Task<IReadOnlyList<LeaveRequest>> GetByEmployeeAsync(Guid employeeId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<LeaveRequest>>(
            _store.Values.Where(r => r.EmployeeId == employeeId).OrderByDescending(r => r.CreatedAtUtc).ToList());

    public Task<IReadOnlyList<LeaveRequest>> GetByManagerAsync(Guid managerId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<LeaveRequest>>(
            _store.Values.Where(r => r.AssignedManagerId == managerId).OrderByDescending(r => r.CreatedAtUtc).ToList());

    public Task<IReadOnlyList<LeaveRequest>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<LeaveRequest>>(
            _store.Values.OrderByDescending(r => r.CreatedAtUtc).ToList());

    public Task UpdateAsync(LeaveRequest request, CancellationToken ct = default)
    {
        _store[request.Id] = request;
        return Task.CompletedTask;
    }
}
