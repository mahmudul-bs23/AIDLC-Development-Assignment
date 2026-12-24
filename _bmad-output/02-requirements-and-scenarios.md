# Phase 2: Requirements and Scenarios — Leave Request Management

## 1. User Stories & Acceptance Criteria

### Story 1: Submit Leave Request (Employee)
**As an** authenticated employee,  
**I want** to submit a leave request with a leave type, start date, end date, and reason,  
**So that** my manager can review and decide on it.

**Acceptance Criteria:**
- **AC-1.1:** Given an authenticated employee, when they submit a valid leave request (`EndDate >= StartDate`, valid leave type), then the request is saved in `Pending` status and visible in their request list.
- **AC-1.2:** Given `EndDate < StartDate`, when the employee submits the request, then the system rejects it with a clear validation message (e.g., *"End date cannot be earlier than start date."*).

### Story 2: Decide on Leave Request (Manager)
**As an** assigned manager,  
**I want** to approve or reject a `Pending` leave request assigned to me,  
**So that** the employee knows the outcome and the decision is recorded.

**Acceptance Criteria:**
- **AC-2.1:** Given a `Pending` request assigned to the manager, when the manager approves it, then the status changes to `Approved` and the deciding user ID and timestamp are recorded.
- **AC-2.2:** Given a `Pending` request assigned to the manager, when the manager rejects it, then the status changes to `Rejected` and the deciding user ID and timestamp are recorded.
- **AC-2.3:** Given an employee or a manager outside the authorized scope, when they attempt to approve or reject a request, then the system blocks the action with a clear unauthorized explanation.

### Story 3: View Leave Requests (Employee, Manager, HR)
**As an** employee, manager, or HR user,  
**I want** to view leave requests within my authorized scope,  
**So that** I can track request statuses and decisions.

**Acceptance Criteria:**
- **AC-3.1:** Employees can view only their own leave requests and current statuses (`Pending`, `Approved`, `Rejected`).
- **AC-3.2:** Managers can view leave requests assigned to them.
- **AC-3.3:** Authorized HR users can view leave requests across the entire organization.

---

## 2. Key Scenarios

### Scenario A: Normal Request and Approval Flow
1. Employee authenticates and submits a leave request (`Annual Leave`, `2026-12-28` to `2026-12-30`, `"Family trip"`).
2. System validates `EndDate >= StartDate` and creates the request with `Status = Pending`.
3. Assigned manager views their pending requests, selects the request, and clicks **Approve**.
4. System verifies the caller is the assigned manager, transitions status to `Approved`, and records `DecidedByUserId` and `DecidedAtUtc`.
5. Employee views their requests and sees `Status = Approved` with decision details.

### Scenario B: Rejection Flow
1. Assigned manager reviews a `Pending` request and clicks **Reject** (with optional/policy-driven reason).
2. System verifies authorization, transitions status to `Rejected`, and records `DecidedByUserId` and `DecidedAtUtc`.
3. Employee sees `Status = Rejected`.

### Scenario C: Validation Failure (Invalid Dates)
1. Employee submits a request with `StartDate = 2026-12-30` and `EndDate = 2026-12-28`.
2. System rejects the request before persistence and returns a clear error message: *"End date cannot be earlier than start date."*

### Scenario D: Unauthorized Decision Attempt
1. Another employee (or a manager not assigned to the employee) attempts to approve/reject a request.
2. System denies the request (`403 Forbidden`) and returns a clear explanation: *"You are not authorized to decide on this leave request."*
