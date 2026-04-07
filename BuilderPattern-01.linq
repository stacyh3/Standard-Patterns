<Query Kind="Program">
  <Namespace>System.Text</Namespace>
</Query>

// ============================================================================
// BUILDER PATTERN (Creational)
// ============================================================================
// Intent:  Separate the construction of a complex object from its representation
//          so the same construction process can create different representations.
//
// When to use:
//   - An object requires many optional parameters (avoids "telescoping constructors").
//   - The construction process must allow different representations.
//   - You want immutable objects built step by step.
//
// Key participants:
//   Builder          – abstract interface for creating parts of a product
//   ConcreteBuilder  – constructs and assembles parts of the product
//   Director         – constructs an object using the Builder interface
//   Product          – the complex object being built
//
// Modern C# note:
//   The fluent builder (method chaining) is the most common form today.
//   Records with `with` expressions and required/init properties also reduce
//   the need for builders, but builders still shine for complex object graphs.
// ============================================================================

void Main()
{
	"Builder Pattern – HTTP Request Builder Demo".Dump();
	"".Dump();

	// 1) Fluent builder – step-by-step construction
	var request = new HttpRequestBuilder()
		.SetMethod("POST")
		.SetUrl("https://api.example.com/orders")
		.AddHeader("Authorization", "Bearer abc123")
		.AddHeader("Content-Type", "application/json")
		.SetBody("{\"item\":\"Widget\",\"qty\":3}")
		.SetTimeout(TimeSpan.FromSeconds(30))
		.Build();

	"Custom-built request:".Dump();
	request.Dump();
	"".Dump();

	// 2) Director – pre-configured common requests
	var director = new RequestDirector();

	"Director-built health-check request:".Dump();
	director.BuildHealthCheck("https://api.example.com/health").Dump();
	"".Dump();

	"Director-built JSON POST request:".Dump();
	director.BuildJsonPost("https://api.example.com/users", "{\"name\":\"Alice\"}").Dump();
	"".Dump();

	// 3) Show that the same builder process creates different products
	"Builder reuse – minimal GET:".Dump();
	new HttpRequestBuilder()
		.SetUrl("https://api.example.com/items")
		.Build()
		.Dump();
}

// ──────────────────────────────────────────────
// Product – the complex object we're building
// ──────────────────────────────────────────────
public sealed class HttpRequest
{
	public string Method { get; init; } = "GET";
	public string Url { get; init; } = "";
	public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>();
	public string? Body { get; init; }
	public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(100);

	// Pretty display for LINQPad
	object ToDump() => new
	{
		Method,
		Url,
		Headers = string.Join("; ", Headers.Select(h => $"{h.Key}: {h.Value}")),
		Body = Body ?? "(none)",
		Timeout = Timeout.TotalSeconds + "s"
	};
}

// ──────────────────────────────────────────────
// Builder – fluent interface for step-by-step construction
// ──────────────────────────────────────────────
public sealed class HttpRequestBuilder
{
	private string _method = "GET";
	private string _url = "";
	private readonly Dictionary<string, string> _headers = new();
	private string? _body;
	private TimeSpan _timeout = TimeSpan.FromSeconds(100);

	public HttpRequestBuilder SetMethod(string method) { _method = method; return this; }
	public HttpRequestBuilder SetUrl(string url) { _url = url; return this; }
	public HttpRequestBuilder AddHeader(string key, string value) { _headers[key] = value; return this; }
	public HttpRequestBuilder SetBody(string body) { _body = body; return this; }
	public HttpRequestBuilder SetTimeout(TimeSpan timeout) { _timeout = timeout; return this; }

	public HttpRequest Build()
	{
		if (string.IsNullOrWhiteSpace(_url))
			throw new InvalidOperationException("URL is required.");

		return new HttpRequest
		{
			Method = _method,
			Url = _url,
			Headers = new Dictionary<string, string>(_headers),
			Body = _body,
			Timeout = _timeout
		};
	}
}

// ──────────────────────────────────────────────
// Director – encapsulates common build sequences
// ──────────────────────────────────────────────
public sealed class RequestDirector
{
	public HttpRequest BuildHealthCheck(string baseUrl)
	{
		return new HttpRequestBuilder()
			.SetMethod("GET")
			.SetUrl(baseUrl)
			.AddHeader("Accept", "application/json")
			.SetTimeout(TimeSpan.FromSeconds(5))
			.Build();
	}

	public HttpRequest BuildJsonPost(string url, string jsonBody)
	{
		return new HttpRequestBuilder()
			.SetMethod("POST")
			.SetUrl(url)
			.AddHeader("Content-Type", "application/json")
			.AddHeader("Accept", "application/json")
			.SetBody(jsonBody)
			.Build();
	}
}
