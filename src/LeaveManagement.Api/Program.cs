using LeaveManagement.Api.Application;
using LeaveManagement.Api.Domain;
using LeaveManagement.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ILeaveRequestRepository, InMemoryLeaveRequestRepository>();
builder.Services.AddScoped<LeaveRequestService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (DomainException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (ForbiddenException ex)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (NotFoundException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.MapPost("/api/leave-requests", async (
    HttpRequest http,
    SubmitLeaveRequestDto dto,
    LeaveRequestService service,
    CancellationToken ct) =>
{
    var userId = GetUserId(http);
    var created = await service.SubmitAsync(new SubmitLeaveRequestCommand(
        userId,
        dto.AssignedManagerId,
        dto.LeaveType,
        dto.StartDate,
        dto.EndDate,
        dto.Reason), ct);

    return Results.Created($"/api/leave-requests/{created.Id}", created);
});

app.MapGet("/api/leave-requests/my", async (
    HttpRequest http,
    LeaveRequestService service,
    CancellationToken ct) =>
{
    var userId = GetUserId(http);
    return Results.Ok(await service.GetMyRequestsAsync(userId, ct));
});

app.MapGet("/api/leave-requests/assigned", async (
    HttpRequest http,
    LeaveRequestService service,
    CancellationToken ct) =>
{
    var userId = GetUserId(http);
    return Results.Ok(await service.GetAssignedRequestsAsync(userId, ct));
});

app.MapGet("/api/leave-requests", async (
    HttpRequest http,
    LeaveRequestService service,
    CancellationToken ct) =>
{
    var role = http.Headers["X-User-Role"].FirstOrDefault() ?? string.Empty;
    return Results.Ok(await service.GetAllForHrAsync(role, ct));
});

app.MapPost("/api/leave-requests/{id:guid}/approve", async (
    Guid id,
    HttpRequest http,
    DecisionDto? dto,
    LeaveRequestService service,
    CancellationToken ct) =>
{
    var userId = GetUserId(http);
    var updated = await service.ApproveAsync(new DecideLeaveRequestCommand(id, userId, dto?.Comment), ct);
    return Results.Ok(updated);
});

app.MapPost("/api/leave-requests/{id:guid}/reject", async (
    Guid id,
    HttpRequest http,
    DecisionDto? dto,
    LeaveRequestService service,
    CancellationToken ct) =>
{
    var userId = GetUserId(http);
    var updated = await service.RejectAsync(new DecideLeaveRequestCommand(id, userId, dto?.Comment), ct);
    return Results.Ok(updated);
});

app.Run();

static Guid GetUserId(HttpRequest http)
{
    var raw = http.Headers["X-User-Id"].FirstOrDefault();
    return Guid.TryParse(raw, out var id)
        ? id
        : throw new ForbiddenException("Authenticated X-User-Id header is required.");
}

public sealed record SubmitLeaveRequestDto(
    Guid AssignedManagerId,
    string LeaveType,
    DateOnly StartDate,
    DateOnly EndDate,
    string Reason);

public sealed record DecisionDto(string? Comment);
