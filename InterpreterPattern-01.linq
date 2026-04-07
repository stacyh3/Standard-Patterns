<Query Kind="Program">
</Query>

// ============================================================================
// INTERPRETER PATTERN (Behavioral)
// ============================================================================
// Intent:  Given a language, define a representation for its grammar along
//          with an interpreter that uses the representation to interpret
//          sentences in the language.
//
// When to use:
//   - You have a simple, well-defined grammar to parse and evaluate.
//   - Efficiency is not a critical concern (for complex grammars, use a
//     parser generator instead).
//
// Key participants:
//   AbstractExpression   – declares Interpret() method
//   TerminalExpression   – implements Interpret for terminal symbols (literals)
//   NonterminalExpression – implements Interpret for grammar rules (operators)
//   Context              – contains information global to the interpreter
//   Client               – builds the abstract syntax tree and invokes interpret
//
// Real-world examples:
//   - SQL WHERE clause evaluation
//   - Regular expressions
//   - Mathematical expression evaluators
//   - Rule engines / business rule DSLs
//
// Note: This pattern is less commonly used directly today. LINQ itself is
// essentially an interpreter for query expressions. But knowing it helps
// you understand expression trees, rule engines, and DSLs.
// ============================================================================

void Main()
{
	"Interpreter Pattern – Boolean Expression Evaluator Demo".Dump();
	"".Dump();

	// Context: variable bindings
	var context = new Dictionary<string, bool>
	{
		["x"] = true,
		["y"] = false,
		["z"] = true
	};

	context.Dump("Variable bindings");
	"".Dump();

	// Build expression trees manually (a parser would automate this)
	// Expression 1: x AND y
	var expr1 = new AndExpression(new Variable("x"), new Variable("y"));
	Evaluate("x AND y", expr1, context);

	// Expression 2: x OR y
	var expr2 = new OrExpression(new Variable("x"), new Variable("y"));
	Evaluate("x OR y", expr2, context);

	// Expression 3: NOT y
	var expr3 = new NotExpression(new Variable("y"));
	Evaluate("NOT y", expr3, context);

	// Expression 4: (x AND z) OR (NOT y)
	var expr4 = new OrExpression(
		new AndExpression(new Variable("x"), new Variable("z")),
		new NotExpression(new Variable("y"))
	);
	Evaluate("(x AND z) OR (NOT y)", expr4, context);

	// Expression 5: NOT (x OR y) AND z
	var expr5 = new AndExpression(
		new NotExpression(
			new OrExpression(new Variable("x"), new Variable("y"))
		),
		new Variable("z")
	);
	Evaluate("NOT (x OR y) AND z", expr5, context);

	"".Dump();

	// Show how changing context changes results
	"── Same expression, different context ──".Dump();
	var expr = new AndExpression(new Variable("x"), new Variable("y"));

	var context2 = new Dictionary<string, bool> { ["x"] = true, ["y"] = true };
	Evaluate("x AND y (both true)", expr, context2);

	var context3 = new Dictionary<string, bool> { ["x"] = false, ["y"] = true };
	Evaluate("x AND y (x=false)", expr, context3);
}

void Evaluate(string label, IExpression expr, Dictionary<string, bool> context)
{
	new { Expression = label, Result = expr.Interpret(context) }.Dump();
}

// ──────────────────────────────────────────────
// Abstract Expression
// ──────────────────────────────────────────────
public interface IExpression
{
	bool Interpret(Dictionary<string, bool> context);
}

// ──────────────────────────────────────────────
// Terminal Expression – a variable lookup
// ──────────────────────────────────────────────
public class Variable : IExpression
{
	private readonly string _name;
	public Variable(string name) => _name = name;

	public bool Interpret(Dictionary<string, bool> context)
	{
		if (!context.TryGetValue(_name, out var value))
			throw new ArgumentException($"Undefined variable: '{_name}'");
		return value;
	}
}

// Also a Terminal Expression – a literal boolean
public class Literal : IExpression
{
	private readonly bool _value;
	public Literal(bool value) => _value = value;
	public bool Interpret(Dictionary<string, bool> context) => _value;
}

// ──────────────────────────────────────────────
// Nonterminal Expressions – operators
// ──────────────────────────────────────────────
public class AndExpression : IExpression
{
	private readonly IExpression _left;
	private readonly IExpression _right;

	public AndExpression(IExpression left, IExpression right)
	{
		_left = left;
		_right = right;
	}

	public bool Interpret(Dictionary<string, bool> context)
		=> _left.Interpret(context) && _right.Interpret(context);
}

public class OrExpression : IExpression
{
	private readonly IExpression _left;
	private readonly IExpression _right;

	public OrExpression(IExpression left, IExpression right)
	{
		_left = left;
		_right = right;
	}

	public bool Interpret(Dictionary<string, bool> context)
		=> _left.Interpret(context) || _right.Interpret(context);
}

public class NotExpression : IExpression
{
	private readonly IExpression _expr;
	public NotExpression(IExpression expr) => _expr = expr;

	public bool Interpret(Dictionary<string, bool> context)
		=> !_expr.Interpret(context);
}
