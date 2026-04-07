<Query Kind="Program">
  <NuGetReference Version="8.0.1">Microsoft.Extensions.DependencyInjection</NuGetReference>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
</Query>

// ============================================================================
// REPOSITORY PATTERN (Modern / Enterprise)
// ============================================================================
// Intent:  Mediate between the domain and data mapping layers using a
//          collection-like interface for accessing domain objects.
//          Abstracts the data store so business logic doesn't depend on
//          specific database technology.
//
// When to use:
//   - You want to isolate business logic from data access concerns.
//   - You need to unit test business logic without a real database.
//   - You want to swap data stores (SQL → NoSQL, API → file) without
//     changing business code.
//   - You want a single place for query logic (DRY principle).
//
// Key participants:
//   IRepository<T>     – defines the collection-like interface
//   ConcreteRepository  – implements data access (EF Core, Dapper, API, etc.)
//   Entity/Model        – the domain objects being persisted
//   Service/UseCase     – consumes the repository (depends on abstraction)
//
// Often combined with:
//   - Unit of Work pattern (transaction management)
//   - Specification pattern (reusable query criteria)
//   - CQRS (separate read/write repositories)
//
// ⚠️  Note: Some argue against Repository over EF Core (DbContext is already
//   a repository + unit of work). Use when you need genuine data store
//   abstraction or when testing is a priority.
// ============================================================================

void Main()
{
	"Repository Pattern – Product Catalog Demo".Dump();
	"".Dump();

	// 1) Wire up DI with an in-memory repository (swap to SQL/API easily)
	var services = new ServiceCollection();
	services.AddSingleton<IProductRepository, InMemoryProductRepository>();
	services.AddTransient<ProductService>();

	using var provider = services.BuildServiceProvider();
	var productService = provider.GetRequiredService<ProductService>();

	// 2) Seed some data
	productService.CreateProduct("Laptop", "Electronics", 999.99m);
	productService.CreateProduct("Keyboard", "Electronics", 79.99m);
	productService.CreateProduct("Standing Desk", "Furniture", 549.99m);
	productService.CreateProduct("Monitor", "Electronics", 399.99m);
	productService.CreateProduct("Office Chair", "Furniture", 329.99m);

	// 3) Query through the repository
	"── All products ──".Dump();
	productService.GetAll().Dump();
	"".Dump();

	"── Electronics only ──".Dump();
	productService.GetByCategory("Electronics").Dump();
	"".Dump();

	"── Products under $400 ──".Dump();
	productService.GetAffordable(400m).Dump();
	"".Dump();

	// 4) Update and delete
	"── Update price ──".Dump();
	productService.UpdatePrice("Laptop", 899.99m);
	productService.GetByName("Laptop")?.Dump("Updated laptop");
	"".Dump();

	"── Delete a product ──".Dump();
	productService.Delete("Standing Desk");
	$"Products remaining: {productService.GetAll().Count()}".Dump();
}

// ──────────────────────────────────────────────
// Domain Entity
// ──────────────────────────────────────────────
public class Product
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string Name { get; set; } = "";
	public string Category { get; set; } = "";
	public decimal Price { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ──────────────────────────────────────────────
// Repository interface – abstracts the data store
// ──────────────────────────────────────────────
public interface IProductRepository
{
	IEnumerable<Product> GetAll();
	Product? GetById(Guid id);
	Product? GetByName(string name);
	IEnumerable<Product> Find(Func<Product, bool> predicate);
	void Add(Product product);
	void Update(Product product);
	void Delete(Guid id);
}

// ──────────────────────────────────────────────
// Concrete Repository – in-memory implementation
// In production: swap with EF Core, Dapper, CosmosDB, etc.
// The SERVICE code doesn't change at all.
// ──────────────────────────────────────────────
public class InMemoryProductRepository : IProductRepository
{
	private readonly Dictionary<Guid, Product> _store = new();

	public IEnumerable<Product> GetAll() => _store.Values.ToList();
	public Product? GetById(Guid id) => _store.GetValueOrDefault(id);

	public Product? GetByName(string name)
		=> _store.Values.FirstOrDefault(p =>
			p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

	public IEnumerable<Product> Find(Func<Product, bool> predicate)
		=> _store.Values.Where(predicate).ToList();

	public void Add(Product product) => _store[product.Id] = product;

	public void Update(Product product)
	{
		if (!_store.ContainsKey(product.Id))
			throw new KeyNotFoundException($"Product {product.Id} not found.");
		_store[product.Id] = product;
	}

	public void Delete(Guid id) => _store.Remove(id);
}

// ──────────────────────────────────────────────
// Service layer – depends on IProductRepository (not concrete impl)
// ──────────────────────────────────────────────
public class ProductService
{
	private readonly IProductRepository _repo;

	public ProductService(IProductRepository repo) => _repo = repo;

	public void CreateProduct(string name, string category, decimal price)
	{
		_repo.Add(new Product { Name = name, Category = category, Price = price });
	}

	public IEnumerable<Product> GetAll() => _repo.GetAll();

	public Product? GetByName(string name) => _repo.GetByName(name);

	public IEnumerable<Product> GetByCategory(string category)
		=> _repo.Find(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

	public IEnumerable<Product> GetAffordable(decimal maxPrice)
		=> _repo.Find(p => p.Price <= maxPrice);

	public void UpdatePrice(string name, decimal newPrice)
	{
		var product = _repo.GetByName(name);
		if (product == null) throw new ArgumentException($"Product '{name}' not found.");
		product.Price = newPrice;
		_repo.Update(product);
	}

	public void Delete(string name)
	{
		var product = _repo.GetByName(name);
		if (product == null) throw new ArgumentException($"Product '{name}' not found.");
		_repo.Delete(product.Id);
	}
}
