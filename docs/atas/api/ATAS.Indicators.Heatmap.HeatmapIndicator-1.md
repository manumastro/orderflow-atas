<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicator-1.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Strongly typed base for indicator authors. Bridges to the non-generic
[IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md) with a single explicit cast, so derived
classes work against typed settings.

Added in ATAS 8.0.15.

```
public abstract class HeatmapIndicator : IHeatmapIndicator where TSettings : class, new()
```

#### Type Parameters

**`TSettings`**

**Inheritance**

 object

 HeatmapIndicator<TSettings>

**Implements**

 [IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md)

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

### HeatmapIndicator()

```
protected HeatmapIndicator()
```

## Properties

### Context

 Most recent context handed in by the platform via
[OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_OnStateResetNotificationAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_). Null
only before the very first reset notification — the platform always
emits a reset before any data callback, so by the time
[ProcessTicksAsync(HeatmapTickBatch, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md#ATAS_Indicators_Heatmap_IHeatmapTradeTickConsumer_ProcessTicksAsync_OFT_Rendering_Heatmap_HeatmapTickBatch_System_Threading_CancellationToken_) /
[WarmUpAsync(HeatmapIndicatorWarmupRequest, IHeatmapIndicatorDataSources, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.md#ATAS_Indicators_Heatmap_IHeatmapWarmupIndicator_WarmUpAsync_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_OFT_Rendering_Heatmap_IHeatmapIndicatorDataSources_System_Threading_CancellationToken_) /
[ProcessProfileAsync(HeatmapMarketProfileSnapshot, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md#ATAS_Indicators_Heatmap_IHeatmapProfileConsumer_ProcessProfileAsync_OFT_Rendering_Heatmap_HeatmapMarketProfileSnapshot_System_Threading_CancellationToken_) fires this
is non-null.

```
protected IHeatmapIndicatorContext? Context { get; }
```

#### Property Value

**[IHeatmapIndicatorContext](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md)**

### Descriptor

 Static type-level metadata. Identifies the indicator type, declares
its placement (overlay vs sub-panel), visual roles, and series shape.
Must not change between calls.

```
public abstract HeatmapIndicatorDescriptor Descriptor { get; }
```

#### Property Value

**[HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

### Runtime

 Most recent runtime handed in by the platform via
[OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_OnStateResetNotificationAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_). Use to
call [RequestReWarmAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestReWarmAsync_System_String_System_Threading_CancellationToken_) /
[RequestStateResetAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestStateResetAsync_System_String_System_Threading_CancellationToken_). The
reference is rebound on every reset, so do not cache it across
reset boundaries — read this property each time.

```
protected IHeatmapIndicatorRuntime? Runtime { get; }
```

#### Property Value

**[IHeatmapIndicatorRuntime](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md)**

### Settings

 Most recent settings DTO applied through [ConfigureAsync(TSettings, CancellationToken)](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_ConfigureAsync__0_System_Threading_CancellationToken_).
The base class assigns this property before invoking the typed
[ConfigureAsync(TSettings, CancellationToken)](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_ConfigureAsync__0_System_Threading_CancellationToken_) override, so
derived indicators can read the current settings directly without
caching them into a private field. Defaults to a fresh
`TSettings` instance until the platform calls
[ConfigureAsync(TSettings, CancellationToken)](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_ConfigureAsync__0_System_Threading_CancellationToken_) for the first time.

```
protected TSettings Settings { get; }
```

#### Property Value

**TSettings**

### SettingsType

 Gets the CLR type of the settings DTO: always `TSettings`.

```
public Type SettingsType { get; }
```

#### Property Value

**Type**

### State

 Persistent visual state. Lazily created on first access from the
indicator's own [Descriptor](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_Descriptor); the platform may
pre-create it via [State](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_State) at
instance construction time so the reference is stable from the
first lifecycle callback onward.

```
public IHeatmapVisualState State { get; }
```

#### Property Value

**[IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md)**

## Methods

### ClearSeries(params HeatmapIndicatorSeriesHandle[])

 Clear a homogeneous set of series under a short-lived state lease.

```
protected void ClearSeries(params HeatmapIndicatorSeriesHandle[] series)
```

#### Parameters

**`series` [HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)[]**

#### Type Parameters

**`TValue`**

### ClearSeries(IHeatmapVisualLease, params HeatmapIndicatorSeriesHandle[])

 Clear a homogeneous set of series inside an existing visual lease.
Useful for rebuilds that clear and refill multiple related series in
one commit.

```
protected static void ClearSeries(IHeatmapVisualLease visualLease, params HeatmapIndicatorSeriesHandle[] series)
```

#### Parameters

**`visualLease` [IHeatmapVisualLease](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md)**

**`series` [HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)[]**

#### Type Parameters

**`TValue`**

### ConfigureAsync(TSettings, CancellationToken)

 Apply user-edited settings. The base class has already stored
`settings` in the inherited [Settings](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_Settings)
property by the time this runs, so the default implementation does
nothing. Override only when the indicator needs to react to a
settings change — e.g. invalidate an accumulator, request a state
reset on calc-mode change, or rebuild visual presentation under a
lease. Implementations do not need to assign the supplied settings
to a private field; read them via [Settings](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_Settings).

```
public virtual ValueTask ConfigureAsync(TSettings settings, CancellationToken cancellationToken)
```

#### Parameters

**`settings` TSettings**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### Describe(string?)

 Begin describing the indicator using metadata from the [HeatmapIndicatorAttribute](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md)
applied to `TSelf`. Authors call this from the static
constructor of the deriving type, which keeps the type id declared exactly
once (in the attribute) and removes the typo-mismatch risk between
discovery metadata and the descriptor.

```
protected static HeatmapIndicatorDescriptorBuilder Describe(string? labelOverride = null) where TSelf : IHeatmapIndicator
```

#### Parameters

**`labelOverride` string**

 When non-null, used as the descriptor label instead of the attribute's
[DisplayName](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md#ATAS_Indicators_Heatmap_HeatmapIndicatorAttribute_DisplayName).

#### Returns

**[HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md)**

#### Type Parameters

**`TSelf`**

### HasValidBuySellVolume(HeatmapTradeTick)

 Common filter for buy/sell volume indicators: timestamp and volume
must be positive and direction must be buy or sell.

```
protected static bool HasValidBuySellVolume(HeatmapTradeTick tick)
```

#### Parameters

**`tick` [HeatmapTradeTick](OFT.Rendering.Heatmap.HeatmapTradeTick.md)**

#### Returns

**bool**

### HasValidTimestampPriceVolume(HeatmapTradeTick)

 Common filter for price/volume indicators: timestamp, price, and volume
must all be positive.

```
protected static bool HasValidTimestampPriceVolume(HeatmapTradeTick tick)
```

#### Parameters

**`tick` [HeatmapTradeTick](OFT.Rendering.Heatmap.HeatmapTradeTick.md)**

#### Returns

**bool**

### OnStateResetCoreAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)

 Override to react to a state-reset notification. The base class has
already saved `context` and `runtime`
into [Context](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_Context) / [Runtime](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_Runtime) by the time this
runs, so most overrides only need to clear their own indicator-internal
accumulators (fields, dictionaries, etc.) and don't need either
argument. The arguments are still surfaced for indicators that want
to drive a re-warm or capture context-derived state synchronously.

```
protected virtual ValueTask OnStateResetCoreAsync(IHeatmapIndicatorContext context, IHeatmapIndicatorRuntime runtime, CancellationToken cancellationToken)
```

#### Parameters

**`context` [IHeatmapIndicatorContext](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md)**

**`runtime` [IHeatmapIndicatorRuntime](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md)**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### OrderedTicks(HeatmapTickBatch)

 Return eligible ticks from a pooled batch ordered by timestamp. The
returned list is detached from the batch and may be kept after the
callback returns.

```
protected static List OrderedTicks(HeatmapTickBatch ticks)
```

#### Parameters

**`ticks` [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md)**

#### Returns

**List**

### OrderedTicks(HeatmapTickBatch, Predicate)

 Return eligible ticks from a pooled batch ordered by timestamp. The
returned list is detached from the batch and may be kept after the
callback returns.

```
protected static List OrderedTicks(HeatmapTickBatch ticks, Predicate predicate)
```

#### Parameters

**`ticks` [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md)**

**`predicate` Predicate**

#### Returns

**List**

### OrderedTicks(IEnumerable)

 Return eligible ticks from an enumerable ordered by timestamp.

```
protected static List OrderedTicks(IEnumerable ticks)
```

#### Parameters

**`ticks` IEnumerable**

#### Returns

**List**

### OrderedTicks(IEnumerable, Predicate)

 Return eligible ticks from an enumerable ordered by timestamp.

```
protected static List OrderedTicks(IEnumerable ticks, Predicate predicate)
```

#### Parameters

**`ticks` IEnumerable**

**`predicate` Predicate**

#### Returns

**List**

### UpdateSeries(HeatmapIndicatorSeriesHandle, Action>)

 Mutate one series under a short-lived state lease. Use this for
simple append/clear/trim operations where the visual style and
presentation do not need to change in the same transaction.

```
protected void UpdateSeries(HeatmapIndicatorSeriesHandle series, Action> update)
```

#### Parameters

**`series` [HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)**

**`update` Action>**

#### Type Parameters

**`TValue`**

### UpdateVisual(HeatmapIndicatorVisualHandle, Action)

 Mutate one visual under a short-lived state lease. Use this for
style/presentation-only updates or when a callback needs one visual
lease and no cross-visual coordination.

```
protected void UpdateVisual(HeatmapIndicatorVisualHandle visual, Action update)
```

#### Parameters

**`visual` [HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

**`update` Action**
