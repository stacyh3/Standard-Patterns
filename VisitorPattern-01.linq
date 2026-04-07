<Query Kind="Program">
</Query>

// ============================================================================
// VISITOR PATTERN (Behavioral)
// ============================================================================
// Intent:  Represent an operation to be performed on the elements of an object
//          structure. Visitor lets you define a new operation without changing
//          the classes of the elements on which it operates.
//
// When to use:
//   - You need to perform many unrelated operations on an object structure.
//   - The classes in the structure rarely change, but you often add new operations.
//   - You want to avoid polluting element classes with unrelated behaviors.
//
// Key participants:
//   Visitor          – declares Visit methods for each element type
//   ConcreteVisitor  – implements operations for each element type
//   Element          – declares Accept(visitor) method
//   ConcreteElement  – implements Accept by calling the correct Visit method
//   ObjectStructure  – the collection of elements
//
// Trade-off:
//   + Easy to add new operations (add a new Visitor)
//   − Hard to add new element types (must update all Visitors)
//
// Real-world examples:
//   - Syntax tree analysis (compiler/linter operations)
//   - Document export (HTML, PDF, Markdown from same AST)
//   - Tax calculation across different asset types
// ============================================================================

void Main()
{
	"Visitor Pattern – Employee Report Generation Demo".Dump();
	"".Dump();

	// Object structure – company org
	var employees = new List<IEmployee>
	{
		new FullTimeEmployee("Alice", "Engineering", 120_000m),
		new FullTimeEmployee("Bob", "Marketing", 95_000m),
		new ContractEmployee("Carol", "Engineering", 150m, 160),
		new InternEmployee("Dave", "Engineering", 25m, 400),
		new ContractEmployee("Eve", "Design", 120m, 200),
	};

	// Visitor 1: Calculate total compensation
	"── Visitor 1: Compensation Report ──".Dump();
	var compVisitor = new CompensationVisitor();
	foreach (var emp in employees)
		emp.Accept(compVisitor);
	compVisitor.Report.Dump();
	$"Total payroll: {compVisitor.Total:C0}".Dump();
	"".Dump();

	// Visitor 2: Headcount by department
	"── Visitor 2: Department Headcount ──".Dump();
	var headcountVisitor = new HeadcountVisitor();
	foreach (var emp in employees)
		emp.Accept(headcountVisitor);
	headcountVisitor.GetCounts().Dump();
	"".Dump();

	// Visitor 3: Tax withholding calculation
	"── Visitor 3: Tax Withholding ──".Dump();
	var taxVisitor = new TaxWithholdingVisitor();
	foreach (var emp in employees)
		emp.Accept(taxVisitor);
	taxVisitor.Report.Dump();

	// Key takeaway: we added 3 operations without modifying any Employee class
}

// ──────────────────────────────────────────────
// Element interface – the Accept method enables double dispatch
// ──────────────────────────────────────────────
public interface IEmployee
{
	string Name { get; }
	string Department { get; }
	void Accept(IEmployeeVisitor visitor);  // <── the key method
}

// ──────────────────────────────────────────────
// Concrete Elements
// ──────────────────────────────────────────────
public class FullTimeEmployee : IEmployee
{
	public string Name { get; }
	public string Department { get; }
	public decimal AnnualSalary { get; }

	public FullTimeEmployee(string name, string dept, decimal salary)
	{
		Name = name; Department = dept; AnnualSalary = salary;
	}

	// Double dispatch: calls the specific overload for this type
	public void Accept(IEmployeeVisitor visitor) => visitor.Visit(this);
}

public class ContractEmployee : IEmployee
{
	public string Name { get; }
	public string Department { get; }
	public decimal HourlyRate { get; }
	public int HoursWorked { get; }

	public ContractEmployee(string name, string dept, decimal rate, int hours)
	{
		Name = name; Department = dept; HourlyRate = rate; HoursWorked = hours;
	}

	public void Accept(IEmployeeVisitor visitor) => visitor.Visit(this);
}

public class InternEmployee : IEmployee
{
	public string Name { get; }
	public string Department { get; }
	public decimal Stipend { get; }
	public int HoursWorked { get; }

	public InternEmployee(string name, string dept, decimal stipend, int hours)
	{
		Name = name; Department = dept; Stipend = stipend; HoursWorked = hours;
	}

	public void Accept(IEmployeeVisitor visitor) => visitor.Visit(this);
}

// ──────────────────────────────────────────────
// Visitor interface – one Visit method per element type
// ──────────────────────────────────────────────
public interface IEmployeeVisitor
{
	void Visit(FullTimeEmployee emp);
	void Visit(ContractEmployee emp);
	void Visit(InternEmployee emp);
}

// ──────────────────────────────────────────────
// Concrete Visitors – each is a NEW operation
// ──────────────────────────────────────────────
public class CompensationVisitor : IEmployeeVisitor
{
	public List<object> Report { get; } = new();
	public decimal Total { get; private set; }

	public void Visit(FullTimeEmployee emp)
	{
		Total += emp.AnnualSalary;
		Report.Add(new { emp.Name, Type = "Full-time", Compensation = emp.AnnualSalary.ToString("C0") });
	}

	public void Visit(ContractEmployee emp)
	{
		var comp = emp.HourlyRate * emp.HoursWorked;
		Total += comp;
		Report.Add(new { emp.Name, Type = "Contract", Compensation = comp.ToString("C0") });
	}

	public void Visit(InternEmployee emp)
	{
		var comp = emp.Stipend * emp.HoursWorked;
		Total += comp;
		Report.Add(new { emp.Name, Type = "Intern", Compensation = comp.ToString("C0") });
	}
}

public class HeadcountVisitor : IEmployeeVisitor
{
	private readonly Dictionary<string, (int FT, int Contract, int Intern)> _counts = new();

	public void Visit(FullTimeEmployee emp) => AddCount(emp.Department, ft: 1);
	public void Visit(ContractEmployee emp) => AddCount(emp.Department, contract: 1);
	public void Visit(InternEmployee emp) => AddCount(emp.Department, intern: 1);

	private void AddCount(string dept, int ft = 0, int contract = 0, int intern = 0)
	{
		if (!_counts.ContainsKey(dept)) _counts[dept] = (0, 0, 0);
		var c = _counts[dept];
		_counts[dept] = (c.FT + ft, c.Contract + contract, c.Intern + intern);
	}

	public IEnumerable<object> GetCounts() =>
		_counts.Select(kv => new
		{
			Department = kv.Key,
			FullTime = kv.Value.FT,
			Contract = kv.Value.Contract,
			Interns = kv.Value.Intern,
			Total = kv.Value.FT + kv.Value.Contract + kv.Value.Intern
		});
}

public class TaxWithholdingVisitor : IEmployeeVisitor
{
	public List<object> Report { get; } = new();

	public void Visit(FullTimeEmployee emp)
	{
		var tax = emp.AnnualSalary * 0.22m; // simplified bracket
		Report.Add(new { emp.Name, Type = "W-2", EstimatedTax = tax.ToString("C0") });
	}

	public void Visit(ContractEmployee emp)
	{
		var income = emp.HourlyRate * emp.HoursWorked;
		var tax = income * 0.30m; // self-employment tax simulation
		Report.Add(new { emp.Name, Type = "1099", EstimatedTax = tax.ToString("C0") });
	}

	public void Visit(InternEmployee emp)
	{
		var income = emp.Stipend * emp.HoursWorked;
		var tax = income * 0.10m; // lower bracket
		Report.Add(new { emp.Name, Type = "Intern-W-2", EstimatedTax = tax.ToString("C0") });
	}
}
