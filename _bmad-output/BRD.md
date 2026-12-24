# Business Requirements Document (BRD) — Leave Request Management

## 1. Executive Summary
The **Leave Request Management** module provides a focused, auditable workflow for employees to submit leave requests, managers to review and decide on them, and HR users to monitor requests across the organization. It is built in .NET (`net11.0`) following the AWS AIDLC workflow and BMAD methodology.

## 2. Business Objectives
1. **Standardize Leave Submission:** Enable employees to submit leave requests with consistent fields (leave type, date range, reason) and immediate status tracking.
2. **Enforce Managerial Accountability:** Ensure only the assigned manager can approve or reject a request, with the deciding user and UTC timestamp persisted.
3. **Provide Organizational Visibility:** Give HR users a read-only view of all leave requests across the organization while restricting employees and managers to their authorized scopes.
4. **Prevent Invalid & Conflicting Requests:** Block invalid date ranges (`EndDate < StartDate`) and overlapping `Pending`/`Approved` requests at submission time.

## 3. Stakeholders & User Roles
| Role | Description | Primary Needs |
| :--- | :--- | :--- |
| **Employee** | Any authenticated staff member | Submit leave requests, view own request history and statuses (`Pending`, `Approved`, `Rejected`). |
| **Manager** | Team lead / supervisor assigned to approve requests | View requests assigned to them; approve or reject `Pending` requests with optional decision comments. |
| **HR User** | Human Resources personnel (`X-User-Role: HR`) | View all leave requests across the organization for oversight and reporting. |

## 4. Scope
### In Scope (v1)
- Leave request submission (`EmployeeId`, `AssignedManagerId`, `LeaveType`, `StartDate`, `EndDate`, `Reason`).
- Request lifecycle management (`Pending` → `Approved` / `Rejected`).
- Decision audit trail (`DecidedByUserId`, `DecidedAtUtc`, optional `DecisionComment`).
- Role-based visibility (Employee: own, Manager: assigned, HR: all).
- Validation (`EndDate >= StartDate`, no overlapping `Pending`/`Approved` requests).
- Authorization enforcement (`403 Forbidden` for unauthorized decisions).

### Out of Scope (v1)
- Leave balance tracking and accrual/deduction.
- Payroll calculation and integration.
- Country-specific leave laws, public holidays, and weekend calculations.
- Editing or cancelling requests after submission.
- Manager delegation / backup approvers.

## 5. Business Rules & Assumptions
- **BR-1:** `EndDate` must be greater than or equal to `StartDate`.
- **BR-2:** Overlapping `Pending` or `Approved` leave requests for the same employee are rejected.
- **BR-3:** Only `Pending` requests can be approved or rejected.
- **BR-4:** Only the assigned manager (`AssignedManagerId`) can approve or reject a request; managers cannot self-approve.
- **BR-5:** Rejection reason (`DecisionComment`) is optional in v1.

## 6. Success Metrics
- 100% of valid employee submissions are persisted in `Pending` status and immediately visible.
- 100% of unauthorized decision attempts are blocked with `403 Forbidden` and a clear error message.
- 100% of invalid date ranges and overlapping requests are rejected with `400 Bad Request` before persistence.
