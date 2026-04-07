<Query Kind="Program">
</Query>

// ============================================================================
// MEMENTO PATTERN (Behavioral)
// ============================================================================
// Intent:  Without violating encapsulation, capture and externalize an object's
//          internal state so the object can be restored to this state later.
//
// When to use:
//   - You need to save and restore an object's state (snapshot/checkpoint).
//   - A direct interface to obtaining state would expose implementation details.
//   - You need undo, versioning, or time-travel debugging.
//
// Key participants:
//   Originator – the object whose state we want to save/restore
//   Memento    – stores the Originator's internal state (opaque to others)
//   Caretaker  – manages mementos (save/restore) without peeking inside them
//
// Contrast with Command:
//   Command records operations (and can reverse them).
//   Memento records state snapshots (and can restore them).
//
// Real-world examples:
//   - Game save/load
//   - Database transaction rollback
//   - Form state preservation
//   - Ctrl+Z in any application
// ============================================================================

void Main()
{
	"Memento Pattern – Document Version History Demo".Dump();
	"".Dump();

	var document = new Document("Draft");
	var history = new DocumentHistory();

	// Make changes, saving state at each step
	history.Save(document);
	document.Content = "# My Article\n\nFirst draft of the article.";
	document.FontSize = 12;
	document.Dump("v1");

	history.Save(document);
	document.Content = "# My Article\n\nRevised introduction with better wording.";
	document.FontSize = 14;
	document.Dump("v2");

	history.Save(document);
	document.Content = "# My Article\n\nFinal polished version ready for review.";
	document.FontSize = 14;
	document.Dump("v3 (current)");

	"".Dump();

	// Show version history
	"── Version history (Caretaker's view) ──".Dump();
	history.ShowHistory();
	"".Dump();

	// Restore to previous versions
	"── Undo to v2 ──".Dump();
	history.Undo(document);
	document.Dump("After undo");
	"".Dump();

	"── Undo to v1 ──".Dump();
	history.Undo(document);
	document.Dump("After second undo");
	"".Dump();

	"── Redo back to v2 ──".Dump();
	history.Redo(document);
	document.Dump("After redo");
}

// ──────────────────────────────────────────────
// Memento – opaque state snapshot (nested class ensures encapsulation)
// ──────────────────────────────────────────────
public class DocumentMemento
{
	// Internal state – only the Originator should interpret these
	internal string Title { get; }
	internal string Content { get; }
	internal int FontSize { get; }
	internal DateTime SavedAt { get; }

	internal DocumentMemento(string title, string content, int fontSize)
	{
		Title = title;
		Content = content;
		FontSize = fontSize;
		SavedAt = DateTime.Now;
	}

	// Caretaker can see metadata, but not the full state
	public override string ToString()
		=> $"[{SavedAt:HH:mm:ss.fff}] \"{Title}\" (font {FontSize})";
}

// ──────────────────────────────────────────────
// Originator – creates and restores from mementos
// ──────────────────────────────────────────────
public class Document
{
	public string Title { get; set; }
	public string Content { get; set; } = "";
	public int FontSize { get; set; } = 11;

	public Document(string title) => Title = title;

	// Save current state to a memento
	public DocumentMemento CreateMemento()
		=> new DocumentMemento(Title, Content, FontSize);

	// Restore state from a memento
	public void RestoreFrom(DocumentMemento memento)
	{
		Title = memento.Title;
		Content = memento.Content;
		FontSize = memento.FontSize;
	}
}

// ──────────────────────────────────────────────
// Caretaker – manages mementos without opening them
// ──────────────────────────────────────────────
public class DocumentHistory
{
	private readonly Stack<DocumentMemento> _undoStack = new();
	private readonly Stack<DocumentMemento> _redoStack = new();

	public void Save(Document doc)
	{
		_undoStack.Push(doc.CreateMemento());
		_redoStack.Clear();
	}

	public void Undo(Document doc)
	{
		if (_undoStack.Count == 0)
		{
			"  No more history to undo.".Dump();
			return;
		}
		// Save current state for redo
		_redoStack.Push(doc.CreateMemento());
		// Restore previous state
		var memento = _undoStack.Pop();
		doc.RestoreFrom(memento);
	}

	public void Redo(Document doc)
	{
		if (_redoStack.Count == 0)
		{
			"  No redo history available.".Dump();
			return;
		}
		_undoStack.Push(doc.CreateMemento());
		var memento = _redoStack.Pop();
		doc.RestoreFrom(memento);
	}

	public void ShowHistory()
	{
		_undoStack.Reverse()
			.Select((m, i) => new { Version = i + 1, Snapshot = m.ToString() })
			.Dump();
	}
}
