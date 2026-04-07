<Query Kind="Program">
</Query>

// ============================================================================
// ADAPTER PATTERN (Structural)
// ============================================================================
// Intent:  Convert the interface of a class into another interface that clients
//          expect. Adapter lets classes work together that couldn't otherwise
//          because of incompatible interfaces.
//
// When to use:
//   - You want to use an existing class, but its interface doesn't match yours.
//   - You're integrating a third-party library or legacy code.
//   - You want to create a reusable class that cooperates with unrelated classes.
//
// Key participants:
//   Target   – the interface the client expects
//   Adaptee  – the existing class with an incompatible interface
//   Adapter  – wraps the Adaptee and implements the Target interface
//   Client   – collaborates with objects conforming to the Target interface
//
// Two forms:
//   Object Adapter – uses composition (wraps the adaptee). Preferred.
//   Class Adapter  – uses multiple inheritance (not common in C#).
// ============================================================================

void Main()
{
	"Adapter Pattern – Payment Gateway Integration Demo".Dump();
	"".Dump();

	// Our system expects IPaymentProcessor, but we have legacy/third-party gateways
	var processors = new List<IPaymentProcessor>
	{
		new StripePaymentProcessor(),                     // native implementation
		new PayPalAdapter(new LegacyPayPalGateway()),     // adapted legacy system
		new SquareAdapter(new ThirdPartySquareApi())       // adapted third-party API
	};

	var order = new { OrderId = "ORD-42", Amount = 99.95m };
	order.Dump("Processing order");
	"".Dump();

	foreach (var processor in processors)
	{
		$"── {processor.ProviderName} ──".Dump();
		var result = processor.Charge(order.Amount, "USD", "tok_test123");
		result.Dump();
		"".Dump();
	}
}

// ──────────────────────────────────────────────
// Target – the interface OUR system expects
// ──────────────────────────────────────────────
public interface IPaymentProcessor
{
	string ProviderName { get; }
	PaymentResult Charge(decimal amount, string currency, string token);
}

public record PaymentResult(bool Success, string TransactionId, string Message);

// ──────────────────────────────────────────────
// Native implementation (already matches our interface)
// ──────────────────────────────────────────────
public class StripePaymentProcessor : IPaymentProcessor
{
	public string ProviderName => "Stripe";

	public PaymentResult Charge(decimal amount, string currency, string token)
		=> new(true, $"str_{Guid.NewGuid():N}"[..16], $"Charged {amount:C2} {currency}");
}

// ──────────────────────────────────────────────
// Adaptee #1 – Legacy PayPal gateway with incompatible interface
// ──────────────────────────────────────────────
public class LegacyPayPalGateway
{
	// Different method signature, different return type
	public Dictionary<string, object> MakePayment(double amountInCents, string currencyCode)
	{
		return new Dictionary<string, object>
		{
			["status"] = "COMPLETED",
			["id"] = $"PP-{Guid.NewGuid():N}"[..12],
			["amount_cents"] = amountInCents
		};
	}
}

// Adapter #1 – wraps LegacyPayPalGateway to conform to IPaymentProcessor
public class PayPalAdapter : IPaymentProcessor
{
	private readonly LegacyPayPalGateway _gateway;

	public PayPalAdapter(LegacyPayPalGateway gateway) => _gateway = gateway;

	public string ProviderName => "PayPal (adapted)";

	public PaymentResult Charge(decimal amount, string currency, string token)
	{
		// Convert our interface to the adaptee's expected format
		var cents = (double)(amount * 100);
		var result = _gateway.MakePayment(cents, currency);

		// Convert the adaptee's response back to our format
		var success = result["status"]?.ToString() == "COMPLETED";
		var txnId = result["id"]?.ToString() ?? "unknown";
		return new PaymentResult(success, txnId, $"PayPal charged {amount:C2}");
	}
}

// ──────────────────────────────────────────────
// Adaptee #2 – Third-party Square API with different model
// ──────────────────────────────────────────────
public class ThirdPartySquareApi
{
	public SquareResponse CreatePayment(SquareRequest request)
	{
		return new SquareResponse
		{
			PaymentId = $"sq_{Guid.NewGuid():N}"[..14],
			State = "APPROVED",
			AmountMoney = request.AmountCents
		};
	}
}

public class SquareRequest
{
	public long AmountCents { get; set; }
	public string CurrencyCode { get; set; } = "USD";
	public string Nonce { get; set; } = "";
}

public class SquareResponse
{
	public string PaymentId { get; set; } = "";
	public string State { get; set; } = "";
	public long AmountMoney { get; set; }
}

// Adapter #2 – wraps ThirdPartySquareApi
public class SquareAdapter : IPaymentProcessor
{
	private readonly ThirdPartySquareApi _api;

	public SquareAdapter(ThirdPartySquareApi api) => _api = api;

	public string ProviderName => "Square (adapted)";

	public PaymentResult Charge(decimal amount, string currency, string token)
	{
		var request = new SquareRequest
		{
			AmountCents = (long)(amount * 100),
			CurrencyCode = currency,
			Nonce = token
		};

		var response = _api.CreatePayment(request);
		return new PaymentResult(
			response.State == "APPROVED",
			response.PaymentId,
			$"Square charged {amount:C2}");
	}
}
