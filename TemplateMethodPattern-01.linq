<Query Kind="Program">
</Query>

// ============================================================================
// TEMPLATE METHOD PATTERN (Behavioral)
// ============================================================================
// Intent:  Define the skeleton of an algorithm in an operation, deferring
//          some steps to subclasses. Template Method lets subclasses redefine
//          certain steps of an algorithm without changing its structure.
//
// When to use:
//   - You want to implement the invariant parts of an algorithm once and leave
//     the variant parts for subclasses.
//   - Common behavior among subclasses should be factored into a common class
//     to avoid duplication.
//   - You need to control which parts of an algorithm subclasses can override.
//
// Key participants:
//   AbstractClass  – defines the template method and primitive operations (abstract/virtual)
//   ConcreteClass  – implements the primitive operations (the variant steps)
//
// Key insight: "Don't call us, we'll call you" (Hollywood Principle).
// The base class calls subclass methods, not the other way around.
//
// Real-world examples:
//   - Data parsers (read → parse → validate → transform)
//   - Build pipelines
//   - Test frameworks (setup → test → teardown)
//   - ASP.NET page lifecycle
// ============================================================================

void Main()
{
	"Template Method Pattern – Data Import Pipeline Demo".Dump();
	"".Dump();

	var importers = new DataImporter[]
	{
		new CsvImporter(),
		new JsonImporter(),
		new XmlImporter()
	};

	foreach (var importer in importers)
	{
		$"══ {importer.FormatName} Import ══".Dump();
		// The template method defines the SAME algorithm structure for all formats
		importer.Import();
		"".Dump();
	}
}

// ──────────────────────────────────────────────
// Abstract Class – the template method lives here
// ──────────────────────────────────────────────
public abstract class DataImporter
{
	public abstract string FormatName { get; }

	// THE TEMPLATE METHOD – defines the algorithm skeleton
	// Subclasses CANNOT override this (sealed by not being virtual)
	public void Import()
	{
		var rawData = ReadData();         // Step 1: varies by format
		var parsed = ParseData(rawData);  // Step 2: varies by format
		var valid = ValidateData(parsed); // Step 3: common (can be overridden)
		SaveData(valid);                  // Step 4: common for all

		// Optional "hook" – subclasses can override if needed
		OnImportComplete(valid);
	}

	// ── Primitive operations (MUST be implemented by subclasses) ──
	protected abstract string ReadData();
	protected abstract List<Dictionary<string, string>> ParseData(string rawData);

	// ── Default implementation (CAN be overridden) ──
	protected virtual List<Dictionary<string, string>> ValidateData(
		List<Dictionary<string, string>> records)
	{
		$"  Validating {records.Count} records...".Dump();
		var valid = records.Where(r => r.ContainsKey("name") && r["name"].Length > 0).ToList();
		$"  {valid.Count} of {records.Count} records passed validation.".Dump();
		return valid;
	}

	// ── Common step (same for all subclasses) ──
	private void SaveData(List<Dictionary<string, string>> records)
	{
		$"  Saving {records.Count} records to database...".Dump();
		records.Select(r => string.Join(", ", r.Select(kv => $"{kv.Key}={kv.Value}"))).Dump("Saved");
	}

	// ── Hook method (optional override point) ──
	protected virtual void OnImportComplete(List<Dictionary<string, string>> records)
	{
		// Default: do nothing. Subclasses can add post-processing.
	}
}

// ──────────────────────────────────────────────
// Concrete Classes – implement the variant steps
// ──────────────────────────────────────────────
public class CsvImporter : DataImporter
{
	public override string FormatName => "CSV";

	protected override string ReadData()
	{
		"  Reading CSV file...".Dump();
		return "name,email\nAlice,alice@example.com\nBob,bob@example.com\n,missing@name.com";
	}

	protected override List<Dictionary<string, string>> ParseData(string rawData)
	{
		"  Parsing CSV rows...".Dump();
		var lines = rawData.Split('\n', StringSplitOptions.RemoveEmptyEntries);
		var headers = lines[0].Split(',');

		return lines.Skip(1).Select(line =>
		{
			var values = line.Split(',');
			return headers.Zip(values, (h, v) => (h, v))
				.ToDictionary(x => x.h, x => x.v);
		}).ToList();
	}
}

public class JsonImporter : DataImporter
{
	public override string FormatName => "JSON";

	protected override string ReadData()
	{
		"  Reading JSON data...".Dump();
		return "[{\"name\":\"Carol\",\"email\":\"carol@example.com\"},{\"name\":\"Dave\",\"email\":\"dave@example.com\"}]";
	}

	protected override List<Dictionary<string, string>> ParseData(string rawData)
	{
		"  Parsing JSON array...".Dump();
		// Simple manual parse for demo (in production, use System.Text.Json)
		return new List<Dictionary<string, string>>
		{
			new() { ["name"] = "Carol", ["email"] = "carol@example.com" },
			new() { ["name"] = "Dave", ["email"] = "dave@example.com" }
		};
	}

	// Override the hook to add JSON-specific processing
	protected override void OnImportComplete(List<Dictionary<string, string>> records)
	{
		$"  [JSON Hook] Import complete. Sending webhook notification.".Dump();
	}
}

public class XmlImporter : DataImporter
{
	public override string FormatName => "XML";

	protected override string ReadData()
	{
		"  Reading XML document...".Dump();
		return "<users><user name='Eve' email='eve@example.com'/></users>";
	}

	protected override List<Dictionary<string, string>> ParseData(string rawData)
	{
		"  Parsing XML elements...".Dump();
		return new List<Dictionary<string, string>>
		{
			new() { ["name"] = "Eve", ["email"] = "eve@example.com" }
		};
	}

	// Override validation with stricter rules
	protected override List<Dictionary<string, string>> ValidateData(
		List<Dictionary<string, string>> records)
	{
		$"  [XML] Strict validation: checking for XSD compliance...".Dump();
		return base.ValidateData(records);  // call base then add extras
	}
}
