<Query Kind="Program">
  <NuGetReference Version="8.0.1">Microsoft.Extensions.DependencyInjection</NuGetReference>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
</Query>

// ============================================================================
// FACTORY METHOD PATTERN (Creational)
// ============================================================================
// Intent:  Define an interface for creating an object, but let subclasses
//          decide which class to instantiate. Factory Method lets a class
//          defer instantiation to subclasses.
//
// When to use:
//   - A class can't anticipate which class of objects it must create.
//   - You want to localize the knowledge of which class gets created.
//   - You need a "virtual constructor" – creation that follows inheritance.
//
// Key participants:
//   Creator          – declares the factory method (abstract or with default)
//   ConcreteCreator  – overrides factory method to return a ConcreteProduct
//   Product          – the interface of objects the factory method creates
//   ConcreteProduct  – a specific implementation of Product
//
// Contrast with Abstract Factory:
//   Factory Method creates ONE product via inheritance;
//   Abstract Factory creates a FAMILY of products via composition.
// ============================================================================

void Main()
{
	"Factory Method Pattern – Notification Sender Demo".Dump();
	"".Dump();

	// 1) Register concrete creators in DI
	var services = new ServiceCollection();
	services.AddSingleton<NotificationCreator, EmailNotificationCreator>();
	services.AddSingleton<NotificationCreator, SmsNotificationCreator>();
	services.AddSingleton<NotificationCreator, PushNotificationCreator>();
	services.AddSingleton<NotificationDispatcher>();

	using var provider = services.BuildServiceProvider();
	var dispatcher = provider.GetRequiredService<NotificationDispatcher>();

	// 2) Demonstrate factory method – each creator builds its own notification
	var channels = new[] { "email", "sms", "push" };
	foreach (var channel in channels)
	{
		$"── Channel: {channel.ToUpper()} ──".Dump();
		dispatcher.Send(channel, "Hello from the Factory Method pattern!");
		"".Dump();
	}
}

// ──────────────────────────────────────────────
// Product interface
// ──────────────────────────────────────────────
public interface INotification
{
	string Channel { get; }
	void Send(string message);
}

// ──────────────────────────────────────────────
// Concrete Products
// ──────────────────────────────────────────────
public class EmailNotification : INotification
{
	public string Channel => "Email";
	public void Send(string message)
		=> $"  📧 Sending email: {message}".Dump();
}

public class SmsNotification : INotification
{
	public string Channel => "SMS";
	public void Send(string message)
		=> $"  💬 Sending SMS: {message}".Dump();
}

public class PushNotification : INotification
{
	public string Channel => "Push";
	public void Send(string message)
		=> $"  🔔 Sending push notification: {message}".Dump();
}

// ──────────────────────────────────────────────
// Creator – declares the factory method
// ──────────────────────────────────────────────
public abstract class NotificationCreator
{
	public abstract string Key { get; }

	// THE FACTORY METHOD – subclasses decide which product to create
	public abstract INotification CreateNotification();

	// Template behavior that uses the factory method
	public void Notify(string message)
	{
		var notification = CreateNotification();         // <── factory method call
		$"  Created: {notification.Channel} notification".Dump();
		notification.Send(message);
	}
}

// ──────────────────────────────────────────────
// Concrete Creators – each overrides the factory method
// ──────────────────────────────────────────────
public class EmailNotificationCreator : NotificationCreator
{
	public override string Key => "email";
	public override INotification CreateNotification() => new EmailNotification();
}

public class SmsNotificationCreator : NotificationCreator
{
	public override string Key => "sms";
	public override INotification CreateNotification() => new SmsNotification();
}

public class PushNotificationCreator : NotificationCreator
{
	public override string Key => "push";
	public override INotification CreateNotification() => new PushNotification();
}

// ──────────────────────────────────────────────
// Dispatcher – resolves the right creator at runtime
// ──────────────────────────────────────────────
public class NotificationDispatcher
{
	private readonly IReadOnlyDictionary<string, NotificationCreator> _creators;

	public NotificationDispatcher(IEnumerable<NotificationCreator> creators)
	{
		_creators = creators.ToDictionary(c => c.Key, StringComparer.OrdinalIgnoreCase);
	}

	public void Send(string channel, string message)
	{
		if (!_creators.TryGetValue(channel, out var creator))
			throw new ArgumentException($"Unknown channel: '{channel}'");

		creator.Notify(message);
	}
}
