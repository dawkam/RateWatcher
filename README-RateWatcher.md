# RateWatcher

A .NET 10 Worker Service that polls the National Bank of Poland (NBP) API for exchange rates, logs changes above a set threshold and appends them to a CSV file.

![Console output](docs/console.png)

## How it works

1. On startup the worker reads `RateHistory.csv` and loads the last saved rate for each currency.
2. Every `RefreshInterval` it requests the current mid rate (table A) for each configured currency.
3. If a rate differs from the last known value by more than `ValueChangeThreshold`, it is logged and appended to the CSV.
4. An error for one currency is logged and does not stop the others.

## Stack

- .NET 10, Generic Host, `BackgroundService`
- Typed `HttpClient` with `AddStandardResilienceHandler` (retries, timeouts, circuit breaker)
- Options pattern (`IOptions<RateWatcherOptions>`)
- xUnit

## Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download). No database or external services are needed. The history file is written next to the build output:

```csv
Code,Value,AddedOn
USD,3.9885,2026-11-17
```

## Configuration

`src/RateWatcher/appsettings.json`:

```json
"RateWatcherOptions": {
  "Currency": [ "USD", "EUR", "CHF" ],
  "RefreshInterval": 3000,
  "ValueChangeThreshold": 0.001
}
```

| Setting | Description |
|---|---|
| `Currency` | Currency codes from NBP table A |
| `RefreshInterval` | Delay between checks, in milliseconds |
| `ValueChangeThreshold` | Minimum change (PLN) that gets logged and saved |

Settings can be overridden with environment variables, e.g. `RateWatcherOptions__ValueChangeThreshold=0.05`.

## Tests

Unit tests cover `RateChangeDetector`: first rate is always reported, changes at or below the threshold are ignored, larger ones are reported, and currencies are tracked separately.

## Project structure

```
src/RateWatcher/
  Program.cs                    host and DI setup
  Worker.cs                     polling loop
  NBPClient.cs                  typed HttpClient for the NBP API
  RateChangeDetector.cs         threshold logic
  FileRateHistoryRepository.cs  CSV read/append
  RateWatcherOptions.cs         settings
tests/RateWatcher.Tests/
```

## Notes

- The worker is a singleton, so it creates a DI scope per cycle (`IServiceScopeFactory`) to resolve the HTTP client.
- `RateChangeDetector` has no I/O dependencies, which keeps it easy to unit test.
- The CSV uses `CultureInfo.InvariantCulture`, so it parses the same regardless of system locale.
