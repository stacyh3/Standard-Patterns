<Query Kind="Program">
</Query>

// ============================================================================
// BRIDGE PATTERN (Structural)
// ============================================================================
// Intent:  Decouple an abstraction from its implementation so the two can
//          vary independently.
//
// When to use:
//   - You want to avoid a permanent binding between abstraction and implementation.
//   - Both the abstractions and their implementations should be extensible
//     via subclassing independently.
//   - You'd otherwise face a "class explosion" from combining two dimensions:
//     e.g., Shape × Renderer → ShapeOpenGL, ShapeDirectX, CircleOpenGL, etc.
//
// Key participants:
//   Abstraction         – defines the abstraction's interface; holds a ref to Implementor
//   RefinedAbstraction  – extends the Abstraction
//   Implementor         – defines the interface for implementation classes
//   ConcreteImplementor – implements the Implementor interface
//
// Think of it as: Abstraction says WHAT to do, Implementor says HOW.
// ============================================================================

void Main()
{
	"Bridge Pattern – Message Sending Demo".Dump();
	"Abstraction = Message type, Implementation = Delivery channel".Dump();
	"".Dump();

	// Implementors (HOW to deliver)
	var emailChannel = new EmailChannel();
	var smsChannel = new SmsChannel();
	var slackChannel = new SlackChannel();

	// Abstractions (WHAT to send) × Implementors (HOW to send)
	// Without Bridge, we'd need: SimpleEmail, SimpleSms, SimpleSlack,
	//   UrgentEmail, UrgentSms, UrgentSlack ... class explosion!

	var messages = new Message[]
	{
		new SimpleMessage(emailChannel, "Meeting at 3pm"),
		new SimpleMessage(smsChannel, "Meeting at 3pm"),
		new UrgentMessage(emailChannel, "Server is DOWN!"),
		new UrgentMessage(slackChannel, "Server is DOWN!"),
	};

	foreach (var msg in messages)
	{
		msg.Send();
	}
}

// ──────────────────────────────────────────────
// Implementor – defines the delivery interface
// ──────────────────────────────────────────────
public interface IMessageChannel
{
	string ChannelName { get; }
	void Deliver(string formattedContent);
}

// ──────────────────────────────────────────────
// Concrete Implementors – HOW messages are delivered
// ──────────────────────────────────────────────
public class EmailChannel : IMessageChannel
{
	public string ChannelName => "Email";
	public void Deliver(string formattedContent)
		=> new { Channel = "📧 Email", Content = formattedContent }.Dump();
}

public class SmsChannel : IMessageChannel
{
	public string ChannelName => "SMS";
	public void Deliver(string formattedContent)
		=> new { Channel = "💬 SMS", Content = formattedContent }.Dump();
}

public class SlackChannel : IMessageChannel
{
	public string ChannelName => "Slack";
	public void Deliver(string formattedContent)
		=> new { Channel = "🔔 Slack", Content = formattedContent }.Dump();
}

// ──────────────────────────────────────────────
// Abstraction – WHAT kind of message (holds ref to Implementor)
// ──────────────────────────────────────────────
public abstract class Message
{
	protected readonly IMessageChannel Channel;  // <── the "bridge"
	protected readonly string Body;

	protected Message(IMessageChannel channel, string body)
	{
		Channel = channel;
		Body = body;
	}

	// Template that delegates to the implementor
	public abstract void Send();
}

// ──────────────────────────────────────────────
// Refined Abstractions – different message types
// ──────────────────────────────────────────────
public class SimpleMessage : Message
{
	public SimpleMessage(IMessageChannel channel, string body) : base(channel, body) { }

	public override void Send()
	{
		// Simple formatting, then delegate delivery to the bridge
		Channel.Deliver($"[Simple] {Body}");
	}
}

public class UrgentMessage : Message
{
	public UrgentMessage(IMessageChannel channel, string body) : base(channel, body) { }

	public override void Send()
	{
		// Urgent formatting with emphasis
		Channel.Deliver($"🚨 URGENT 🚨 {Body.ToUpper()} – Immediate action required!");
	}
}
