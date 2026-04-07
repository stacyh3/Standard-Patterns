<Query Kind="Program">
</Query>

// ============================================================================
// CHAIN OF RESPONSIBILITY PATTERN (Behavioral)
// ============================================================================
// Intent:  Avoid coupling the sender of a request to its receiver by giving
//          more than one object a chance to handle the request. Chain the
//          receiving objects and pass the request along the chain until an
//          object handles it.
//
// When to use:
//   - More than one object may handle a request, and the handler isn't known a priori.
//   - You want to issue a request to several objects without specifying the receiver.
//   - The set of handlers should be specified dynamically.
//
// Key participants:
//   Handler         – defines the interface for handling requests; holds successor link
//   ConcreteHandler – handles requests it's responsible for; forwards the rest
//   Client          – initiates the request to a handler on the chain
//
// Real-world examples:
//   - ASP.NET middleware pipeline
//   - Exception handling (catch blocks)
//   - Approval workflows (employee → manager → director → VP)
//   - Logging levels
// ============================================================================

void Main()
{
	"Chain of Responsibility Pattern – Expense Approval Demo".Dump();
	"".Dump();

	// Build the chain: TeamLead → Manager → Director → VP
	var chain = new TeamLeadApprover();
	chain
		.SetNext(new ManagerApprover())
		.SetNext(new DirectorApprover())
		.SetNext(new VpApprover());

	// Submit expenses of varying amounts
	var expenses = new[]
	{
		new ExpenseRequest("Office supplies", 50m, "Alice"),
		new ExpenseRequest("Team lunch", 400m, "Bob"),
		new ExpenseRequest("Conference tickets", 2_500m, "Carol"),
		new ExpenseRequest("New server rack", 15_000m, "Dave"),
		new ExpenseRequest("Building renovation", 150_000m, "Eve"),
	};

	foreach (var expense in expenses)
	{
		$"── {expense.Description}: {expense.Amount:C0} (requested by {expense.Requester}) ──".Dump();
		var result = chain.Handle(expense);
		result.Dump();
		"".Dump();
	}
}

// ──────────────────────────────────────────────
// Request object
// ──────────────────────────────────────────────
public record ExpenseRequest(string Description, decimal Amount, string Requester);
public record ApprovalResult(bool Approved, string ApprovedBy, string Message);

// ──────────────────────────────────────────────
// Handler – abstract base with chaining logic
// ──────────────────────────────────────────────
public abstract class ExpenseApprover
{
	private ExpenseApprover? _next;

	public ExpenseApprover SetNext(ExpenseApprover next)
	{
		_next = next;
		return next;  // enables fluent chaining
	}

	public ApprovalResult Handle(ExpenseRequest request)
	{
		if (CanApprove(request))
			return Approve(request);

		if (_next != null)
			return _next.Handle(request);

		return new ApprovalResult(false, "None",
			$"No one in the chain can approve {request.Amount:C0}. Requires board review.");
	}

	protected abstract bool CanApprove(ExpenseRequest request);
	protected abstract ApprovalResult Approve(ExpenseRequest request);
}

// ──────────────────────────────────────────────
// Concrete Handlers – each has a different approval limit
// ──────────────────────────────────────────────
public class TeamLeadApprover : ExpenseApprover
{
	protected override bool CanApprove(ExpenseRequest r) => r.Amount <= 100m;
	protected override ApprovalResult Approve(ExpenseRequest r)
		=> new(true, "Team Lead", $"Approved {r.Amount:C0} (within $100 limit)");
}

public class ManagerApprover : ExpenseApprover
{
	protected override bool CanApprove(ExpenseRequest r) => r.Amount <= 1_000m;
	protected override ApprovalResult Approve(ExpenseRequest r)
		=> new(true, "Manager", $"Approved {r.Amount:C0} (within $1,000 limit)");
}

public class DirectorApprover : ExpenseApprover
{
	protected override bool CanApprove(ExpenseRequest r) => r.Amount <= 10_000m;
	protected override ApprovalResult Approve(ExpenseRequest r)
		=> new(true, "Director", $"Approved {r.Amount:C0} (within $10,000 limit)");
}

public class VpApprover : ExpenseApprover
{
	protected override bool CanApprove(ExpenseRequest r) => r.Amount <= 50_000m;
	protected override ApprovalResult Approve(ExpenseRequest r)
		=> new(true, "VP", $"Approved {r.Amount:C0} (within $50,000 limit)");
}
