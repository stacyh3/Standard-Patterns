<Query Kind="Program">
</Query>

// ============================================================================
// NULL OBJECT PATTERN (Modern Behavioral)
// ============================================================================
// Intent:  Provide an object with defined neutral ("do nothing") behavior as
//          a substitute for null references, eliminating the need for null checks.
//
// When to use:
//   - You have many places that check for null before calling methods.
//   - A "do nothing" default behavior makes sense for the interface.
//   - You want to simplify client code by removing if-null guards.
//   - You're implementing a default/fallback strategy.
//
// Key participants:
//   AbstractObject  – the interface/base class
//   RealObject      – the actual implementation with real behavior
//   NullObject      – implements the interface with do-nothing behavior
//
// Not an official GoF pattern, but widely recognized as essential.
//
// C# note: With nullable reference types (C# 8+) and null-conditional
// operators (?., ??), some null checks are easier. But Null Object still
// shines when you want polymorphic "do nothing" behavior.
// ============================================================================

void Main()
{
	"Null Object Pattern – Logging Service Demo".Dump();
	"".Dump();

	// ── WITHOUT Null Object (the painful way) ──
	"── WITHOUT Null Object (null checks everywhere) ──".Dump();
	ILogger? logger = GetLoggerUnsafe("none");

	// Client code is cluttered with null checks
	if (logger != null) logger.Info("Starting process...");
	if (logger != null) logger.Warning("Disk space low");
	if (logger != null) logger.Error("Connection failed");
	"(Nothing happened – logger was null, so all guards skipped)".Dump();
	"".Dump();

	// ── WITH Null Object (the clean way) ──
	"── WITH Null Object (no null checks needed) ──".Dump();

	var nullLogger = GetLogger("none");
	var consoleLogger = GetLogger("console");
	var fileLogger = GetLogger("file");

	var loggers = new[] { ("NullLogger", nullLogger), ("ConsoleLogger", consoleLogger), ("FileLogger", fileLogger) };

	foreach (var (name, log) in loggers)
	{
		$"── Using {name} ──".Dump();
		// NO null checks – NullLogger simply does nothing
		log.Info("Application starting...");
		log.Warning("Cache miss rate high");
		log.Error("Database timeout");
		"".Dump();
	}

	// ── Practical example: Order processing with optional notification ──
	"── Practical: Order processing with optional notifier ──".Dump();
	ProcessOrder("ORD-100", 49.99m, GetNotifier("email"));
	ProcessOrder("ORD-101", 29.99m, GetNotifier("none"));  // no notification, no null checks
}

void ProcessOrder(string orderId, decimal amount, IOrderNotifier notifier)
{
	$"  Processing {orderId} for {amount:C2}...".Dump();
	// No if-null check needed! NullNotifier simply does nothing.
	notifier.NotifyConfirmation(orderId, amount);
	notifier.NotifyShipped(orderId);
}

// ──────────────────────────────────────────────
// Interface
// ──────────────────────────────────────────────
public interface ILogger
{
	void Info(string message);
	void Warning(string message);
	void Error(string message);
}

// ──────────────────────────────────────────────
// Real implementations
// ──────────────────────────────────────────────
public class ConsoleLogger : ILogger
{
	public void Info(string message) => $"  ℹ️ INFO: {message}".Dump();
	public void Warning(string message) => $"  ⚠️ WARN: {message}".Dump();
	public void Error(string message) => $"  ❌ ERROR: {message}".Dump();
}

public class FileLogger : ILogger
{
	public void Info(string message) => $"  📄 [FILE] INFO: {message}".Dump();
	public void Warning(string message) => $"  📄 [FILE] WARN: {message}".Dump();
	public void Error(string message) => $"  📄 [FILE] ERROR: {message}".Dump();
}

// ──────────────────────────────────────────────
// Null Object – does nothing, but satisfies the interface contract
// ──────────────────────────────────────────────
public sealed class NullLogger : ILogger
{
	// Singleton instance (there's no state, so one instance is fine)
	public static readonly NullLogger Instance = new();

	public void Info(string message) { }      // intentionally empty
	public void Warning(string message) { }   // intentionally empty
	public void Error(string message) { }     // intentionally empty
}

// Factory method – returns NullLogger instead of null
ILogger GetLogger(string type) => type.ToLower() switch
{
	"console" => new ConsoleLogger(),
	"file" => new FileLogger(),
	_ => NullLogger.Instance   // <── Null Object instead of null
};

// Unsafe version for comparison – returns null
ILogger? GetLoggerUnsafe(string type) => type.ToLower() switch
{
	"console" => new ConsoleLogger(),
	"file" => new FileLogger(),
	_ => null   // 💀 forces null checks everywhere
};

// ──────────────────────────────────────────────
// Second example: Order Notifier
// ──────────────────────────────────────────────
public interface IOrderNotifier
{
	void NotifyConfirmation(string orderId, decimal amount);
	void NotifyShipped(string orderId);
}

public class EmailNotifier : IOrderNotifier
{
	public void NotifyConfirmation(string orderId, decimal amount)
		=> $"  📧 Email: Order {orderId} confirmed for {amount:C2}".Dump();

	public void NotifyShipped(string orderId)
		=> $"  📧 Email: Order {orderId} has shipped!".Dump();
}

public sealed class NullNotifier : IOrderNotifier
{
	public static readonly NullNotifier Instance = new();
	public void NotifyConfirmation(string orderId, decimal amount) { }
	public void NotifyShipped(string orderId) { }
}

IOrderNotifier GetNotifier(string type) => type.ToLower() switch
{
	"email" => new EmailNotifier(),
	_ => NullNotifier.Instance
};
