<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapTimerConsumer.html, scaricata il 2026-11-12 -->

# Interface IHeatmapTimerConsumer

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability: receive periodic timer ticks. Most indicators do
not need this; only opt in if the indicator must do work on a wall clock
rather than in response to incoming data — for example, to expire stale
state at session boundaries when no trade tick has arrived to wake the
indicator up.

Added in ATAS 8.0.15.

```
public interface IHeatmapTimerConsumer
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

### ProcessTimerAsync(HeatmapIndicatorTimerTick, CancellationToken)

 Handles one timer tick. The platform raises ticks from its periodic UI timer, except while the live heatmap
is stopped, and calls this method on the instance's own task, serialised with the other callbacks.

```
ValueTask ProcessTimerAsync(HeatmapIndicatorTimerTick tick, CancellationToken cancellationToken)
```

#### Parameters

**`tick` [HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)**

 The tick; [TimestampNanos](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md#OFT_Rendering_Heatmap_HeatmapIndicatorTimerTick_TimestampNanos) is the UTC wall-clock time when the tick was raised, in nanoseconds since the Unix epoch.

**`cancellationToken` CancellationToken**

 Cancelled when the per-call timeout expires or the instance is shut down.

#### Returns

**ValueTask**

 A task that completes when the tick has been handled.
