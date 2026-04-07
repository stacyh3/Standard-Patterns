<Query Kind="Program">
</Query>

// ============================================================================
// FLYWEIGHT PATTERN (Structural)
// ============================================================================
// Intent:  Use sharing to support large numbers of fine-grained objects
//          efficiently by separating intrinsic (shared) state from extrinsic
//          (context-specific) state.
//
// When to use:
//   - An application uses a large number of objects that are mostly identical.
//   - Storage costs are high because of the sheer number of objects.
//   - Most object state can be made extrinsic (passed in from outside).
//   - Many groups of objects can be replaced by relatively few shared objects.
//
// Key participants:
//   Flyweight         – declares an interface that accepts extrinsic state
//   ConcreteFlyweight – stores intrinsic (shared) state
//   FlyweightFactory  – creates and manages flyweight objects; ensures sharing
//   Client            – maintains extrinsic state and passes it to flyweights
//
// Real-world examples:
//   - String interning in .NET (string.Intern)
//   - Character rendering in text editors (glyph per character type)
//   - Game tiles, particles, or bullets
// ============================================================================

void Main()
{
	"Flyweight Pattern – Forest Renderer Demo".Dump();
	"Thousands of trees, only a few shared tree-type objects".Dump();
	"".Dump();

	var forest = new Forest();

	// Plant 10,000 trees using only 4 tree types
	var random = new Random(42);
	var treeTypes = new[] { "Oak", "Pine", "Birch", "Maple" };

	for (int i = 0; i < 10_000; i++)
	{
		var type = treeTypes[random.Next(treeTypes.Length)];
		var x = random.Next(0, 1920);
		var y = random.Next(0, 1080);
		forest.PlantTree(x, y, type);
	}

	"── Forest statistics ──".Dump();
	new
	{
		TotalTrees = forest.TreeCount,
		UniqueTreeTypeObjects = TreeTypeFactory.CreatedCount,
		MemorySaved = $"Instead of 10,000 full objects, we share {TreeTypeFactory.CreatedCount} flyweights"
	}.Dump();
	"".Dump();

	// Render a sample – extrinsic state (x, y) passed to shared flyweight
	"── Rendering sample of 5 trees ──".Dump();
	forest.RenderSample(5);
	"".Dump();

	// Show the cached flyweights
	"── Flyweight cache contents ──".Dump();
	TreeTypeFactory.DumpCache();
}

// ──────────────────────────────────────────────
// Flyweight – shared intrinsic state (texture, color, mesh data)
// ──────────────────────────────────────────────
public class TreeType
{
	public string Name { get; }
	public string Color { get; }
	public string Texture { get; }  // In reality, this would be a large bitmap

	public TreeType(string name, string color, string texture)
	{
		Name = name;
		Color = color;
		Texture = texture;
	}

	// Accepts extrinsic state (position) – not stored in the flyweight
	public void Render(int x, int y)
	{
		new { Type = Name, Color, X = x, Y = y }.Dump();
	}
}

// ──────────────────────────────────────────────
// Flyweight Factory – ensures sharing
// ──────────────────────────────────────────────
public static class TreeTypeFactory
{
	private static readonly Dictionary<string, TreeType> _cache = new();
	public static int CreatedCount => _cache.Count;

	public static TreeType GetTreeType(string name)
	{
		if (!_cache.TryGetValue(name, out var treeType))
		{
			// Only created ONCE per type, then reused for all instances
			treeType = name switch
			{
				"Oak" => new TreeType("Oak", "DarkGreen", "oak_bark_4k.png"),
				"Pine" => new TreeType("Pine", "ForestGreen", "pine_needles_4k.png"),
				"Birch" => new TreeType("Birch", "LightGreen", "birch_white_4k.png"),
				"Maple" => new TreeType("Maple", "OrangeRed", "maple_leaf_4k.png"),
				_ => new TreeType(name, "Green", "generic_tree_4k.png")
			};
			_cache[name] = treeType;
		}
		return treeType;
	}

	public static void DumpCache()
	{
		_cache.Select(kv => new
		{
			Key = kv.Key,
			Name = kv.Value.Name,
			Color = kv.Value.Color,
			Texture = kv.Value.Texture
		}).Dump();
	}
}

// ──────────────────────────────────────────────
// Context – stores extrinsic state + reference to flyweight
// ──────────────────────────────────────────────
public class Tree
{
	public int X { get; }
	public int Y { get; }
	public TreeType Type { get; }  // shared flyweight reference

	public Tree(int x, int y, TreeType type)
	{
		X = x;
		Y = y;
		Type = type;
	}
}

// ──────────────────────────────────────────────
// Client – manages extrinsic state, uses factory
// ──────────────────────────────────────────────
public class Forest
{
	private readonly List<Tree> _trees = new();

	public int TreeCount => _trees.Count;

	public void PlantTree(int x, int y, string typeName)
	{
		var type = TreeTypeFactory.GetTreeType(typeName);  // shared flyweight
		_trees.Add(new Tree(x, y, type));
	}

	public void RenderSample(int count)
	{
		foreach (var tree in _trees.Take(count))
		{
			tree.Type.Render(tree.X, tree.Y);  // extrinsic state passed in
		}
	}
}
