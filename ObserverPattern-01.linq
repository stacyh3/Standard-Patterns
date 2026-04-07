<Query Kind="Program">
</Query>

// ============================================================================
// OBSERVER PATTERN (Behavioral)
// ============================================================================
// Intent:  Define a one-to-many dependency between objects so that when one
//          object changes state, all its dependents are notified and updated
//          automatically.
//
// When to use:
//   - A change to one object requires changing others, and you don't know
//     how many objects need to change.
//   - An object should notify other objects without knowing who they are.
//   - You want loose coupling between the publisher and its subscribers.
//
// Key participants:
//   Subject (Observable)  – maintains a list of observers; sends notifications
//   Observer              – defines an update interface for notification
//   ConcreteSubject       – stores state and notifies observers on change
//   ConcreteObserver      – reacts to notifications
//
// C# note:
//   - C# events and delegates ARE the Observer pattern (built into the language)
//   - IObservable<T>/IObserver<T> provide a push-based notification model
//   - This demo shows both the classic pattern AND C# events
// ============================================================================

void Main()
{
	"Observer Pattern – Stock Price Monitor Demo".Dump();
	"".Dump();

	// ── 1) Classic Observer Pattern ──
	"── 1) Classic Observer Pattern ──".Dump();
	var stockFeed = new StockPriceFeed();

	var dashboard = new DashboardDisplay();
	var alertSystem = new PriceAlertSystem(threshold: 5.0m);
	var logger = new PriceLogger();

	// Subscribe observers
	stockFeed.Subscribe(dashboard);
	stockFeed.Subscribe(alertSystem);
	stockFeed.Subscribe(logger);

	// Price changes notify ALL observers automatically
	stockFeed.UpdatePrice("MSFT", 425.50m);
	stockFeed.UpdatePrice("MSFT", 432.10m);  // +6.60 → triggers alert
	stockFeed.UpdatePrice("AAPL", 178.25m);

	"".Dump();

	// Unsubscribe one observer
	"── Unsubscribe dashboard, then update ──".Dump();
	stockFeed.Unsubscribe(dashboard);
	stockFeed.UpdatePrice("MSFT", 430.00m);

	"".Dump();

	// ── 2) Modern C# events (Observer built into the language) ──
	"── 2) C# Events (language-level Observer) ──".Dump();
	var modernFeed = new ModernStockFeed();

	// Subscribe using C# event syntax
	modernFeed.PriceChanged += (sender, e) =>
		$"  Event handler: {e.Symbol} → {e.Price:C2}".Dump();

	modernFeed.PriceChanged += (sender, e) =>
		$"  Second handler: {e.Symbol} changed by {e.Change:+0.00;-0.00}".Dump();

	modernFeed.UpdatePrice("GOOG", 141.80m);
	modernFeed.UpdatePrice("GOOG", 143.25m);
}

// ──────────────────────────────────────────────
// Observer interface (classic)
// ──────────────────────────────────────────────
public interface IStockObserver
{
	void Update(string symbol, decimal price, decimal change);
}

// ──────────────────────────────────────────────
// Subject (Observable) – classic implementation
// ──────────────────────────────────────────────
public class StockPriceFeed
{
	private readonly List<IStockObserver> _observers = new();
	private readonly Dictionary<string, decimal> _prices = new();

	public void Subscribe(IStockObserver observer) => _observers.Add(observer);
	public void Unsubscribe(IStockObserver observer) => _observers.Remove(observer);

	public void UpdatePrice(string symbol, decimal newPrice)
	{
		_prices.TryGetValue(symbol, out var oldPrice);
		var change = newPrice - oldPrice;
		_prices[symbol] = newPrice;

		// Notify ALL observers
		foreach (var observer in _observers)
			observer.Update(symbol, newPrice, change);
	}
}

// ──────────────────────────────────────────────
// Concrete Observers – each reacts differently
// ──────────────────────────────────────────────
public class DashboardDisplay : IStockObserver
{
	public void Update(string symbol, decimal price, decimal change)
	{
		var arrow = change >= 0 ? "▲" : "▼";
		$"  📊 Dashboard: {symbol} = {price:C2} {arrow}{Math.Abs(change):0.00}".Dump();
	}
}

public class PriceAlertSystem : IStockObserver
{
	private readonly decimal _threshold;
	public PriceAlertSystem(decimal threshold) => _threshold = threshold;

	public void Update(string symbol, decimal price, decimal change)
	{
		if (Math.Abs(change) >= _threshold)
			$"  🚨 ALERT: {symbol} moved {change:+0.00;-0.00} (threshold: {_threshold})".Dump();
	}
}

public class PriceLogger : IStockObserver
{
	public void Update(string symbol, decimal price, decimal change)
	{
		$"  📝 Log: [{DateTime.Now:HH:mm:ss}] {symbol} = {price}, Δ{change:+0.00;-0.00}".Dump();
	}
}

// ──────────────────────────────────────────────
// Modern C# approach using events
// ──────────────────────────────────────────────
public class StockPriceChangedEventArgs : EventArgs
{
	public string Symbol { get; init; } = "";
	public decimal Price { get; init; }
	public decimal Change { get; init; }
}

public class ModernStockFeed
{
	public event EventHandler<StockPriceChangedEventArgs>? PriceChanged;

	private readonly Dictionary<string, decimal> _prices = new();

	public void UpdatePrice(string symbol, decimal newPrice)
	{
		_prices.TryGetValue(symbol, out var oldPrice);
		_prices[symbol] = newPrice;

		// Raise event – all subscribers notified
		PriceChanged?.Invoke(this, new StockPriceChangedEventArgs
		{
			Symbol = symbol,
			Price = newPrice,
			Change = newPrice - oldPrice
		});
	}
}
