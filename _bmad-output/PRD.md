# Product Requirements Document (PRD) — Leave Request Management

## 1. Product Overview
The **Leave Request Management** API (`LeaveManagement.Api`) is an ASP.NET Core Minimal API (`net11.0`) that manages the end-to-end lifecycle of employee leave requests.

## 2. Target Users & Personas
- **Employee:** Submits leave requests and tracks their approval status.
- **Manager:** Reviews assigned `Pending` requests and records approval or rejection decisions.
- **HR User:** Monitors all organizational leave requests.

## 3. Functional Requirements
### 3.1 Leave Request Submission
- **FR-1:** Authenticated employees can submit a leave request specifying `AssignedManagerId`, `LeaveType`, `StartDate`, `EndDate`, and `Reason`.
- **FR-2:** Newly submitted requests default to `Pending` status with `CreatedAtUtc` recorded.
- **FR-3:** System rejects requests where `EndDate < StartDate` with `400 Bad Request`.
- **FR-4:** System rejects requests that overlap with an existing `Pending` or `Approved` request for the same employee with `400 Bad Request`.

### 3.2 Leave Request Decisions
- **FR-5:** Assigned managers can approve a `Pending` request, transitioning it to `Approved` and recording `DecidedByUserId`, `DecidedAtUtc`, and optional `DecisionComment`.
- **FR-6:** Assigned managers can reject a `Pending` request, transitioning it to `Rejected` and recording `DecidedByUserId`, `DecidedAtUtc`, and optional `DecisionComment`.
- **FR-7:** Non-assigned users (other employees or other managers) attempting to approve/reject are blocked with `403 Forbidden`.
- **FR-8:** Attempting to decide on a non-`Pending` request (already `Approved` or `Rejected`) is rejected with `400 Bad Request`.

### 3.3 Leave Request Visibility
- **FR-9:** Employees can view their own leave requests (`GET /api/leave-requests/my`).
- **FR-10:** Managers can view leave requests assigned to them (`GET /api/leave-requests/assigned`).
- **FR-11:** HR users (`X-User-Role: HR`) can view all organizational leave requests (`GET /api/leave-requests`).

## 4. Non-Functional Requirements
- **NFR-1 (Security/Identity):** Caller identity is provided via `X-User-Id` (`Guid`), and HR role via `X-User-Role: HR`.
- **NFR-2 (Error Handling):** All domain, validation, and authorization errors return structured, human-readable HTTP error responses (`400`, `403`, `404`).
- **NFR-3 (Testability):** Core domain and application logic must be covered by automated xUnit tests (`LeaveManagement.Tests`).
