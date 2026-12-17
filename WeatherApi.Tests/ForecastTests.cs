using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace WeatherApi.Tests;

public sealed partial class ForecastTests(WeatherServer server) : IClassFixture<WeatherServer>
{
	private HttpClient Client => server.Client;

	[Fact]
	public async Task KeepsWeatherFields()
	{
		var rows = await GetForecastAsync();
		Assert.All(rows, CheckWeatherFields);
	}

	[Fact]
	public async Task DatesStartTomorrowAndStayConsecutive()
	{
		var today = DateOnly.FromDateTime(DateTime.Now);
		var rows = await GetForecastAsync();
		// A request that straddles midnight can see two different values of DateTime.Now.
		if (DateOnly.FromDateTime(DateTime.Now) != today)
		{
			today = DateOnly.FromDateTime(DateTime.Now);
			rows = await GetForecastAsync();
		}
		for (var i = 0; i < rows.Length; i++)
			Assert.Equal(today.AddDays(i + 1), rows[i].GetProperty("date").Deserialize<DateOnly>());
	}

	[Fact]
	public async Task RejectsPost()
	{
		using var response = await Client.PostAsync("/weatherforecast", null);
		Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
	}

	private async Task<JsonElement[]> GetForecastAsync(string query = "")
	{
		using var response = await Client.GetAsync("/weatherforecast" + query);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
		var rows = await response.Content.ReadFromJsonAsync<JsonElement[]>();
		Assert.NotNull(rows);
		Assert.NotEmpty(rows);
		return rows;
	}

	private static void CheckWeatherFields(JsonElement row)
	{
		_ = row.GetProperty("date").Deserialize<DateOnly>();
		_ = row.GetProperty("temperatureC").GetInt32();
		_ = row.GetProperty("temperatureF").GetInt32();
		Assert.False(string.IsNullOrWhiteSpace(row.GetProperty("summary").GetString()));
	}
}
