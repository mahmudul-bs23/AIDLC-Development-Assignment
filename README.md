# Leave Request Management (.NET)

A focused **Leave Request Management** module built in .NET following the **AWS AIDLC** workflow and **BMad**.

## Screenshot

![Leave Request Management UI](docs/screenshot.png)

## Project Structure

- `src/LeaveManagement.Api/` — ASP.NET Core Web API (`net11.0`)
  - `Domain/` — `LeaveRequest` entity, `LeaveRequestStatus` (`Pending`, `Approved`, `Rejected`), and domain/authorization exceptions
  - `Application/` — `LeaveRequestService` and `ILeaveRequestRepository`
  - `Infrastructure/` — `InMemoryLeaveRequestRepository`
  - `Program.cs` — Minimal API endpoints and error-handling middleware
- `tests/LeaveManagement.Tests/` — xUnit test suite (`LeaveRequestTests.cs`)
- `_bmad-output/` — AWS AIDLC planning & design artifacts:
  - `01-discovery-and-alignment.md`
  - `02-requirements-and-scenarios.md`
  - `03-design.md`

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/) (verified with `11.0.101`)

## Build & Test

```bash
dotnet test
```

## Run the API

```bash
dotnet run --project src/LeaveManagement.Api
```

## API Endpoints

Requests use `X-User-Id` (a valid `Guid`) to identify the caller, and `X-User-Role` (`HR` for organizational view):

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `POST` | `/api/leave-requests` | Submit a leave request (`Pending` status) |
| `GET` | `/api/leave-requests/my` | View the caller's own leave requests |
| `GET` | `/api/leave-requests/assigned` | View requests assigned to the caller (Manager) |
| `GET` | `/api/leave-requests` | View all organizational requests (`X-User-Role: HR`) |
| `POST` | `/api/leave-requests/{id}/approve` | Approve a `Pending` request (assigned manager only) |
| `POST` | `/api/leave-requests/{id}/reject` | Reject a `Pending` request (assigned manager only) |

## Business Rules & Assumptions

- `EndDate` cannot be earlier than `StartDate` (`400 Bad Request`).
- Overlapping `Pending` or `Approved` requests for the same employee are rejected (`400 Bad Request`).
- Only the assigned manager can approve or reject a request (`403 Forbidden` otherwise).
- Leave balance tracking, payroll calculation, and country-specific leave laws are deferred from v1.
