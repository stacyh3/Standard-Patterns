<Query Kind="Program">
</Query>

// ============================================================================
// FACADE PATTERN (Structural)
// ============================================================================
// Intent:  Provide a unified interface to a set of interfaces in a subsystem.
//          Facade defines a higher-level interface that makes the subsystem
//          easier to use.
//
// When to use:
//   - You want to provide a simple interface to a complex subsystem.
//   - There are many dependencies between clients and implementation classes.
//   - You want to layer your subsystems (façade at each layer).
//
// Key participants:
//   Facade    – knows which subsystem classes handle a request; delegates
//   Subsystem – implements functionality; has no knowledge of the facade
//   Client    – uses the facade instead of calling subsystems directly
//
// Real-world examples:
//   - HttpClient (facades DNS, TCP, TLS, HTTP protocol details)
//   - HostBuilder in ASP.NET (facades DI, logging, config, hosting)
//   - Order processing (facades inventory, payment, shipping, email)
// ============================================================================

void Main()
{
	"Facade Pattern – Home Theater Demo".Dump();
	"".Dump();

	// WITHOUT facade: client must know all subsystems and their order
	"── Without Facade (complex, error-prone) ──".Dump();
	var amp = new Amplifier();
	var projector = new Projector();
	var lights = new TheaterLights();
	var player = new StreamingPlayer();

	lights.Dim(20);
	projector.On();
	projector.SetInput("streaming");
	amp.On();
	amp.SetVolume(7);
	player.Play("Inception");
	"".Dump();

	// Reset for a clean demo
	player.Stop();
	amp.Off();
	projector.Off();
	lights.On();
	"(reset)".Dump();
	"".Dump();

	// WITH facade: one simple call
	"── With Facade (simple, clear) ──".Dump();
	var theater = new HomeTheaterFacade(amp, projector, lights, player);

	theater.WatchMovie("The Matrix");
	"".Dump();

	theater.EndMovie();
	"".Dump();

	theater.ListenToMusic("Pink Floyd – Dark Side of the Moon");
}

// ──────────────────────────────────────────────
// Subsystem classes – each has its own complex interface
// ──────────────────────────────────────────────
public class Amplifier
{
	public void On() => "  🔊 Amplifier ON".Dump();
	public void Off() => "  🔊 Amplifier OFF".Dump();
	public void SetVolume(int level) => $"  🔊 Volume set to {level}".Dump();
	public void SetInput(string input) => $"  🔊 Input set to {input}".Dump();
}

public class Projector
{
	public void On() => "  📽️ Projector ON".Dump();
	public void Off() => "  📽️ Projector OFF".Dump();
	public void SetInput(string input) => $"  📽️ Input set to {input}".Dump();
	public void SetWideScreen() => "  📽️ Widescreen mode enabled".Dump();
}

public class TheaterLights
{
	public void On() => "  💡 Lights ON (full)".Dump();
	public void Off() => "  💡 Lights OFF".Dump();
	public void Dim(int percent) => $"  💡 Lights dimmed to {percent}%".Dump();
}

public class StreamingPlayer
{
	public void Play(string title) => $"  🎬 Playing: {title}".Dump();
	public void Stop() => "  🎬 Playback stopped".Dump();
	public void Pause() => "  🎬 Playback paused".Dump();
}

// ──────────────────────────────────────────────
// Facade – provides a simple high-level interface
// ──────────────────────────────────────────────
public class HomeTheaterFacade
{
	private readonly Amplifier _amp;
	private readonly Projector _projector;
	private readonly TheaterLights _lights;
	private readonly StreamingPlayer _player;

	public HomeTheaterFacade(Amplifier amp, Projector projector,
		TheaterLights lights, StreamingPlayer player)
	{
		_amp = amp;
		_projector = projector;
		_lights = lights;
		_player = player;
	}

	// ONE call replaces many complex subsystem interactions
	public void WatchMovie(string movie)
	{
		$"  🎥 Preparing to watch: {movie}".Dump();
		_lights.Dim(15);
		_projector.On();
		_projector.SetWideScreen();
		_projector.SetInput("streaming");
		_amp.On();
		_amp.SetInput("projector");
		_amp.SetVolume(8);
		_player.Play(movie);
		"  ✅ Enjoy your movie!".Dump();
	}

	public void EndMovie()
	{
		"  🛑 Shutting down movie...".Dump();
		_player.Stop();
		_amp.Off();
		_projector.Off();
		_lights.On();
		"  ✅ Movie ended. Lights are on.".Dump();
	}

	public void ListenToMusic(string track)
	{
		$"  🎵 Setting up music: {track}".Dump();
		_lights.Dim(40);
		_amp.On();
		_amp.SetInput("streaming");
		_amp.SetVolume(5);
		_player.Play(track);
		"  ✅ Enjoy the music!".Dump();
	}
}
