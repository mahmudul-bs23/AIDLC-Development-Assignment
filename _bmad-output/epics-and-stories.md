# Epic, User Stories & Acceptance Criteria — Leave Request Management

## Epic: Leave Request Management (v1)
**Goal:** Deliver an end-to-end Leave Request Management API in .NET 11 enabling employees to submit leave requests, assigned managers to approve or reject them, and HR users to view all organizational requests with strict validation and authorization.

---

### Story 1: Submit Leave Request (Employee)
**As an** authenticated employee,  
**I want** to submit a leave request with a leave type, start date, end date, reason, and assigned manager,  
**So that** my manager can review and decide on it.

**Acceptance Criteria:**
- **AC-1.1:** Given an authenticated employee (`X-User-Id`), when they `POST /api/leave-requests` with valid fields (`EndDate >= StartDate`), then the request is saved in `Pending` status with `CreatedAtUtc` and returned with `201 Created`.
- **AC-1.2:** Given `EndDate < StartDate`, when the employee submits the request, then the system rejects it with `400 Bad Request` and a clear validation message (*"End date cannot be earlier than start date."*).
- **AC-1.3:** Given an existing `Pending` or `Approved` request for the same employee with overlapping dates, when the employee submits a new request, then the system rejects it with `400 Bad Request`.

---

### Story 2: Approve or Reject Leave Request (Manager)
**As an** assigned manager,  
**I want** to approve or reject a `Pending` leave request assigned to me,  
**So that** the employee knows the outcome and the decision is audited.

**Acceptance Criteria:**
- **AC-2.1:** Given a `Pending` request assigned to the caller (`AssignedManagerId == X-User-Id`), when the manager calls `POST /api/leave-requests/{id}/approve`, then the status transitions to `Approved` and `DecidedByUserId`, `DecidedAtUtc`, and optional `DecisionComment` are recorded.
- **AC-2.2:** Given a `Pending` request assigned to the caller, when the manager calls `POST /api/leave-requests/{id}/reject`, then the status transitions to `Rejected` and `DecidedByUserId`, `DecidedAtUtc`, and optional `DecisionComment` are recorded.
- **AC-2.3:** Given a caller who is not the `AssignedManagerId` (another employee or unassigned manager), when they attempt to approve or reject, then the system returns `403 Forbidden` with a clear unauthorized explanation.
- **AC-2.4:** Given a request that is already `Approved` or `Rejected`, when the assigned manager attempts to approve or reject it again, then the system returns `400 Bad Request`.

---

### Story 3: View Leave Requests (Employee, Manager, HR)
**As an** employee, manager, or HR user,  
**I want** to view leave requests within my authorized scope,  
**So that** I can track request statuses and decisions.

**Acceptance Criteria:**
- **AC-3.1:** Calling `GET /api/leave-requests/my` returns only the caller's own leave requests and their current statuses (`Pending`, `Approved`, `Rejected`).
- **AC-3.2:** Calling `GET /api/leave-requests/assigned` returns only leave requests where `AssignedManagerId` matches the caller.
- **AC-3.3:** Calling `GET /api/leave-requests` with `X-User-Role: HR` returns all leave requests across the organization; calling it without `X-User-Role: HR` returns `403 Forbidden`.
