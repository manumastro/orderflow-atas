<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapVisualState.html, scaricata il 2026-11-12 -->

# Interface IHeatmapVisualState

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Persistent visual state owned by a single indicator instance and read
by the renderer at frame rate. Created by the platform from the
indicator's [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md) and bound to the
indicator via [State](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_State); the same
reference is valid for the entire lifetime of the runner. Resets
(instrument switch, explicit `RequestStateResetAsync`) clear the
content of every series but do NOT replace the state instance.

Mutation goes through [BeginUpdate()](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_BeginUpdate); reads from the renderer
are wait-free over the front-committed portion of every series. The
detailed contract — including the front/back buffer model, the
chunked append-only storage, lease exclusivity, and the version
counter — is documented in `docs/Heatmap/HeatmapIndicatorsDesign.md`.

Added in ATAS 8.0.15.

```
public interface IHeatmapVisualState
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

## Properties

### Descriptor

 The owning descriptor — the same reference passed to the platform via [Descriptor](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_Descriptor).

```
HeatmapIndicatorDescriptor Descriptor { get; }
```

#### Property Value

**[HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

### Version

 Monotonic counter bumped by exactly one for every commit
(System.IDisposable.Dispose() of the [IHeatmapVisualStateLease](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md)) that produced at
least one mutation. The renderer compares the cached version against
this property per frame; a change indicates new data to upload.
Read with `Volatile.Read` semantics — safe from any thread.

```
long Version { get; }
```

#### Property Value

**long**

### Visuals

 The visuals declared by the descriptor. Schema is fixed at
construction time; this collection never gains or loses entries
during the state's lifetime. Each visual exposes its series in
the same fixed order as the descriptor declared them.

```
IReadOnlyList Visuals { get; }
```

#### Property Value

**IReadOnlyList**

## Methods

### BeginUpdate()

 Acquire the exclusive write lease. Throws
System.InvalidOperationException synchronously if a previous
lease has not yet been disposed — there is no queueing. Authors
dispose the returned lease (typically with a `using` statement);
disposal commits the back-stage to the front and bumps
[Version](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_Version) if any mutation occurred.

```
IHeatmapVisualStateLease BeginUpdate()
```

#### Returns

**[IHeatmapVisualStateLease](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md)**
