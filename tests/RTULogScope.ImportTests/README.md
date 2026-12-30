# RTULogScope import regression

Run with the .NET 8 SDK:

```sh
dotnet run --project tests/RTULogScope.ImportTests/RTULogScope.ImportTests.csproj --configuration Release
```

This cross-platform console test compiles the actual CSV/NDJSON loaders, graph view model, and measurement selector against the same Newtonsoft.Json and OxyPlot package versions as the desktop application. Only the WPF message box is replaced to capture errors without a window. The tests validate selected graph series values under the Slovak culture. Physical Modbus devices, firmware, the WPF window and rendering are not tested.
