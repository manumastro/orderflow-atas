<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.IHeatmapIndicatorWarmupHost.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicatorWarmupHost

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Contract supplied by the heatmap host (typically the heatmap view-model)
that lets the controller pull a fresh warm-up bundle whenever it needs
one. The controller never invents a
[HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md) or an
[IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md) on its own — it cannot, since
it does not know the active instrument, the heatmap data range, or the
cache locations.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicatorWarmupHost
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### PrepareWarmupAsync(CancellationToken)

 Build a fresh warm-up bundle (request + data sources) for the
current host state. Returns null when there is nothing to warm up
(no active instrument, no resolvable time range, etc.); the
controller treats null as a no-op for that warm-up attempt and
leaves any previous successful state in place.

Called by the controller on
`HeatmapIndicatorsController.WarmUpAllAsync`,
`HeatmapIndicatorsController.WarmUpInstanceAsync`, and
`IHeatmapIndicatorRuntime.RequestReWarmAsync`.

The returned bundle's [IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md) must
remain usable for the duration of the warm-up call; the controller
does not cache it across calls.

Concurrency: implementations must be safe to call concurrently.
Bulk warm-up (`WarmUpAllAsync`) is coalesced inside the
controller, but per-instance re-warm (`RequestReWarmAsync`) is
per-runner and runs in parallel with the bulk path. The host therefore
must not assume that `PrepareWarmupAsync` calls are serialised.

```
ValueTask PrepareWarmupAsync(CancellationToken cancellationToken)
```

#### Parameters

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**
