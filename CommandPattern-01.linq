<Query Kind="Program">
</Query>

// ============================================================================
// COMMAND PATTERN (Behavioral)
// ============================================================================
// Intent:  Encapsulate a request as an object, thereby letting you parameterize
//          clients with different requests, queue or log requests, and support
//          undoable operations.
//
// When to use:
//   - You want to parameterize objects with an action to perform.
//   - You need to queue, schedule, or log operations.
//   - You need undo/redo functionality.
//   - You want to decouple the object that invokes an operation from the
//     object that performs it.
//
// Key participants:
//   Command          – declares the Execute()/Undo() interface
//   ConcreteCommand  – binds a Receiver to an action
//   Invoker          – asks the command to carry out the request
//   Receiver         – knows how to perform the actual work
//   Client           – creates commands and sets their receivers
//
// Real-world examples:
//   - Text editor undo/redo
//   - Transaction systems
//   - Task queues / job schedulers
//   - UI button click handlers (ICommand in WPF/MAUI)
// ============================================================================

void Main()
{
	"Command Pattern – Text Editor with Undo/Redo Demo".Dump();
	"".Dump();

	var editor = new TextEditor();
	var history = new CommandHistory();

	// Execute commands
	Execute(new TypeTextCommand(editor, "Hello"), history);
	Execute(new TypeTextCommand(editor, " World"), history);
	Execute(new TypeTextCommand(editor, "!"), history);
	Execute(new MakeUpperCaseCommand(editor), history);
	"".Dump();

	// Undo last two operations
	"── Undo twice ──".Dump();
	history.Undo();
	history.Undo();
	"".Dump();

	// Redo one
	"── Redo once ──".Dump();
	history.Redo();
	"".Dump();

	// New command after undo clears redo stack
	"── Type new text (clears redo stack) ──".Dump();
	Execute(new TypeTextCommand(editor, " – from Command Pattern"), history);
	"".Dump();

	// Show full history
	"── Command History ──".Dump();
	history.ShowHistory();
}

void Execute(ICommand command, CommandHistory history)
{
	history.Execute(command);
}

// ──────────────────────────────────────────────
// Command interface
// ──────────────────────────────────────────────
public interface ICommand
{
	string Description { get; }
	void Execute();
	void Undo();
}

// ──────────────────────────────────────────────
// Receiver – the object that does the actual work
// ──────────────────────────────────────────────
public class TextEditor
{
	private string _text = "";
	public string Text
	{
		get => _text;
		set
		{
			_text = value;
			$"  Editor: \"{_text}\"".Dump();
		}
	}
}

// ──────────────────────────────────────────────
// Concrete Commands
// ──────────────────────────────────────────────
public class TypeTextCommand : ICommand
{
	private readonly TextEditor _editor;
	private readonly string _textToAdd;

	public TypeTextCommand(TextEditor editor, string text)
	{
		_editor = editor;
		_textToAdd = text;
	}

	public string Description => $"Type \"{_textToAdd}\"";

	public void Execute() => _editor.Text += _textToAdd;

	public void Undo()
	{
		// Remove the text we added
		if (_editor.Text.EndsWith(_textToAdd))
			_editor.Text = _editor.Text[..^_textToAdd.Length];
	}
}

public class MakeUpperCaseCommand : ICommand
{
	private readonly TextEditor _editor;
	private string _previousText = "";

	public MakeUpperCaseCommand(TextEditor editor) => _editor = editor;

	public string Description => "UPPERCASE";

	public void Execute()
	{
		_previousText = _editor.Text;    // save for undo
		_editor.Text = _editor.Text.ToUpper();
	}

	public void Undo() => _editor.Text = _previousText;
}

// ──────────────────────────────────────────────
// Invoker – manages command execution and history
// ──────────────────────────────────────────────
public class CommandHistory
{
	private readonly Stack<ICommand> _undoStack = new();
	private readonly Stack<ICommand> _redoStack = new();

	public void Execute(ICommand command)
	{
		command.Execute();
		_undoStack.Push(command);
		_redoStack.Clear();  // new command invalidates redo history
	}

	public void Undo()
	{
		if (_undoStack.Count == 0)
		{
			"  Nothing to undo.".Dump();
			return;
		}
		var command = _undoStack.Pop();
		$"  Undo: {command.Description}".Dump();
		command.Undo();
		_redoStack.Push(command);
	}

	public void Redo()
	{
		if (_redoStack.Count == 0)
		{
			"  Nothing to redo.".Dump();
			return;
		}
		var command = _redoStack.Pop();
		$"  Redo: {command.Description}".Dump();
		command.Execute();
		_undoStack.Push(command);
	}

	public void ShowHistory()
	{
		var all = _undoStack.Reverse().Select((c, i) => new
		{
			Step = i + 1,
			Command = c.Description
		});
		all.Dump("Executed commands (oldest first)");
	}
}
