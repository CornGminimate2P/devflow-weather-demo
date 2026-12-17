using System.Net;
using Xunit;

namespace WeatherApi.Tests;

public sealed partial class ForecastTests
{
	[Fact]
	public async Task SupportsDays()
	{
		foreach (var days in new[] { 3, 1, 7 })
		{
			var rows = await GetForecastAsync($"?days={days}");
			Assert.Equal(days, rows.Length);
			Assert.All(rows, CheckWeatherFields);
		}
		foreach (var days in new[] { 0, 8 })
		{
			using var response = await Client.GetAsync($"/weatherforecast?days={days}");
			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}
	}

	[Fact]
	public async Task KeepsDefaultAtFiveDays()
	{
		var rows = await GetForecastAsync();
		Assert.Equal(5, rows.Length);
	}
}
