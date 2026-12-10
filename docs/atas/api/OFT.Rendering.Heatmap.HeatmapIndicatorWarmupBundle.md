<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorWarmupBundle

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Pair of [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md) + data sources
returned by [PrepareWarmupAsync(CancellationToken)](OFT.Rendering.Heatmap.IHeatmapIndicatorWarmupHost.md#OFT_Rendering_Heatmap_IHeatmapIndicatorWarmupHost_PrepareWarmupAsync_System_Threading_CancellationToken_).
Per-instance warm-up calls share the same bundle for a single warm-up
attempt; the controller does not cache it across attempts.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorWarmupBundle
```

**Inheritance**

 object

 HeatmapIndicatorWarmupBundle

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

### HeatmapIndicatorWarmupBundle(HeatmapIndicatorWarmupRequest, IHeatmapIndicatorDataSources)

 Pair of [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md) + data sources
returned by [PrepareWarmupAsync(CancellationToken)](OFT.Rendering.Heatmap.IHeatmapIndicatorWarmupHost.md#OFT_Rendering_Heatmap_IHeatmapIndicatorWarmupHost_PrepareWarmupAsync_System_Threading_CancellationToken_).
Per-instance warm-up calls share the same bundle for a single warm-up
attempt; the controller does not cache it across attempts.

```
public HeatmapIndicatorWarmupBundle(HeatmapIndicatorWarmupRequest Request, IHeatmapIndicatorDataSources DataSources)
```

#### Parameters

**`Request` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

**`DataSources` [IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md)**

## Properties

### DataSources

```
public IHeatmapIndicatorDataSources DataSources { get; init; }
```

#### Property Value

**[IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md)**

### Request

```
public HeatmapIndicatorWarmupRequest Request { get; init; }
```

#### Property Value

**[HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

## Methods

### Deconstruct(out HeatmapIndicatorWarmupRequest, out IHeatmapIndicatorDataSources)

```
public void Deconstruct(out HeatmapIndicatorWarmupRequest Request, out IHeatmapIndicatorDataSources DataSources)
```

#### Parameters

**`Request` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

**`DataSources` [IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md)**

### Equals(HeatmapIndicatorWarmupBundle?)

```
public bool Equals(HeatmapIndicatorWarmupBundle? other)
```

#### Parameters

**`other` [HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md)**

#### Returns

**bool**

### Equals(object?)

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

#### Returns

**bool**

### GetHashCode()

```
public override int GetHashCode()
```

#### Returns

**int**

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(HeatmapIndicatorWarmupBundle?, HeatmapIndicatorWarmupBundle?)

```
public static bool operator ==(HeatmapIndicatorWarmupBundle? left, HeatmapIndicatorWarmupBundle? right)
```

#### Parameters

**`left` [HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md)**

**`right` [HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorWarmupBundle?, HeatmapIndicatorWarmupBundle?)

```
public static bool operator !=(HeatmapIndicatorWarmupBundle? left, HeatmapIndicatorWarmupBundle? right)
```

#### Parameters

**`left` [HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md)**

**`right` [HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md)**

#### Returns

**bool**
