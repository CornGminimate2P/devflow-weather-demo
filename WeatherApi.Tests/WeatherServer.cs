using System.Diagnostics;
using Xunit;

namespace WeatherApi.Tests;

// Kestrel and the test process share only the offline container's loopback network.
public sealed class WeatherServer : IAsyncLifetime
{
	private readonly Process _server = new()
	{
		StartInfo = new ProcessStartInfo("dotnet")
		{
			ArgumentList = { "WeatherApi.dll", "--urls", "http://127.0.0.1:0" },
			WorkingDirectory = AppContext.BaseDirectory,
			UseShellExecute = false,
			RedirectStandardOutput = true,
		},
	};

	public HttpClient Client { get; } = new(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false })
	{
		Timeout = TimeSpan.FromSeconds(10),
	};

	public async Task InitializeAsync()
	{
		// Let the OS choose an available port and wait for the server's readiness message.
		var ready = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
		_server.OutputDataReceived += (_, line) =>
		{
			const string marker = "Now listening on: http://127.0.0.1:";
			if (line.Data is null)
			{
				ready.TrySetException(new InvalidOperationException("Weather API exited before listening."));
				return;
			}
			var start = line.Data.IndexOf(marker, StringComparison.Ordinal);
			if (start >= 0 && int.TryParse(line.Data.AsSpan(start + marker.Length), out var port))
				ready.TrySetResult(port);
		};
		_server.Start();
		_server.BeginOutputReadLine();
		var port = await ready.Task.WaitAsync(TimeSpan.FromSeconds(20));
		Client.BaseAddress = new Uri($"http://127.0.0.1:{port}");
	}

	public async Task DisposeAsync()
	{
		Client.Dispose();
		if (!_server.HasExited) _server.Kill(entireProcessTree: true);
		await _server.WaitForExitAsync();
		_server.Dispose();
	}
}
