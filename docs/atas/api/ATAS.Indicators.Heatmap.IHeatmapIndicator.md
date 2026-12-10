<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapIndicator.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Non-generic runtime contract used by the platform, catalogue, and
controller. Indicator authors should derive from
[HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md) instead of implementing this
interface directly.

New here? Read `Indicators/Heatmap/README.md` first — it contains a
five-minute quickstart, the lifecycle reference, the threading
contract, and pointers to working reference indicators. The full
architecture is documented in `docs/Heatmap/HeatmapIndicatorsDesign.md`.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicator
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

## Remarks

Per-instance threading. The platform serialises every call on a
single instance — at most one of [ConfigureAsync(object, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_ConfigureAsync_System_Object_System_Threading_CancellationToken_),
[OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_OnStateResetNotificationAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_), the warm-up call from
[WarmUpAsync(HeatmapIndicatorWarmupRequest, IHeatmapIndicatorDataSources, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.md#ATAS_Indicators_Heatmap_IHeatmapWarmupIndicator_WarmUpAsync_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_OFT_Rendering_Heatmap_IHeatmapIndicatorDataSources_System_Threading_CancellationToken_), the consumer calls
([ProcessTicksAsync(HeatmapTickBatch, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md#ATAS_Indicators_Heatmap_IHeatmapTradeTickConsumer_ProcessTicksAsync_OFT_Rendering_Heatmap_HeatmapTickBatch_System_Threading_CancellationToken_),
[ProcessProfileAsync(HeatmapMarketProfileSnapshot, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md#ATAS_Indicators_Heatmap_IHeatmapProfileConsumer_ProcessProfileAsync_OFT_Rendering_Heatmap_HeatmapMarketProfileSnapshot_System_Threading_CancellationToken_),
[ProcessTimerAsync(HeatmapIndicatorTimerTick, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapTimerConsumer.md#ATAS_Indicators_Heatmap_IHeatmapTimerConsumer_ProcessTimerAsync_OFT_Rendering_Heatmap_HeatmapIndicatorTimerTick_System_Threading_CancellationToken_)) is in flight
for a given instance. Authors do NOT need to lock for these methods to
coordinate against each other. The platform may invoke methods on
different instances concurrently, so static state shared between
instances still needs the author's protection.

State mutation. Indicators publish their visuals by mutating
[State](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_State) under a lease — see
[BeginUpdate()](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_BeginUpdate). The renderer reads
`State` directly at frame rate; the platform never asks the
indicator for a snapshot synchronously.

Cancellation. Each call carries a System.Threading.CancellationToken
that fires at the platform's per-call timeout. Implementers MUST
honour cancellation — hangs that ignore it are treated as fatal for
the instance and cannot be recovered.

Unhandled exceptions. If any lifecycle or capability method
throws an exception that is not System.OperationCanceledException
triggered by the supplied token, the supervisor logs and transitions
the runner to `HeatmapIndicatorSnapshotState.Failed`; further
callbacks stop being dispatched until the host removes and re-adds
the instance.

## Properties

### Descriptor

 Static type-level metadata. Identifies the indicator type, declares
its placement (overlay vs sub-panel), visual roles, and series shape.
Must not change between calls.

```
HeatmapIndicatorDescriptor Descriptor { get; }
```

#### Property Value

**[HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

### SettingsType

 CLR type of the settings DTO this indicator accepts. Used by the
catalogue to materialise persisted settings into the right shape
before calling [ConfigureAsync(object, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_ConfigureAsync_System_Object_System_Threading_CancellationToken_).

```
Type SettingsType { get; }
```

#### Property Value

**Type**

### State

 Persistent visual state read by the renderer. Created by the
platform from [Descriptor](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_Descriptor) at instance construction
time; the same reference is returned for the entire instance
lifetime. Resets clear content but never replace the reference.

```
IHeatmapVisualState State { get; }
```

#### Property Value

**[IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md)**

## Methods

### ConfigureAsync(object, CancellationToken)

 Apply user-edited settings. The runtime type of `settings` must be assignable to [SettingsType](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_SettingsType).

```
ValueTask ConfigureAsync(object settings, CancellationToken cancellationToken)
```

#### Parameters

**`settings` object**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)

 Notify the indicator that the platform has cleared [State](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_State).
Called when the active context changes (instrument, session, time
zone) or when the indicator itself called
[RequestStateResetAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestStateResetAsync_System_String_System_Threading_CancellationToken_).

The notification is informational — the front buffer is already
blank when this method is invoked. The indicator does NOT mutate
state from inside this callback; it simply notes the reset and
repopulates state from inside the next data callback (warm-up or
process-ticks).

```
ValueTask OnStateResetNotificationAsync(IHeatmapIndicatorContext context, IHeatmapIndicatorRuntime runtime, CancellationToken cancellationToken)
```

#### Parameters

**`context` [IHeatmapIndicatorContext](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md)**

**`runtime` [IHeatmapIndicatorRuntime](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md)**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**
