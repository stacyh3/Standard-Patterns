<Query Kind="Program">
</Query>

// ============================================================================
// SINGLETON PATTERN (Creational)
// ============================================================================
// Intent:  Ensure a class has only one instance and provide a global point
//          of access to it.
//
// When to use:
//   - Exactly one instance of a class is needed (config, logging, thread pool).
//   - You need a well-known access point to that instance.
//
// Key participants:
//   Singleton – the class itself, which controls its own instantiation.
//
// ⚠️  CAUTION:
//   - Singletons are often overused. Prefer DI with a singleton lifetime
//     (services.AddSingleton<T>) over hand-rolled singletons.
//   - Global mutable state makes testing harder.
//   - Thread-safety must be handled explicitly.
//
// This demo shows THREE approaches:
//   1) Classic thread-safe Singleton (Lazy<T>)
//   2) Modern .NET approach via DI container (preferred)
//   3) Why it matters – demonstrating single-instance guarantees
// ============================================================================

void Main()
{
	"Singleton Pattern – Application Configuration Demo".Dump();
	"".Dump();

	// ── Approach 1: Classic Singleton ──
	"1) Classic Singleton (Lazy<T>):".Dump();
	var config1 = AppConfig.Instance;
	var config2 = AppConfig.Instance;

	config1.Set("AppName", "LINQPad Demo");
	config1.Set("Version", "1.0.0");

	new
	{
		SameInstance = ReferenceEquals(config1, config2),
		AppName = config2.Get("AppName"),   // set via config1, read via config2
		Version = config2.Get("Version")
	}.Dump("Classic Singleton proof");
	"".Dump();

	// ── Approach 2: DI Container (preferred in modern .NET) ──
	"2) DI Container Singleton (recommended approach):".Dump();
	var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
	services.AddSingleton<IConnectionPool, ConnectionPool>();

	using var provider = services.BuildServiceProvider();

	var pool1 = provider.GetRequiredService<IConnectionPool>();
	var pool2 = provider.GetRequiredService<IConnectionPool>();

	pool1.Borrow();
	pool1.Borrow();

	new
	{
		SameInstance = ReferenceEquals(pool1, pool2),
		ActiveConnections = pool2.ActiveCount   // same object
	}.Dump("DI Singleton proof");
	"".Dump();

	// ── Approach 3: Why it matters ──
	"3) Thread-safety demo – 100 parallel requests all get the same instance:".Dump();
	var ids = new System.Collections.Concurrent.ConcurrentBag<int>();
	Parallel.For(0, 100, _ =>
	{
		ids.Add(AppConfig.Instance.GetHashCode());
	});

	new
	{
		UniqueInstances = ids.Distinct().Count(),
		TotalAccesses = ids.Count
	}.Dump("Thread-safety verification");
}

// ──────────────────────────────────────────────
// Classic Singleton using Lazy<T> (thread-safe by default)
// ──────────────────────────────────────────────
public sealed class AppConfig
{
	// Lazy<T> guarantees thread-safe, one-time initialization
	private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());
	public static AppConfig Instance => _instance.Value;

	private readonly Dictionary<string, string> _settings = new();

	// Private constructor prevents external instantiation
	private AppConfig()
	{
		$"  [AppConfig] Created at {DateTime.Now:HH:mm:ss.fff}".Dump();
	}

	public void Set(string key, string value) => _settings[key] = value;

	public string Get(string key)
		=> _settings.TryGetValue(key, out var val) ? val : "(not set)";
}

// ──────────────────────────────────────────────
// DI-friendly singleton (no static, no private constructor)
// Let the DI container manage the lifetime
// ──────────────────────────────────────────────
public interface IConnectionPool
{
	int ActiveCount { get; }
	void Borrow();
	void Return();
}

public sealed class ConnectionPool : IConnectionPool
{
	private int _active;

	public ConnectionPool()
	{
		$"  [ConnectionPool] Created at {DateTime.Now:HH:mm:ss.fff}".Dump();
	}

	public int ActiveCount => _active;
	public void Borrow() => Interlocked.Increment(ref _active);
	public void Return() => Interlocked.Decrement(ref _active);
}
