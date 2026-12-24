# Phase 3: Design — Leave Request Management (.NET)

## 1. Domain Model & Request Lifecycle

### Core Domain Entity: `LeaveRequest`
- `Id` (`Guid`)
- `EmployeeId` (`Guid`)
- `AssignedManagerId` (`Guid`)
- `LeaveType` (`string` or `LeaveType` enum/value object, e.g., `Annual`, `Sick`, `Casual`)
- `StartDate` (`DateOnly`)
- `EndDate` (`DateOnly`)
- `Reason` (`string`)
- `Status` (`LeaveRequestStatus`: `Pending`, `Approved`, `Rejected`)
- `DecidedByUserId` (`Guid?`)
- `DecidedAtUtc` (`DateTime?`)
- `DecisionComment` (`string?`)
- `CreatedAtUtc` (`DateTime`)

### Request Lifecycle (State Machine)
```text
[Created] --> Pending
Pending --(Approve by Assigned Manager)--> Approved
Pending --(Reject by Assigned Manager)--> Rejected
```
- **Invariant:** Only `Pending` requests can transition to `Approved` or `Rejected`.
- **Invariant:** `EndDate >= StartDate`.

---

## 2. Where Authorization & Business Rules Are Enforced

| Layer | Responsibility |
| :--- | :--- |
| **Domain Layer (`LeaveRequest`)** | Enforces core invariants: `EndDate >= StartDate`, valid state transitions (`Pending` → `Approved`/`Rejected`), and records `DecidedByUserId` + `DecidedAtUtc` on decision. |
| **Application Layer (Handlers / Services)** | Enforces role/scope authorization: verifies caller is the `AssignedManagerId` before calling `Approve()`/`Reject()`, and filters queries by role (Employee = own, Manager = assigned, HR = all). |
| **API / Presentation Layer** | Enforces authentication (`[Authorize]`), maps domain/authorization errors to clear HTTP responses (`400 Bad Request` for validation, `403 Forbidden` for unauthorized decisions) with visible explanations. |

---

## 3. API & UI Boundaries (.NET Architecture)

### API Endpoints (ASP.NET Core)
- `POST /api/leave-requests` — Authenticated employee submits a leave request.
- `GET /api/leave-requests/my` — Employee views their own requests.
- `GET /api/leave-requests/assigned` — Manager views requests assigned to them.
- `GET /api/leave-requests` — Authorized HR user views all organizational requests.
- `POST /api/leave-requests/{id}/approve` — Assigned manager approves a `Pending` request.
- `POST /api/leave-requests/{id}/reject` — Assigned manager rejects a `Pending` request.

### UI Boundaries (Razor / Blazor / SPA)
- **My Leave Requests View:** Submit form (Leave Type, Start Date, End Date, Reason) + list of own requests with status and decision info; displays validation errors inline.
- **Manager Approvals View:** List of `Pending` requests assigned to the manager with **Approve** / **Reject** actions and clear error feedback if an action fails.
- **HR Overview View:** Read-only organizational list of all leave requests with status and decision details.
