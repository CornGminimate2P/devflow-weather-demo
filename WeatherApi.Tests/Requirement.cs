using System.Reflection;
using Xunit;

namespace WeatherApi.Tests;

public sealed partial class ForecastTests
{
	[Fact]
	public void ConvertsFahrenheit()
	{
		Assert.Equal(41, Fahrenheit(5));
		Assert.Equal(23, Fahrenheit(-5));
		Assert.Equal(50, Fahrenheit(10));
		Assert.Equal(122, Fahrenheit(50));
		Assert.Equal(34, Fahrenheit(1));
		Assert.Equal(30, Fahrenheit(-1));
	}

	[Fact]
	public void FreezingPoint() => Assert.Equal(32, Fahrenheit(0));

	// The template's internal record cannot be referenced directly. Fixed inputs avoid
	// depending on the random temperatures returned by the HTTP endpoint.
	private static int Fahrenheit(int celsius)
	{
		var type = Assembly.Load("WeatherApi").GetType("WeatherForecast", throwOnError: true)!;
		var forecast = Activator.CreateInstance(type, new DateOnly(2026, 1, 1), celsius, "Mild");
		return Assert.IsType<int>(type.GetProperty("TemperatureF")!.GetValue(forecast));
	}
}
