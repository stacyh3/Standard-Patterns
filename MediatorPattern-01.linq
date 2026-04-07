<Query Kind="Program">
  <NuGetReference Version="8.0.1">Microsoft.Extensions.DependencyInjection</NuGetReference>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
</Query>

// ============================================================================
// MEDIATOR PATTERN (Behavioral)
// ============================================================================
// Intent:  Define an object that encapsulates how a set of objects interact.
//          Mediator promotes loose coupling by keeping objects from referring
//          to each other explicitly, and it lets you vary their interaction
//          independently.
//
// When to use:
//   - A set of objects communicate in well-defined but complex ways.
//   - Reusing an object is difficult because it communicates with many others.
//   - You want to customize behavior distributed across classes without
//     making lots of subclasses.
//
// Key participants:
//   Mediator          – defines the interface for communication
//   ConcreteMediator  – coordinates interaction between Colleague objects
//   Colleague         – each object knows its mediator, not other colleagues
//
// Real-world examples:
//   - Chat rooms (users don't message each other directly)
//   - Air traffic control (planes don't coordinate directly)
//   - MediatR library in .NET (CQRS command/query dispatching)
//   - UI dialog boxes (controls communicate through the dialog)
// ============================================================================

void Main()
{
	"Mediator Pattern – Chat Room Demo".Dump();
	"".Dump();

	var chatRoom = new ChatRoom();

	// Users register with the mediator (chat room)
	var alice = new ChatUser("Alice", chatRoom);
	var bob = new ChatUser("Bob", chatRoom);
	var carol = new ChatUser("Carol", chatRoom);

	"── Registered users ──".Dump();
	chatRoom.ListUsers().Dump();
	"".Dump();

	// Users communicate through the mediator, not directly
	"── Messages (routed through mediator) ──".Dump();
	alice.Send("Hey everyone!");
	bob.Send("Hi Alice!");
	carol.Send("Hello all!");
	"".Dump();

	// Direct message through mediator
	"── Direct messages ──".Dump();
	alice.SendTo("Bob", "Can we meet at 3?");
	bob.SendTo("Alice", "Sure, see you then!");
	"".Dump();

	// Show message logs (mediator tracks all communication)
	"── Chat Room Log (mediator has full visibility) ──".Dump();
	chatRoom.GetLog().Dump();
}

// ──────────────────────────────────────────────
// Mediator interface
// ──────────────────────────────────────────────
public interface IChatMediator
{
	void Register(ChatUser user);
	void Broadcast(string message, ChatUser sender);
	void DirectMessage(string message, ChatUser sender, string recipientName);
}

// ──────────────────────────────────────────────
// Concrete Mediator – coordinates all communication
// ──────────────────────────────────────────────
public class ChatRoom : IChatMediator
{
	private readonly List<ChatUser> _users = new();
	private readonly List<string> _log = new();

	public void Register(ChatUser user)
	{
		if (_users.All(u => u.Name != user.Name))
			_users.Add(user);
	}

	public void Broadcast(string message, ChatUser sender)
	{
		var logEntry = $"[Broadcast] {sender.Name}: {message}";
		_log.Add(logEntry);

		// Mediator sends to everyone except the sender
		foreach (var user in _users.Where(u => u.Name != sender.Name))
		{
			user.Receive(sender.Name, message);
		}
	}

	public void DirectMessage(string message, ChatUser sender, string recipientName)
	{
		var logEntry = $"[DM] {sender.Name} → {recipientName}: {message}";
		_log.Add(logEntry);

		var recipient = _users.FirstOrDefault(u =>
			u.Name.Equals(recipientName, StringComparison.OrdinalIgnoreCase));

		if (recipient == null)
		{
			sender.Receive("System", $"User '{recipientName}' not found.");
			return;
		}

		recipient.Receive($"{sender.Name} (DM)", message);
	}

	public IEnumerable<string> ListUsers() => _users.Select(u => u.Name);
	public IEnumerable<string> GetLog() => _log;
}

// ──────────────────────────────────────────────
// Colleague – communicates ONLY through the mediator
// ──────────────────────────────────────────────
public class ChatUser
{
	public string Name { get; }
	private readonly IChatMediator _mediator;

	public ChatUser(string name, IChatMediator mediator)
	{
		Name = name;
		_mediator = mediator;
		_mediator.Register(this);
	}

	// Send goes through mediator, NOT directly to other users
	public void Send(string message) => _mediator.Broadcast(message, this);
	public void SendTo(string recipient, string message)
		=> _mediator.DirectMessage(message, this, recipient);

	// Receive – called by the mediator
	public void Receive(string from, string message)
	{
		$"  {Name} received from {from}: \"{message}\"".Dump();
	}
}
