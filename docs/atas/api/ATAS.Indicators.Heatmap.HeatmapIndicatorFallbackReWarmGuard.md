<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorFallbackReWarmGuard

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 State holder for indicators whose calculation is anchored at the real data
start (e.g. CVD `FromDataStart`, VWAP `FromDataStart`) and may
receive a fallback-range warm-up before the host knows the real data start.
Encapsulates the latch protocol so the indicator does not have to track
three flags and an inline check by hand.

Usage:

- Construct once per instance, typically as a readonly field.
- Call [Reset()](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_Reset) from `ResetAsync`.
- Call [OnWarmedUp(HeatmapIndicatorWarmupRequest)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_OnWarmedUp_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_) from `WarmUpAsync` with the
incoming request — the guard captures [IsFallbackRange](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_IsFallbackRange)
and re-arms the latch.
- Call [ShouldRequestReWarm(HeatmapTickBatch)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_ShouldRequestReWarm_OFT_Rendering_Heatmap_HeatmapTickBatch_) from `ProcessTicksAsync`
after processing the batch; if it returns `true`, await
[RequestReWarmAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestReWarmAsync_System_String_System_Threading_CancellationToken_).

The guard latches per warm-up cycle: [ShouldRequestReWarm(HeatmapTickBatch)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_ShouldRequestReWarm_OFT_Rendering_Heatmap_HeatmapTickBatch_)
returns `true` at most once between two [OnWarmedUp(HeatmapIndicatorWarmupRequest)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_OnWarmedUp_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_) calls,
so repeated tick batches do not re-trigger. A fresh warm-up re-arms the
latch for the next fallback episode.

Threading: per-instance, lock-free. The platform serialises calls on a
single indicator instance, which is also the only valid caller of this
guard.

Added in ATAS 8.0.15.

```
public sealed class HeatmapIndicatorFallbackReWarmGuard
```

**Inheritance**

 object

 HeatmapIndicatorFallbackReWarmGuard

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### HeatmapIndicatorFallbackReWarmGuard()

```
public HeatmapIndicatorFallbackReWarmGuard()
```

## Methods

### OnWarmedUp(HeatmapIndicatorWarmupRequest)

 Records a completed warm-up and re-arms the latch: remembers whether the warm-up used a fallback range
([IsFallbackRange](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_IsFallbackRange)) and clears any re-warm already requested.

```
public void OnWarmedUp(HeatmapIndicatorWarmupRequest request)
```

#### Parameters

**`request` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

 The request passed to [WarmUpAsync(HeatmapIndicatorWarmupRequest, IHeatmapIndicatorDataSources, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.md#ATAS_Indicators_Heatmap_IHeatmapWarmupIndicator_WarmUpAsync_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_OFT_Rendering_Heatmap_IHeatmapIndicatorDataSources_System_Threading_CancellationToken_).

### Reset()

 Clears the guard: forgets the last warm-up range and any re-warm already requested.
Call it when the indicator resets its own state, for example from
[OnStateResetCoreAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_OnStateResetCoreAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_).

```
public void Reset()
```

### ShouldRequestReWarm(HeatmapTickBatch)

 Tells whether the indicator should now call [RequestReWarmAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestReWarmAsync_System_String_System_Threading_CancellationToken_):
returns [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) once after a fallback-range warm-up, on the first batch that contains a tick
with a positive timestamp, and [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) otherwise until the next [OnWarmedUp(HeatmapIndicatorWarmupRequest)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_OnWarmedUp_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_).

```
public bool ShouldRequestReWarm(HeatmapTickBatch ticks)
```

#### Parameters

**`ticks` [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md)**

 The batch passed to [ProcessTicksAsync(HeatmapTickBatch, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md#ATAS_Indicators_Heatmap_IHeatmapTradeTickConsumer_ProcessTicksAsync_OFT_Rendering_Heatmap_HeatmapTickBatch_System_Threading_CancellationToken_).

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when a re-warm should be requested; otherwise [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).
