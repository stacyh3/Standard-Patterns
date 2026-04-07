<Query Kind="Program">
  <NuGetReference Version="8.0.1">Microsoft.Extensions.DependencyInjection</NuGetReference>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
</Query>

// ============================================================================
// ABSTRACT FACTORY PATTERN (Creational)
// ============================================================================
// Intent:  Provide an interface for creating *families* of related objects
//          without specifying their concrete classes.
//
// When to use:
//   - A system should be independent of how its products are created.
//   - You need to enforce that products from the same family are used together
//     (e.g., a UI toolkit where buttons, checkboxes, and menus must match).
//   - You want to swap entire product families at runtime (e.g., themes).
//
// Key participants:
//   AbstractFactory   – declares creation methods for each product type
//   ConcreteFactory   – implements creation for one product family
//   AbstractProduct   – interface for a kind of product
//   ConcreteProduct   – family-specific implementation of a product
//
// Contrast with Factory Method:
//   Factory Method creates ONE product; Abstract Factory creates a FAMILY.
// ============================================================================

void Main()
{
	"Abstract Factory Pattern – UI Theme Demo".Dump();
	"".Dump();

	// 1) Configure DI – register both factories, keyed by theme name
	var services = new ServiceCollection();
	services.AddSingleton<IUiFactory, LightThemeFactory>();
	services.AddSingleton<IUiFactory, DarkThemeFactory>();
	services.AddSingleton<ThemeRenderer>();

	using var provider = services.BuildServiceProvider();

	var renderer = provider.GetRequiredService<ThemeRenderer>();

	// 2) Demonstrate switching product families at runtime
	foreach (var theme in new[] { "light", "dark" })
	{
		$"── Theme: {theme.ToUpper()} ──".Dump();
		renderer.RenderUi(theme);
		"".Dump();
	}
}

// ──────────────────────────────────────────────
// Abstract Products
// ──────────────────────────────────────────────
public interface IButton
{
	string Render();
}

public interface ICheckbox
{
	string Render();
}

public interface ITextBox
{
	string Render();
}

// ──────────────────────────────────────────────
// Abstract Factory
// ──────────────────────────────────────────────
public interface IUiFactory
{
	string ThemeName { get; }
	IButton CreateButton();
	ICheckbox CreateCheckbox();
	ITextBox CreateTextBox();
}

// ──────────────────────────────────────────────
// Light Theme family
// ──────────────────────────────────────────────
public class LightButton : IButton
{
	public string Render() => "[Light Button] white bg, dark text";
}

public class LightCheckbox : ICheckbox
{
	public string Render() => "[Light Checkbox] gray border, white fill";
}

public class LightTextBox : ITextBox
{
	public string Render() => "[Light TextBox] white background, black caret";
}

public class LightThemeFactory : IUiFactory
{
	public string ThemeName => "light";
	public IButton CreateButton() => new LightButton();
	public ICheckbox CreateCheckbox() => new LightCheckbox();
	public ITextBox CreateTextBox() => new LightTextBox();
}

// ──────────────────────────────────────────────
// Dark Theme family
// ──────────────────────────────────────────────
public class DarkButton : IButton
{
	public string Render() => "[Dark Button] dark bg, light text";
}

public class DarkCheckbox : ICheckbox
{
	public string Render() => "[Dark Checkbox] light border, dark fill";
}

public class DarkTextBox : ITextBox
{
	public string Render() => "[Dark TextBox] dark background, white caret";
}

public class DarkThemeFactory : IUiFactory
{
	public string ThemeName => "dark";
	public IButton CreateButton() => new DarkButton();
	public ICheckbox CreateCheckbox() => new DarkCheckbox();
	public ITextBox CreateTextBox() => new DarkTextBox();
}

// ──────────────────────────────────────────────
// Client – uses the factory without knowing concrete types
// ──────────────────────────────────────────────
public class ThemeRenderer
{
	private readonly IReadOnlyDictionary<string, IUiFactory> _factories;

	public ThemeRenderer(IEnumerable<IUiFactory> factories)
	{
		_factories = factories.ToDictionary(f => f.ThemeName, StringComparer.OrdinalIgnoreCase);
	}

	public void RenderUi(string themeName)
	{
		if (!_factories.TryGetValue(themeName, out var factory))
			throw new ArgumentException($"Unknown theme: '{themeName}'");

		// All products come from the SAME family – that's the guarantee
		var btn = factory.CreateButton();
		var chk = factory.CreateCheckbox();
		var txt = factory.CreateTextBox();

		new { Button = btn.Render(), Checkbox = chk.Render(), TextBox = txt.Render() }.Dump();
	}
}
