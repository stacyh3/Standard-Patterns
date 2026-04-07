<Query Kind="Program">
</Query>

// ============================================================================
// PROTOTYPE PATTERN (Creational)
// ============================================================================
// Intent:  Specify the kinds of objects to create using a prototypical instance,
//          and create new objects by copying (cloning) this prototype.
//
// When to use:
//   - Creating an object is expensive (DB call, complex setup) and you need
//     many similar instances with minor variations.
//   - You want to avoid the overhead of subclassing just to change init values.
//   - You need to produce objects at runtime whose exact types aren't known
//     at compile time.
//
// Key participants:
//   Prototype         – declares a Clone() method
//   ConcretePrototype – implements Clone()
//   Client            – creates new objects by asking a prototype to clone itself
//
// C# note:
//   - ICloneable exists in .NET but returns object (no generics).
//   - MemberwiseClone() gives a shallow copy. For deep copies, serialize or
//     manually copy reference-type fields.
//   - Records with `with` expressions are a modern lightweight alternative.
// ============================================================================

void Main()
{
	"Prototype Pattern – Game Unit Spawner Demo".Dump();
	"".Dump();

	// 1) Create prototypical units (these might be loaded from config/DB)
	var archerPrototype = new GameUnit
	{
		UnitType = "Archer",
		HitPoints = 80,
		Attack = 15,
		Defense = 5,
		Abilities = new List<string> { "RangedAttack", "Dodge" }
	};

	var knightPrototype = new GameUnit
	{
		UnitType = "Knight",
		HitPoints = 150,
		Attack = 20,
		Defense = 25,
		Abilities = new List<string> { "ShieldBash", "HeavyArmor" }
	};

	// 2) Register prototypes in a registry
	var registry = new UnitRegistry();
	registry.Register("archer", archerPrototype);
	registry.Register("knight", knightPrototype);

	"Registered prototypes:".Dump();
	registry.ListPrototypes().Dump();
	"".Dump();

	// 3) Spawn units by cloning prototypes (much cheaper than re-building)
	"Spawning units from prototypes:".Dump();

	var archer1 = registry.Spawn("archer");
	archer1.UnitId = "A-001";
	archer1.Dump("Archer 1");

	var archer2 = registry.Spawn("archer");
	archer2.UnitId = "A-002";
	archer2.HitPoints = 90; // buffed archer
	archer2.Abilities.Add("FireArrows"); // deep copy – doesn't affect prototype
	archer2.Dump("Archer 2 (buffed)");

	var knight1 = registry.Spawn("knight");
	knight1.UnitId = "K-001";
	knight1.Dump("Knight 1");

	"".Dump();
	"Original prototype unchanged (deep copy verified):".Dump();
	archerPrototype.Dump("Archer Prototype");
}

// ──────────────────────────────────────────────
// Prototype interface
// ──────────────────────────────────────────────
public interface IPrototype<T>
{
	T DeepClone();
}

// ──────────────────────────────────────────────
// Concrete prototype
// ──────────────────────────────────────────────
public class GameUnit : IPrototype<GameUnit>
{
	public string UnitId { get; set; } = Guid.NewGuid().ToString("N")[..8];
	public string UnitType { get; set; } = "";
	public int HitPoints { get; set; }
	public int Attack { get; set; }
	public int Defense { get; set; }
	public List<string> Abilities { get; set; } = new();

	// Deep clone – copies value types AND creates new list for reference types
	public GameUnit DeepClone()
	{
		var clone = (GameUnit)MemberwiseClone();        // shallow copy first
		clone.Abilities = new List<string>(Abilities);  // deep copy the list
		clone.UnitId = Guid.NewGuid().ToString("N")[..8]; // new identity
		return clone;
	}
}

// ──────────────────────────────────────────────
// Prototype Registry – catalog of pre-built prototypes
// ──────────────────────────────────────────────
public class UnitRegistry
{
	private readonly Dictionary<string, GameUnit> _prototypes = new(StringComparer.OrdinalIgnoreCase);

	public void Register(string key, GameUnit prototype)
		=> _prototypes[key] = prototype;

	public GameUnit Spawn(string key)
	{
		if (!_prototypes.TryGetValue(key, out var proto))
			throw new ArgumentException($"No prototype registered for '{key}'");

		return proto.DeepClone();
	}

	public IEnumerable<object> ListPrototypes()
		=> _prototypes.Select(p => new { Key = p.Key, Type = p.Value.UnitType, HP = p.Value.HitPoints });
}
