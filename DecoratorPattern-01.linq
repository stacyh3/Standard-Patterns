<Query Kind="Program">
</Query>

// ============================================================================
// DECORATOR PATTERN (Structural)
// ============================================================================
// Intent:  Attach additional responsibilities to an object dynamically.
//          Decorators provide a flexible alternative to subclassing for
//          extending functionality.
//
// When to use:
//   - You want to add behavior to individual objects without affecting others.
//   - Extension by subclassing is impractical (too many combinations).
//   - You want to compose behaviors by stacking wrappers.
//
// Key participants:
//   Component         – the interface for objects that can have responsibilities added
//   ConcreteComponent – the original object being wrapped
//   Decorator         – wraps a Component and delegates to it
//   ConcreteDecorator – adds responsibilities before/after delegating
//
// Real-world examples:
//   - .NET Streams: BufferedStream(GZipStream(FileStream))
//   - ASP.NET middleware pipeline
//   - Logging, caching, retry, and auth wrappers
//
// Key insight: Decorators implement the SAME interface as the component,
//   so they can be nested/stacked in any order.
// ============================================================================

void Main()
{
	"Decorator Pattern – Data Stream Processing Demo".Dump();
	"".Dump();

	// 1) Base component – plain text stream
	IDataStream baseStream = new PlainDataStream();

	"── Base stream (no decoration) ──".Dump();
	var plainResult = baseStream.Write("Hello, Decorator Pattern!");
	plainResult.Dump();
	"".Dump();

	// 2) Single decorator – add compression
	IDataStream compressed = new CompressionDecorator(baseStream);
	"── With compression ──".Dump();
	compressed.Write("Hello, Decorator Pattern!").Dump();
	"".Dump();

	// 3) Stack decorators – compression + encryption
	IDataStream compressedAndEncrypted =
		new EncryptionDecorator(
			new CompressionDecorator(baseStream));
	"── With compression + encryption ──".Dump();
	compressedAndEncrypted.Write("Hello, Decorator Pattern!").Dump();
	"".Dump();

	// 4) Full stack – logging + compression + encryption
	IDataStream fullPipeline =
		new LoggingDecorator(
			new EncryptionDecorator(
				new CompressionDecorator(baseStream)));
	"── Full pipeline: logging → encryption → compression → base ──".Dump();
	fullPipeline.Write("Hello, Decorator Pattern!").Dump();
	"".Dump();

	// 5) Different order – decorators can be composed in any arrangement
	IDataStream altPipeline =
		new LoggingDecorator(
			new CompressionDecorator(
				new EncryptionDecorator(baseStream)));
	"── Alt pipeline: logging → compression → encryption → base ──".Dump();
	altPipeline.Write("Hello, Decorator Pattern!").Dump();
}

// ──────────────────────────────────────────────
// Component interface
// ──────────────────────────────────────────────
public interface IDataStream
{
	StreamResult Write(string data);
}

public record StreamResult(string Data, List<string> ProcessingSteps);

// ──────────────────────────────────────────────
// Concrete Component – the base object
// ──────────────────────────────────────────────
public class PlainDataStream : IDataStream
{
	public StreamResult Write(string data)
	{
		return new StreamResult(data, new List<string> { "PlainStream: stored raw data" });
	}
}

// ──────────────────────────────────────────────
// Base Decorator – wraps a Component, delegates by default
// ──────────────────────────────────────────────
public abstract class DataStreamDecorator : IDataStream
{
	protected readonly IDataStream _inner;

	protected DataStreamDecorator(IDataStream inner) => _inner = inner;

	public virtual StreamResult Write(string data) => _inner.Write(data);
}

// ──────────────────────────────────────────────
// Concrete Decorators – each adds one responsibility
// ──────────────────────────────────────────────
public class CompressionDecorator : DataStreamDecorator
{
	public CompressionDecorator(IDataStream inner) : base(inner) { }

	public override StreamResult Write(string data)
	{
		// Simulate compression (just shorten the data for demo)
		var compressed = Convert.ToBase64String(
			System.Text.Encoding.UTF8.GetBytes(data))[..Math.Min(20, data.Length)] + "...";

		var result = _inner.Write(compressed);
		result.ProcessingSteps.Add($"Compression: {data.Length} chars → {compressed.Length} chars");
		return result;
	}
}

public class EncryptionDecorator : DataStreamDecorator
{
	public EncryptionDecorator(IDataStream inner) : base(inner) { }

	public override StreamResult Write(string data)
	{
		// Simulate encryption (reverse + encode for demo)
		var encrypted = "ENC[" + new string(data.Reverse().ToArray()) + "]";

		var result = _inner.Write(encrypted);
		result.ProcessingSteps.Add("Encryption: applied AES-256 (simulated)");
		return result;
	}
}

public class LoggingDecorator : DataStreamDecorator
{
	public LoggingDecorator(IDataStream inner) : base(inner) { }

	public override StreamResult Write(string data)
	{
		var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
		$"  [{timestamp}] LOG: Writing {data.Length} chars".Dump();

		var result = _inner.Write(data);
		result.ProcessingSteps.Add($"Logging: recorded at {timestamp}");
		return result;
	}
}
