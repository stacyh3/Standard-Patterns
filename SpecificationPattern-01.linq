<Query Kind="Program">
  <NuGetReference Version="8.0.1">Microsoft.Extensions.DependencyInjection</NuGetReference>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
</Query>

// ============================================================================
// SPECIFICATION PATTERN (Modern Behavioral / DDD)
// ============================================================================
// Intent:  Encapsulate business rules as first-class objects that can be
//          combined using boolean logic (AND, OR, NOT). Each specification
//          answers one question: "Does this candidate satisfy the rule?"
//
// When to use:
//   - Business rules are scattered across services and are hard to reuse.
//   - You need to combine, compose, or chain filtering criteria.
//   - You want rules to be unit-testable in isolation.
//   - You need dynamic query building (e.g., user-configurable filters).
//
// Key participants:
//   ISpecification<T>       – declares IsSatisfiedBy(T candidate)
//   ConcreteSpecification   – implements one business rule
//   CompositeSpecification  – AND, OR, NOT combinators
//
// Often used with:
//   - Repository pattern (pass specifications as query criteria)
//   - CQRS read-side queries
//   - Validation pipelines
//
// DDD origin: Eric Evans & Martin Fowler, "Specifications" (2005)
// ============================================================================

void Main()
{
	"Specification Pattern – Product Filter Demo".Dump();
	"".Dump();

	var products = new List<Product>
	{
		new("Laptop", "Electronics", 999.99m, 4.5, true),
		new("Budget Laptop", "Electronics", 399.99m, 3.8, true),
		new("Gaming Mouse", "Electronics", 59.99m, 4.7, true),
		new("Desk Lamp", "Home", 29.99m, 4.2, false),
		new("Standing Desk", "Furniture", 549.99m, 4.9, true),
		new("Office Chair", "Furniture", 329.99m, 4.1, true),
		new("Notebook", "Office", 5.99m, 3.5, true),
		new("Broken Widget", "Electronics", 9.99m, 1.2, false),
	};

	products.Dump("All products");
	"".Dump();

	// ── Individual specifications (single responsibility) ──
	var electronics = new CategorySpec("Electronics");
	var affordable = new MaxPriceSpec(100m);
	var highRated = new MinRatingSpec(4.0);
	var inStock = new InStockSpec();

	"── Electronics ──".Dump();
	products.Where(p => electronics.IsSatisfiedBy(p)).Dump();

	"── Affordable (under $100) ──".Dump();
	products.Where(p => affordable.IsSatisfiedBy(p)).Dump();

	// ── Composed specifications (boolean combinators) ──
	"── Electronics AND In Stock AND High Rated ──".Dump();
	var premiumElectronics = electronics.And(inStock).And(highRated);
	products.Where(p => premiumElectronics.IsSatisfiedBy(p)).Dump();

	"── Affordable Electronics OR High-Rated Furniture ──".Dump();
	var furniture = new CategorySpec("Furniture");
	var bargainOrPremium = electronics.And(affordable).Or(furniture.And(highRated));
	products.Where(p => bargainOrPremium.IsSatisfiedBy(p)).Dump();

	"── NOT in stock ──".Dump();
	var outOfStock = inStock.Not();
	products.Where(p => outOfStock.IsSatisfiedBy(p)).Dump();
	"".Dump();

	// ── Use with a repository (DI integration) ──
	"── Repository integration ──".Dump();
	var services = new ServiceCollection();
	services.AddSingleton<IProductRepository>(new InMemoryProductRepository(products));
	services.AddTransient<ProductSearchService>();

	using var provider = services.BuildServiceProvider();
	var search = provider.GetRequiredService<ProductSearchService>();

	search.FindDeals().Dump("FindDeals: In stock, under $100, rated ≥ 4.0");
}

// ──────────────────────────────────────────────
// Specification interface
// ──────────────────────────────────────────────
public interface ISpecification<T>
{
	bool IsSatisfiedBy(T candidate);
}

// ──────────────────────────────────────────────
// Extension methods for composing specifications
// ──────────────────────────────────────────────
public static class SpecificationExtensions
{
	public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
		=> new AndSpecification<T>(left, right);

	public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
		=> new OrSpecification<T>(left, right);

	public static ISpecification<T> Not<T>(this ISpecification<T> spec)
		=> new NotSpecification<T>(spec);
}

// ──────────────────────────────────────────────
// Composite specifications (AND, OR, NOT)
// ──────────────────────────────────────────────
public class AndSpecification<T> : ISpecification<T>
{
	private readonly ISpecification<T> _left, _right;
	public AndSpecification(ISpecification<T> left, ISpecification<T> right)
	{ _left = left; _right = right; }
	public bool IsSatisfiedBy(T c) => _left.IsSatisfiedBy(c) && _right.IsSatisfiedBy(c);
}

public class OrSpecification<T> : ISpecification<T>
{
	private readonly ISpecification<T> _left, _right;
	public OrSpecification(ISpecification<T> left, ISpecification<T> right)
	{ _left = left; _right = right; }
	public bool IsSatisfiedBy(T c) => _left.IsSatisfiedBy(c) || _right.IsSatisfiedBy(c);
}

public class NotSpecification<T> : ISpecification<T>
{
	private readonly ISpecification<T> _inner;
	public NotSpecification(ISpecification<T> inner) => _inner = inner;
	public bool IsSatisfiedBy(T c) => !_inner.IsSatisfiedBy(c);
}

// ──────────────────────────────────────────────
// Domain model
// ──────────────────────────────────────────────
public record Product(string Name, string Category, decimal Price, double Rating, bool InStock);

// ──────────────────────────────────────────────
// Concrete specifications – each encapsulates ONE rule
// ──────────────────────────────────────────────
public class CategorySpec : ISpecification<Product>
{
	private readonly string _category;
	public CategorySpec(string category) => _category = category;
	public bool IsSatisfiedBy(Product p) => p.Category.Equals(_category, StringComparison.OrdinalIgnoreCase);
}

public class MaxPriceSpec : ISpecification<Product>
{
	private readonly decimal _max;
	public MaxPriceSpec(decimal max) => _max = max;
	public bool IsSatisfiedBy(Product p) => p.Price <= _max;
}

public class MinRatingSpec : ISpecification<Product>
{
	private readonly double _min;
	public MinRatingSpec(double min) => _min = min;
	public bool IsSatisfiedBy(Product p) => p.Rating >= _min;
}

public class InStockSpec : ISpecification<Product>
{
	public bool IsSatisfiedBy(Product p) => p.InStock;
}

// ──────────────────────────────────────────────
// Repository + Service (showing integration)
// ──────────────────────────────────────────────
public interface IProductRepository
{
	IEnumerable<Product> Find(ISpecification<Product> spec);
}

public class InMemoryProductRepository : IProductRepository
{
	private readonly List<Product> _products;
	public InMemoryProductRepository(List<Product> products) => _products = products;

	public IEnumerable<Product> Find(ISpecification<Product> spec)
		=> _products.Where(p => spec.IsSatisfiedBy(p));
}

public class ProductSearchService
{
	private readonly IProductRepository _repo;
	public ProductSearchService(IProductRepository repo) => _repo = repo;

	public IEnumerable<Product> FindDeals()
	{
		var spec = new InStockSpec()
			.And(new MaxPriceSpec(100m))
			.And(new MinRatingSpec(4.0));

		return _repo.Find(spec);
	}
}
