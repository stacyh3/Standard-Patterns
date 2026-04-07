<Query Kind="Program">
</Query>

// ============================================================================
// STATE PATTERN (Behavioral)
// ============================================================================
// Intent:  Allow an object to alter its behavior when its internal state
//          changes. The object will appear to change its class.
//
// When to use:
//   - An object's behavior depends on its state and must change at runtime.
//   - Operations have large conditional statements that depend on state.
//   - You want to avoid massive switch/if-else blocks on state.
//
// Key participants:
//   Context        – maintains the current state; delegates behavior to it
//   State          – defines an interface for state-specific behavior
//   ConcreteState  – implements behavior for a particular state
//
// Contrast with Strategy:
//   Strategy: client CHOOSES the algorithm externally.
//   State: the object transitions between states internally.
//
// Real-world examples:
//   - TCP connection states (Closed → Listen → Established → Closed)
//   - Order lifecycle (Created → Paid → Shipped → Delivered)
//   - Vending machines, media players, workflow engines
// ============================================================================

void Main()
{
	"State Pattern – Order Lifecycle Demo".Dump();
	"".Dump();

	var order = new Order("ORD-2025-001");

	// Each action's behavior depends on the current state
	order.ShowStatus();
	"".Dump();

	"── Pay for the order ──".Dump();
	order.Pay();
	order.ShowStatus();
	"".Dump();

	"── Try to pay again (invalid in Paid state) ──".Dump();
	order.Pay();
	"".Dump();

	"── Ship the order ──".Dump();
	order.Ship();
	order.ShowStatus();
	"".Dump();

	"── Deliver the order ──".Dump();
	order.Deliver();
	order.ShowStatus();
	"".Dump();

	"── Try to ship a delivered order (invalid) ──".Dump();
	order.Ship();
	"".Dump();

	// Demonstrate cancellation from an early state
	"── New order: cancel before shipping ──".Dump();
	var order2 = new Order("ORD-2025-002");
	order2.Pay();
	order2.Cancel();
	order2.ShowStatus();
	"".Dump();

	"── Try to ship a cancelled order ──".Dump();
	order2.Ship();
}

// ──────────────────────────────────────────────
// State interface – declares all state-dependent operations
// ──────────────────────────────────────────────
public interface IOrderState
{
	string Name { get; }
	void Pay(Order order);
	void Ship(Order order);
	void Deliver(Order order);
	void Cancel(Order order);
}

// ──────────────────────────────────────────────
// Context – delegates behavior to current State object
// ──────────────────────────────────────────────
public class Order
{
	public string OrderId { get; }
	public IOrderState State { get; set; }

	public Order(string orderId)
	{
		OrderId = orderId;
		State = new CreatedState();   // initial state
		$"  Order {OrderId} created.".Dump();
	}

	// These methods delegate to the current state
	public void Pay() => State.Pay(this);
	public void Ship() => State.Ship(this);
	public void Deliver() => State.Deliver(this);
	public void Cancel() => State.Cancel(this);

	public void ShowStatus()
		=> new { OrderId, CurrentState = State.Name }.Dump("Order Status");
}

// ──────────────────────────────────────────────
// Concrete States – each handles transitions differently
// ──────────────────────────────────────────────
public class CreatedState : IOrderState
{
	public string Name => "Created";

	public void Pay(Order order)
	{
		$"  ✅ Payment accepted for {order.OrderId}".Dump();
		order.State = new PaidState();    // transition
	}

	public void Ship(Order order)
		=> $"  ❌ Cannot ship – order not paid yet.".Dump();

	public void Deliver(Order order)
		=> $"  ❌ Cannot deliver – order not shipped yet.".Dump();

	public void Cancel(Order order)
	{
		$"  🚫 Order {order.OrderId} cancelled (before payment).".Dump();
		order.State = new CancelledState();
	}
}

public class PaidState : IOrderState
{
	public string Name => "Paid";

	public void Pay(Order order)
		=> $"  ❌ Already paid.".Dump();

	public void Ship(Order order)
	{
		$"  📦 Order {order.OrderId} shipped!".Dump();
		order.State = new ShippedState();
	}

	public void Deliver(Order order)
		=> $"  ❌ Cannot deliver – order not shipped yet.".Dump();

	public void Cancel(Order order)
	{
		$"  🚫 Order {order.OrderId} cancelled. Refund initiated.".Dump();
		order.State = new CancelledState();
	}
}

public class ShippedState : IOrderState
{
	public string Name => "Shipped";

	public void Pay(Order order)
		=> $"  ❌ Already paid.".Dump();

	public void Ship(Order order)
		=> $"  ❌ Already shipped.".Dump();

	public void Deliver(Order order)
	{
		$"  🎉 Order {order.OrderId} delivered successfully!".Dump();
		order.State = new DeliveredState();
	}

	public void Cancel(Order order)
		=> $"  ❌ Cannot cancel – order is already in transit.".Dump();
}

public class DeliveredState : IOrderState
{
	public string Name => "Delivered";

	public void Pay(Order order) => $"  ❌ Order complete.".Dump();
	public void Ship(Order order) => $"  ❌ Order already delivered.".Dump();
	public void Deliver(Order order) => $"  ❌ Order already delivered.".Dump();
	public void Cancel(Order order) => $"  ❌ Cannot cancel a delivered order. Use return process.".Dump();
}

public class CancelledState : IOrderState
{
	public string Name => "Cancelled";

	public void Pay(Order order) => $"  ❌ Order is cancelled.".Dump();
	public void Ship(Order order) => $"  ❌ Order is cancelled.".Dump();
	public void Deliver(Order order) => $"  ❌ Order is cancelled.".Dump();
	public void Cancel(Order order) => $"  ❌ Order is already cancelled.".Dump();
}
