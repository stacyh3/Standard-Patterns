<Query Kind="Program">
</Query>

// ============================================================================
// PROXY PATTERN (Structural)
// ============================================================================
// Intent:  Provide a surrogate or placeholder for another object to control
//          access to it.
//
// When to use:
//   - Virtual Proxy:    Defer creation of expensive objects until needed (lazy loading).
//   - Protection Proxy: Control access based on permissions.
//   - Logging Proxy:    Log calls transparently.
//   - Caching Proxy:    Cache results to avoid repeated expensive operations.
//   - Remote Proxy:     Represent an object in a different address space.
//
// Key participants:
//   Subject      – common interface for RealSubject and Proxy
//   RealSubject  – the real object the proxy represents
//   Proxy        – maintains a reference to RealSubject; controls access
//
// Contrast with Decorator:
//   Decorator adds behavior; Proxy controls access.
//   Proxy often manages the lifecycle of the real subject.
// ============================================================================

void Main()
{
	"Proxy Pattern – Multiple Proxy Types Demo".Dump();
	"".Dump();

	// ── 1) Virtual Proxy (lazy loading) ──
	"── 1) Virtual Proxy: Lazy-loaded image ──".Dump();
	IImage image = new ImageProxy("photo_8k_ultra.jpg");
	"Image object created, but file NOT loaded yet...".Dump();
	image.Display();   // first call: loads and displays
	image.Display();   // second call: already loaded, just displays
	"".Dump();

	// ── 2) Protection Proxy (access control) ──
	"── 2) Protection Proxy: Access control ──".Dump();
	IDocument doc = new SecureDocumentProxy(
		new SensitiveDocument("Salary Report Q4", "Confidential salary data..."),
		currentUserRole: "viewer");

	doc.Read().Dump("Viewer reads");
	doc.Write("hacked content").Dump("Viewer tries to write");
	"".Dump();

	IDocument adminDoc = new SecureDocumentProxy(
		new SensitiveDocument("Salary Report Q4", "Confidential salary data..."),
		currentUserRole: "admin");
	adminDoc.Write("Updated salary figures").Dump("Admin writes");
	"".Dump();

	// ── 3) Caching Proxy ──
	"── 3) Caching Proxy: Avoid repeated expensive calls ──".Dump();
	IWeatherService weather = new CachingWeatherProxy(new RealWeatherService());
	weather.GetForecast("Seattle").Dump("Call 1");
	weather.GetForecast("Seattle").Dump("Call 2 (cached)");
	weather.GetForecast("Portland").Dump("Call 3 (new city)");
	weather.GetForecast("Seattle").Dump("Call 4 (still cached)");
}

// ══════════════════════════════════════════════
// Virtual Proxy Example
// ══════════════════════════════════════════════
public interface IImage
{
	void Display();
}

public class HighResImage : IImage
{
	private readonly string _filename;

	public HighResImage(string filename)
	{
		_filename = filename;
		// Simulate expensive loading
		$"  ⏳ Loading {_filename} from disk (expensive!)...".Dump();
		Thread.Sleep(100); // simulate delay
		$"  ✅ {_filename} loaded ({new Random().Next(5, 50)} MB)".Dump();
	}

	public void Display() => $"  🖼️ Displaying {_filename}".Dump();
}

// Virtual Proxy – defers creation until first use
public class ImageProxy : IImage
{
	private readonly string _filename;
	private HighResImage? _realImage;

	public ImageProxy(string filename) => _filename = filename;

	public void Display()
	{
		_realImage ??= new HighResImage(_filename);  // lazy init
		_realImage.Display();
	}
}

// ══════════════════════════════════════════════
// Protection Proxy Example
// ══════════════════════════════════════════════
public interface IDocument
{
	string Read();
	string Write(string content);
}

public class SensitiveDocument : IDocument
{
	public string Title { get; }
	private string _content;

	public SensitiveDocument(string title, string content)
	{
		Title = title;
		_content = content;
	}

	public string Read() => _content;

	public string Write(string content)
	{
		_content = content;
		return $"Document updated successfully.";
	}
}

// Protection Proxy – checks permissions before delegating
public class SecureDocumentProxy : IDocument
{
	private readonly SensitiveDocument _doc;
	private readonly string _role;

	public SecureDocumentProxy(SensitiveDocument doc, string currentUserRole)
	{
		_doc = doc;
		_role = currentUserRole;
	}

	public string Read() => _doc.Read();  // everyone can read

	public string Write(string content)
	{
		if (_role != "admin")
			return "⛔ ACCESS DENIED – only admins can write to this document.";

		return _doc.Write(content);
	}
}

// ══════════════════════════════════════════════
// Caching Proxy Example
// ══════════════════════════════════════════════
public interface IWeatherService
{
	string GetForecast(string city);
}

public class RealWeatherService : IWeatherService
{
	public string GetForecast(string city)
	{
		$"  🌐 Calling external weather API for {city}...".Dump();
		Thread.Sleep(50); // simulate network call
		var temps = new[] { "72°F Sunny", "65°F Cloudy", "58°F Rainy", "80°F Clear" };
		return temps[new Random().Next(temps.Length)];
	}
}

// Caching Proxy – stores results to avoid repeated API calls
public class CachingWeatherProxy : IWeatherService
{
	private readonly IWeatherService _real;
	private readonly Dictionary<string, string> _cache = new(StringComparer.OrdinalIgnoreCase);

	public CachingWeatherProxy(IWeatherService real) => _real = real;

	public string GetForecast(string city)
	{
		if (_cache.TryGetValue(city, out var cached))
		{
			$"  📦 Cache HIT for {city}".Dump();
			return cached;
		}

		$"  📦 Cache MISS for {city}".Dump();
		var result = _real.GetForecast(city);
		_cache[city] = result;
		return result;
	}
}
