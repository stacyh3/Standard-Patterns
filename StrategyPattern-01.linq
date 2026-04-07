<Query Kind="Program">
  <NuGetReference Version="8.0.1">Microsoft.Extensions.DependencyInjection</NuGetReference>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
</Query>

// ============================================================================
// STRATEGY PATTERN (Behavioral)
// ============================================================================
// Intent:  Define a family of algorithms, encapsulate each one, and make them
//          interchangeable. Strategy lets the algorithm vary independently
//          from the clients that use it.
//
// When to use:
//   - You have multiple algorithms for a specific task and want to switch
//     between them at runtime.
//   - You want to avoid conditional statements (if/switch) for selecting
//     behavior.
//   - You need to isolate algorithm logic from the code that uses it.
//
// Key participants:
//   Strategy          – declares the interface common to all algorithms
//   ConcreteStrategy  – implements a specific algorithm
//   Context           – maintains a reference to a Strategy and delegates to it
//
// Contrast with State:
//   Strategy: the CLIENT chooses the algorithm externally.
//   State: the OBJECT transitions between behaviors internally.
//
// Real-world examples:
//   - Discount/pricing strategies (this demo)
//   - Sorting algorithms (QuickSort, MergeSort, etc.)
//   - Compression algorithms (ZIP, GZIP, BROTLI)
//   - Authentication schemes (JWT, OAuth, API key)
//   - Validation strategies
// ============================================================================

void Main()
{
	"Strategy Pattern – Checkout Discount Demo".Dump();
	"".Dump();

	// 1) Configure DI container
	var services = new ServiceCollection();

	// Register all strategy implementations
	services.AddSingleton<IDiscountStrategy, NoDiscount>();
	services.AddSingleton<IDiscountStrategy, StudentPercentageDiscount>();
	services.AddSingleton<IDiscountStrategy, VipFixedAmountDiscount>();

	// Register context/service that depends on strategies
	services.AddSingleton<ICheckoutService, CheckoutService>();

	using var provider = services.BuildServiceProvider();

	// 2) Resolve checkout service (DI injects IEnumerable<IDiscountStrategy>)
	var checkout = provider.GetRequiredService<ICheckoutService>();

	var subtotal = 120m;
	new { Subtotal = subtotal.ToCurrency() }.Dump("Order");
	"".Dump();

	// 3) Pick strategy at runtime – strategies come from DI
	"── Applying different strategies to the same subtotal ──".Dump();
	foreach (var strategyName in new[] { "none", "student", "vip" })
	{
		var total = checkout.CalculateTotal(subtotal, strategyName);
		new
		{
			StrategyKey = strategyName,
			FinalTotal = total.ToCurrency()
		}.Dump();
	}
}

// ──────────────────────────────────────────────
// Strategy interface – declares the algorithm contract
// ──────────────────────────────────────────────
public interface IDiscountStrategy
{
	string Key { get; }           // Runtime selector
	string Description { get; }
	decimal Apply(decimal subtotal);
}

// ──────────────────────────────────────────────
// Concrete Strategies – each encapsulates one algorithm
// ──────────────────────────────────────────────
public sealed class NoDiscount : IDiscountStrategy
{
	public string Key => "none";
	public string Description => "No discount.";
	public decimal Apply(decimal subtotal) => subtotal;
}

public sealed class StudentPercentageDiscount : IDiscountStrategy
{
	private const decimal Percent = 0.10m;
	public string Key => "student";
	public string Description => "10% student discount.";
	public decimal Apply(decimal subtotal) => subtotal - (subtotal * Percent);
}

public sealed class VipFixedAmountDiscount : IDiscountStrategy
{
	private const decimal Amount = 15m;
	public string Key => "vip";
	public string Description => "$15 VIP discount.";
	public decimal Apply(decimal subtotal) => Math.Max(0m, subtotal - Amount);
}

// ──────────────────────────────────────────────
// Context – uses strategies injected by DI
// ──────────────────────────────────────────────
public interface ICheckoutService
{
	decimal CalculateTotal(decimal subtotal, string strategyKey);
}

public sealed class CheckoutService : ICheckoutService
{
	private readonly IReadOnlyDictionary<string, IDiscountStrategy> _strategies;

	public CheckoutService(IEnumerable<IDiscountStrategy> strategies)
	{
		_strategies = strategies.ToDictionary(s => s.Key, StringComparer.OrdinalIgnoreCase);
		_strategies.Select(s => new { s.Key, s.Value.Description }).Dump("Registered strategies");
	}

	public decimal CalculateTotal(decimal subtotal, string strategyKey)
	{
		if (!_strategies.TryGetValue(strategyKey, out var strategy))
		{
			throw new ArgumentException($"Unknown strategy key: '{strategyKey}'.");
		}

		return strategy.Apply(subtotal);
	}
}

// ──────────────────────────────────────────────
// Helper extension
// ──────────────────────────────────────────────
public static class MoneyExtensions
{
	public static string ToCurrency(this decimal amount) => amount.ToString("C2");
}