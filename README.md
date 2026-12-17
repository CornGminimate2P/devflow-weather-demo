# DevFlow weather demo

A small ASP.NET Core repository for trying DevFlow end to end: add the repository from the web page, open a task,
triage it, let DevFlow patch the code, and check that the case's test fails before the patch and passes after it.

`WeatherApi` is the unchanged `dotnet new webapi` template from .NET SDK 11.0.101. `WeatherApi.Tests` starts the API
on a loopback port and calls it over HTTP. NuGet packages are committed in `offline/`, so build and test work with the
network turned off, as DevFlow's Docker checks require.

## Cases

`main` passes every test. Each `case/*` branch adds one test that fails on purpose. Pick one branch per DevFlow
repository entry: the branches change the same behavior in different ways, so `case/seven-days` and
`case/days-query` cannot both pass.

| Branch | Failing test (method for `PATCH_CHECKS_TESTS`) | What the fix must do |
| --- | --- | --- |
| `case/seven-days` | `WeatherApi.Tests.ForecastTests.ReturnsSevenDays` | Return 7 days instead of 5 |
| `case/fahrenheit` | `WeatherApi.Tests.ForecastTests.ConvertsFahrenheit` | Convert °C to °F with correct rounding (5 °C = 41 °F) |
| `case/days-query` | `WeatherApi.Tests.ForecastTests.SupportsDays` | Accept `?days=1..7`, answer 400 outside that range, keep 5 by default |

### Task text to paste into DevFlow

- **seven-days:** หน้าพยากรณ์อากาศแสดงแค่ 5 วัน ผู้ใช้ต้องการเห็นล่วงหน้า 7 วันจาก `GET /weatherforecast`
  (The forecast shows only 5 days; users want 7 days from `GET /weatherforecast`.)
- **fahrenheit:** อุณหภูมิฟาเรนไฮต์คลาดเคลื่อน 5 °C แสดงเป็น 40 °F แต่ควรเป็น 41 °F ใน `WeatherForecast.TemperatureF`
  (Fahrenheit is off by one: 5 °C shows as 40 °F instead of 41 °F in `WeatherForecast.TemperatureF`.)
- **days-query:** ขอให้ `GET /weatherforecast` รับ `?days=` ตั้งแต่ 1 ถึง 7 ค่านอกช่วงตอบ 400 และถ้าไม่ส่งยังได้ 5 วันเหมือนเดิม
  (`GET /weatherforecast` should accept `?days=` from 1 to 7, answer 400 outside that range and keep 5 days by default.)

## Use with DevFlow

1. In Knowledge, add the repository by Git URL `https://github.com/CornGminimate2P/devflow-weather-demo.git`
   and choose one `case/*` branch. The repository is public, so no token is needed.
2. In Tasks, create a task with the text above, then triage it and approve the plan.
3. To approve a patch, set these in `apps/api/.env` for both the API and the Worker, then restart `pnpm dev`.
   `weather` is the repository name you gave in step 1 and `7` is the DevFlow task number:

   ```dotenv
   PATCH_CHECKS_IMAGE=mcr.microsoft.com/dotnet/sdk:11.0
   PATCH_CHECKS_TESTS=weather/7=WeatherApi.Tests.ForecastTests.ReturnsSevenDays
   ```

   The solution file `WeatherApi.slnx` is the only one at the root, so `PATCH_CHECKS_TARGETS` is not needed.

## Run the tests yourself

Run them in a container without network, the same way DevFlow does:

```sh
git archive HEAD | docker run --rm -i --network none -e HOME=/tmp -w /tmp/src \
	mcr.microsoft.com/dotnet/sdk:11.0 \
	sh -c 'mkdir -p /tmp/src && tar -x -C /tmp/src && dotnet test WeatherApi.slnx'
```
