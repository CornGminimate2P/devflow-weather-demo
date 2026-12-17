using Xunit;

namespace WeatherApi.Tests;

public sealed partial class ForecastTests
{
	[Fact]
	public async Task ReturnsSevenDays()
	{
		var rows = await GetForecastAsync();
		Assert.Equal(7, rows.Length);
	}
}
