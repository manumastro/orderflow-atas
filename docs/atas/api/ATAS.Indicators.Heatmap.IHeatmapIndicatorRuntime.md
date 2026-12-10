<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicatorRuntime

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Runtime handle the platform passes to indicators at warm-up / reset
time. Lets the indicator drive its own re-warm or full state reset
from any of its async methods. The handle is rebound on every reset,
so indicators MUST NOT retain a runtime reference across
[OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_OnStateResetNotificationAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_) calls.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicatorRuntime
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

### RaiseAlertAsync(HeatmapIndicatorAlert, CancellationToken)

 Raise a user-facing alert (alerts window entry + sound/notification per
the user's alert settings) on behalf of this indicator instance. The
host decides how to route it — the heatmap forwards to the platform
alert provider with the panel's identity attached. The default
implementation ignores the alert so runtime hosts that predate this
capability (tests, custom harnesses) keep compiling and working.

```
ValueTask RaiseAlertAsync(HeatmapIndicatorAlert alert, CancellationToken cancellationToken)
```

#### Parameters

**`alert` [HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### RequestReWarmAsync(string, CancellationToken)

 Ask the platform to re-issue [WarmUpAsync(HeatmapIndicatorWarmupRequest, IHeatmapIndicatorDataSources, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.md#ATAS_Indicators_Heatmap_IHeatmapWarmupIndicator_WarmUpAsync_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_OFT_Rendering_Heatmap_IHeatmapIndicatorDataSources_System_Threading_CancellationToken_)
for this instance. The controller pulls a fresh
[HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md) from the
[IHeatmapIndicatorWarmupHost](OFT.Rendering.Heatmap.IHeatmapIndicatorWarmupHost.md) and queues a warm-up work
item on the instance's own channel (serialised against any in-flight
call; observes the supervisor's per-call timeout).

```
ValueTask RequestReWarmAsync(string reason, CancellationToken cancellationToken)
```

#### Parameters

**`reason` string**

 Free-form diagnostic string describing why the indicator wants to
re-warm. Surfaced in logs when the warm-up host has nothing to
produce.

**`cancellationToken` CancellationToken**

 Cancels the re-warm request.

#### Returns

**ValueTask**

### RequestStateResetAsync(string, CancellationToken)

 Ask the platform to perform a full state reset. The platform clears
every series in the indicator's [State](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_State)
(front and back), then calls
[OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_OnStateResetNotificationAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_), then
queues the next warm-up + tick callbacks. Use only when settings or
ingestion state changed in a way that invalidates everything;
for a background rebuild that should not blank the front, take a
lease and call `Clear()` + refill in the same lease (see
`HeatmapIndicatorsDesign.md` §5.2).

```
ValueTask RequestStateResetAsync(string reason, CancellationToken cancellationToken)
```

#### Parameters

**`reason` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**
