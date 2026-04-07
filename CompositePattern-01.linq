<Query Kind="Program">
</Query>

// ============================================================================
// COMPOSITE PATTERN (Structural)
// ============================================================================
// Intent:  Compose objects into tree structures to represent part-whole
//          hierarchies. Composite lets clients treat individual objects and
//          compositions of objects uniformly.
//
// When to use:
//   - You want to represent part-whole hierarchies of objects.
//   - You want clients to treat individual objects and compositions uniformly
//     (e.g., a file and a folder both respond to GetSize()).
//
// Key participants:
//   Component  – common interface for all objects in the composition
//   Leaf       – represents end objects with no children
//   Composite  – stores children and implements child-related operations
//
// Real-world examples:
//   - File system (files + folders)
//   - UI component trees (buttons inside panels inside windows)
//   - Organization charts (employees + departments)
//   - Menu systems (items + sub-menus)
// ============================================================================

void Main()
{
	"Composite Pattern – File System Demo".Dump();
	"".Dump();

	// Build a file system tree
	var root = new Folder("root");

	var docs = new Folder("Documents");
	docs.Add(new File("resume.pdf", 250_000));
	docs.Add(new File("cover-letter.docx", 45_000));

	var photos = new Folder("Photos");
	photos.Add(new File("vacation.jpg", 3_500_000));
	photos.Add(new File("profile.png", 800_000));

	var work = new Folder("Work");
	work.Add(new File("presentation.pptx", 12_000_000));
	var code = new Folder("Code");
	code.Add(new File("app.cs", 8_500));
	code.Add(new File("app.csproj", 1_200));
	work.Add(code);

	root.Add(docs);
	root.Add(photos);
	root.Add(work);
	root.Add(new File("readme.txt", 500));

	// The key insight: GetSize() works the same way on both files and folders
	"── Uniform interface – GetSize() on leaves and composites ──".Dump();
	new
	{
		SingleFile = $"{FormatSize(new File("test.txt", 1024).GetSize())}",
		DocumentsFolder = FormatSize(docs.GetSize()),
		EntireTree = FormatSize(root.GetSize())
	}.Dump();
	"".Dump();

	// Display the full tree with indentation
	"── Full tree structure ──".Dump();
	root.Display(0);
	"".Dump();

	// Count all items uniformly
	$"Total items in tree: {root.Count()}".Dump();
}

string FormatSize(long bytes)
{
	if (bytes < 1024) return $"{bytes} B";
	if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
	return $"{bytes / (1024.0 * 1024):F1} MB";
}

// ──────────────────────────────────────────────
// Component – the common interface
// ──────────────────────────────────────────────
public interface IFileSystemEntry
{
	string Name { get; }
	long GetSize();       // works uniformly on files AND folders
	int Count();          // count all entries recursively
	void Display(int indent);
}

// ──────────────────────────────────────────────
// Leaf – individual file, no children
// ──────────────────────────────────────────────
public class File : IFileSystemEntry
{
	public string Name { get; }
	private readonly long _size;

	public File(string name, long size)
	{
		Name = name;
		_size = size;
	}

	public long GetSize() => _size;
	public int Count() => 1;

	public void Display(int indent)
		=> $"{new string(' ', indent * 2)}📄 {Name} ({_size:N0} bytes)".Dump();
}

// ──────────────────────────────────────────────
// Composite – folder that contains other entries
// ──────────────────────────────────────────────
public class Folder : IFileSystemEntry
{
	public string Name { get; }
	private readonly List<IFileSystemEntry> _children = new();

	public Folder(string name) => Name = name;

	public void Add(IFileSystemEntry entry) => _children.Add(entry);
	public void Remove(IFileSystemEntry entry) => _children.Remove(entry);

	// Delegates to children – the composite magic
	public long GetSize() => _children.Sum(c => c.GetSize());
	public int Count() => 1 + _children.Sum(c => c.Count());

	public void Display(int indent)
	{
		$"{new string(' ', indent * 2)}📁 {Name}/".Dump();
		foreach (var child in _children)
			child.Display(indent + 1);
	}
}
