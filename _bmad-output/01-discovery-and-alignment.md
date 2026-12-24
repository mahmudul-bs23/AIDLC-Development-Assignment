# Phase 1: Discovery and Alignment — Leave Request Management

## 1. Business Goal
Deliver a focused **Leave Request Management** module in the team's .NET stack following the AWS AIDLC workflow. The module enables employees to submit leave requests, managers to review and decide on them, and HR users to view requests across the organization.

## 2. Users & Roles
| Role | Responsibilities |
| :--- | :--- |
| **Employee** | Submit leave requests for a date range and leave type; view own requests and their current status (`Pending`, `Approved`, `Rejected`). |
| **Manager** | View leave requests assigned to them; approve or reject requests with the decision recorded (deciding user + timestamp). |
| **HR User** | View leave requests across the entire organization. |

## 3. Scope
### In Scope (v1)
- Creating and viewing leave requests.
- Leave request fields: Employee, Leave Type, Start Date, End Date, Reason, Status (`Pending`, `Approved`, `Rejected`), and Decision Information (deciding user, decision timestamp, optional/policy-driven rejection reason).
- Manager approval or rejection with decision recorded.
- Role-based visibility: Employees see own requests; Managers see assigned team requests; HR users see all organizational requests.
- Validation: `EndDate >= StartDate`.
- Authorization: Prevent unauthorized decisions (e.g., employee deciding another employee's request; manager deciding outside their scope).
- Clear, visible error/explanation when an action cannot be completed.

### Out of Scope (v1)
- Payroll calculation.
- Country-specific leave law.
- Full HR suite.

## 4. Success Measures
1. Authenticated employees can submit valid leave requests and immediately see them in `Pending` status.
2. Assigned managers can approve or reject `Pending` requests, with deciding user and timestamp persisted.
3. Unauthorized decision attempts are blocked with a clear explanation.
4. Invalid date ranges (`EndDate < StartDate`) are rejected with a clear validation message.
5. Employees, managers, and HR users each see only the requests within their authorized scope.

## 5. Unresolved Questions & Policy Dependencies
Before finalizing implementation, the following policy questions must be confirmed with stakeholders/HR:
1. **Pending Balance Reservation:** Does a `Pending` request reserve or reduce leave balance?
2. **Non-Working Days:** How are weekends, public holidays, and non-working days counted?
3. **Overlapping Requests:** Can an employee submit overlapping leave requests?
4. **Edit / Cancel:** Can a request be edited or cancelled after submission (while `Pending` or after `Approved`)?
5. **Self-Approval:** Can a manager decide their own leave request?
6. **Rejection Reason:** Is a rejection reason mandatory when a manager rejects a request?
7. **Manager Unavailability:** What happens when the assigned manager is unavailable (e.g., delegation or backup approver)?
8. **Balance Tracking:** Is leave balance tracking included in this first version or deferred?

## 6. Documented Assumptions & Impact
| Assumption | Impact if Changed |
| :--- | :--- |
| **Balance tracking is deferred in v1** (focus is on request submission, decision, and visibility). | If included in v1, we must add `LeaveAllocation` / `LeaveBalance` entities, deduction/reservation rules, and holiday/weekend calculation logic. |
| **Managers cannot approve their own requests** (must be escalated or handled by HR/skip-level). | If self-approval is allowed, authorization checks must permit `ManagerId == EmployeeId` for manager-level users. |
| **Overlapping requests are disallowed** for the same employee in `Pending` or `Approved` status. | If allowed, overlap validation can be removed or downgraded to a warning. |
| **Rejection reason is optional** in the core model unless HR mandates it. | If mandatory, add a required validation rule on the `Reject` command. |
| **Requests cannot be edited/cancelled after a decision** in v1. | If cancellation/editing is required, add `Cancelled` status and state-transition rules. |
