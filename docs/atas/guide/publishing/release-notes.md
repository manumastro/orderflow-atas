<!-- Fonte: https://docs.atas.net/md/en/publishing/release-notes.md, scaricata il 2026-11-12 -->

# Release notes and migration

An extension built against one version of the ATAS SDK keeps working in later versions of the platform as long as
the members it uses still exist. When a member is removed or its signature changes, the extension still loads, but
the method that uses the member fails at run time with `MissingMethodException` (or `TypeLoadException` for a
changed base type). Rebuilding against the assemblies of the new version turns that into a compile error you can fix.

This page lists such changes by platform version. It does not list additions: new members appear in the
[API reference](../../api/index.md). Build against the assemblies of the oldest platform version your users run,
usually the stable one ([Project setup](../getting-started/project-setup.md)).

The versions are platform lines: 8.0.15 is every 8.0.15.x build, of the classic ATAS and of ATAS X. The tables
describe the classic API (`net10.0-windows`), the one an extension is built against; ATAS X loads the same DLL after
converting its Windows types ([ATAS X and macOS](atas-x.md)).

## 8.0.16 (in development)

Changes since the latest 8.0.15.

### Indicators

| Change | What to do |
|---|---|
| `ExtendedIndicator.DenyCalculationTimeFrameChange` and the virtual `OnDenyCalculationTimeFrameChangeChanged` are removed. Calculation on another timeframe is now opt-in: it is off unless the indicator enables it. | An indicator that can be calculated on a higher timeframe sets [SupportsCalculationTimeFrame](../../api/ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SupportsCalculationTimeFrame) to `true` in its constructor. An indicator that used to deny the change needs nothing. |

### Heatmap indicators

| Change | What to do |
|---|---|
| [HeatmapIndicatorVisualStyle](../../api/OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md) has a new `TextColor` parameter, second in the list. Positional arguments after `Color` now land on the wrong parameter. | Pass the optional parameters by name: `new HeatmapIndicatorVisualStyle(Color: "#2196F3", Thickness: 2)`. |

### Built-in indicators

| Change | What to do |
|---|---|
| The volume thresholds of BarsPattern, BarVolumeFilter, ClusterSearch, Delta and DOM are [VolumeFilter](../../api/ATAS.Indicators.VolumeFilter.md) instead of `Filter`: a threshold can be set in money. | Code that reads these settings of a built-in indicator uses `VolumeFilter`. |
| The `LevelSettings` constructor of OHLC Plus has new parameters (the text color). | Rebuild; pass the optional parameters by name. |

### Connectors

* [IMarketDepthHistoryProvider.GetMarketDepthHistoryAsync](../../api/ATAS.DataFeedsCore.IMarketDepthHistoryProvider.md) has a
  new `granularitySeconds` parameter before the cancellation token.
* `ConnectionStateEventArgs` has a new optional `error` constructor parameter.
* The market depth managers (`IDomManager` and its implementations): `All`, `Asks` and `Bids` return allocation-free
  views instead of `IEnumerable<T>` (they still support `foreach`), `SyncRoot` is a `System.Threading.Lock`, and
  `CloneState` is removed.

### Outside the documented API

Public types that the API reference does not describe changed as well: the `SessionServer` namespace of
ATAS.DataFeedsCore is removed, `SubscriptionManager.Get` returns a struct, the network pipeline types of
`Utils.Common.Network.Pipelines` changed, the heatmap recording helpers of OFT.Rendering changed their signatures,
and the ATM strategy extensions `GetStopLoss`/`GetTakeProfit` with a `PriceUnitTypes` argument are removed.

## From 7.0.9 (stable) to 8.x

The stable 7.0.9 targets .NET 8 (`net8.0-windows`), the 8.x platform .NET 10 (`net10.0-windows`). Rebuild the
extension against the assemblies of the version you target.

### Indicators

| Change | What to do |
|---|---|
| [CumulativeTradesRequest](../../api/ATAS.Indicators.CumulativeTradesRequest.md)`.GetDataForParticularDate` is read-only. | Create the request for one date with the `CumulativeTradesRequest(DateTime date)` constructor. |
| `IIndicatorDataProvider.AddAlert(soundFile, instrument, message, background, foreground)` is replaced by an overload with an optional `time`. | Rebuild. Calls through the indicator's own `AddAlert` are not affected. |
| Built-in BarTimer: the `Location` enum has a new first value, `Price`, so the numeric values of the others moved by one; `Size`, `OffsetX`, `OffsetY`, `BackGroundColor` and `TextColor` changed type. Built-in ActiveVolume: `Filter` changed type. | Code that uses these settings of the built-in indicators: use the names, not the numbers, of `Location`, and rebuild. |

### Rendering

* `RenderContext.Flush` is removed (it was `protected internal`; only a custom render context is affected).
* `GDIPlusExtensions.ToPen` is removed.

### Connectors

* The connector settings base types `BaseConnectorSettings<T>` (namespace `OFT.Core`),
  `BaseMarketDataOnlyConnectorSettings<T>` and `BasketConnectorSettings<,>` are no longer in ATAS.DataFeedsCore, and the
  `BasketConnector` constructor changed.
* `Order.ExtendedOptionsJson` is removed: use the typed [Order.ExtendedOptions](../../api/ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtendedOptions)
  (or `ExtendedOptionsFlags`).
* The trading statistics groups return parameters, not numbers: `Long`, `Short` and `Total` of
  `IStatisticsParameterGroup` are [IStatisticsParameter](../../api/ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md) with a
  `Value`.
* `SimpleMessageQueue` and `MultiConnectorMessageQueue` have another base type, and `RebateResult.WrongBroker` and
  `WrongBrokerRefCode` are removed.
* Connector and statistics interfaces gained members (for example `IDataFeedConnector.IsSupportedCfd`): a class that
  implements them has to add the new members.

### Outside the documented API

The network sessions and serializers of `Utils.Common.Network` moved from `byte[]` to other buffer types,
`AsyncQueue.Pause`/`Continue` and `BaseThreadQueue.TryProcessHeartbeat` are removed, and so are
`StringExtensions.IsAlphaVersion`/`IsBetaVersion`.
