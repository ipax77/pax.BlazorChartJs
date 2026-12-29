# Chart serialization

Run the full .NET suite with reflection enabled to cover custom configurations,
derived datasets and anonymous objects. Run the built-in cases again with
System.Text.Json reflection disabled to catch missing generated contracts.

```powershell
dotnet test tests/pax.BlazorChartJs.tests/pax.BlazorChartJs.tests.csproj
dotnet test tests/pax.BlazorChartJs.tests/pax.BlazorChartJs.tests.csproj -p:JsonSerializerIsReflectionEnabledByDefault=false --filter "TestCategory!=RequiresReflection"
```

The switch applies to the isolated .NET tests. Keep reflection enabled in Blazor
hosts for JS interop and application-defined models.

# Playwright Tests

The Playwright test project starts the local `pax.BlazorChartJs.wasmtest` app for the test run and stops it after the run.

The error-handling fixtures also start `tests/pax.BlazorChartJs.servertest`, a minimal Interactive Server host on a separate loopback port. It uses the shared error-handling sample, prerenders before becoming interactive, and exposes test-only circuit observations. The suite verifies boundaries, recovery, disposal, and an update during disconnection followed by reconnection to the same circuit. Both processes are stopped at the end of the run. `PWTESTS_SampleBaseUrl` overrides only the WASM target; Server tests always use the local test host.

To run diagnostics coverage alone:

```powershell
dotnet test .\tests\pax.BlazorChartJs.pwtests\pax.BlazorChartJs.pwtests.csproj --filter FullyQualifiedName~ErrorHandlingTests
```

## One-time setup

Build the Playwright project and install its Chromium browser assets:

```powershell
dotnet build .\tests\pax.BlazorChartJs.pwtests\pax.BlazorChartJs.pwtests.csproj
pwsh .\tests\pax.BlazorChartJs.pwtests\bin\Debug\net10.0\playwright.ps1 install
```

## Fast local run

Run the default regression suite from the repository root:

```powershell
dotnet test .\tests\pax.BlazorChartJs.pwtests\pax.BlazorChartJs.pwtests.csproj
```

The project run settings exclude the large `FullSamples` Chart.js sample gallery category so the default run stays focused on day-to-day regression coverage.

## Full sample gallery run

Run the full sample coverage with a positive NUnit category selection:

```powershell
dotnet test .\tests\pax.BlazorChartJs.pwtests\pax.BlazorChartJs.pwtests.csproj -- NUnit.Where="cat == FullSamples"
```

## External target override

By default the test harness self-hosts the local WASM test app on a loopback HTTP port. To debug against an already running or deployed target, set `PWTESTS_SampleBaseUrl` before the run:

```powershell
$env:PWTESTS_SampleBaseUrl = "https://localhost:7082"
dotnet test .\tests\pax.BlazorChartJs.pwtests\pax.BlazorChartJs.pwtests.csproj
```

Clear that environment variable to return to the self-hosted path.

```powershell
Remove-Item Env:PWTESTS_SampleBaseUrl -ErrorAction SilentlyContinue
```

## Readiness and intermittent failures

Page-title and chart-readiness checks allow up to 30 seconds for cold WASM startup;
they finish as soon as the expected state appears. A title timeout can indicate
that the app has not finished starting, rather than a Chart.js failure.

The event callback tests wait for the initial animation-complete event to reach
Blazor before interacting with the chart. Chart registration alone is too early:
animation events can overwrite a click event in the sample's shared latest-event
display. Keep this readiness check when adding interaction tests.
