# Software Requirements Specification (SRS) — Leave Request Management

## 1. System Architecture
The solution is structured as a clean layered .NET 11 (`net11.0`) ASP.NET Core Minimal API:
- **Domain Layer (`src/LeaveManagement.Api/Domain/`):** `LeaveRequest` entity, `LeaveRequestStatus` enum (`Pending`, `Approved`, `Rejected`), and domain/authorization exceptions.
- **Application Layer (`src/LeaveManagement.Api/Application/`):** `LeaveRequestService` and `ILeaveRequestRepository` interface.
- **Infrastructure Layer (`src/LeaveManagement.Api/Infrastructure/`):** `InMemoryLeaveRequestRepository` (v1 in-memory store).
- **Presentation Layer (`src/LeaveManagement.Api/Program.cs`):** Minimal API endpoints, header-based identity extraction (`X-User-Id`, `X-User-Role`), and global error-handling middleware.

## 2. Data Model (`LeaveRequest`)
| Field | Type | Constraints / Notes |
| :--- | :--- | :--- |
| `Id` | `Guid` | Primary identifier |
| `EmployeeId` | `Guid` | Submitting employee |
| `AssignedManagerId` | `Guid` | Assigned approver |
| `LeaveType` | `string` | e.g., `Annual`, `Sick`, `Casual` |
| `StartDate` | `DateOnly` | Inclusive start date |
| `EndDate` | `DateOnly` | Inclusive end date (`>= StartDate`) |
| `Reason` | `string` | Employee's reason for leave |
| `Status` | `LeaveRequestStatus` | `Pending` (default), `Approved`, `Rejected` |
| `DecidedByUserId` | `Guid?` | Set on decision |
| `DecidedAtUtc` | `DateTime?` | Set on decision |
| `DecisionComment` | `string?` | Optional manager comment |
| `CreatedAtUtc` | `DateTime` | Set on creation |

## 3. API Interface Specification
All endpoints require `X-User-Id` (valid `Guid`).

| Method | Endpoint | Auth / Role | Request Body | Success Response | Error Responses |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/leave-requests` | Any authenticated user | `{ assignedManagerId, leaveType, startDate, endDate, reason }` | `201 Created` (`LeaveRequest`) | `400 Bad Request` (invalid dates / overlap) |
| `GET` | `/api/leave-requests/my` | Any authenticated user | — | `200 OK` (`LeaveRequest[]`) | `401 Unauthorized` (missing/invalid `X-User-Id`) |
| `GET` | `/api/leave-requests/assigned` | Manager | — | `200 OK` (`LeaveRequest[]`) | `401 Unauthorized` |
| `GET` | `/api/leave-requests` | `X-User-Role: HR` | — | `200 OK` (`LeaveRequest[]`) | `403 Forbidden` (non-HR) |
| `POST` | `/api/leave-requests/{id}/approve` | Assigned Manager | `{ comment? }` | `200 OK` (`LeaveRequest`) | `400 Bad Request`, `403 Forbidden`, `404 Not Found` |
| `POST` | `/api/leave-requests/{id}/reject` | Assigned Manager | `{ comment? }` | `200 OK` (`LeaveRequest`) | `400 Bad Request`, `403 Forbidden`, `404 Not Found` |

## 4. State Machine & Invariants
```text
[Created] --> Pending
Pending --(Approve by AssignedManagerId)--> Approved
Pending --(Reject by AssignedManagerId)--> Rejected
```
- **Invariant 1:** `EndDate >= StartDate`.
- **Invariant 2:** No overlapping `Pending` or `Approved` requests for the same `EmployeeId`.
- **Invariant 3:** Only `Pending` requests can transition to `Approved` or `Rejected`.
