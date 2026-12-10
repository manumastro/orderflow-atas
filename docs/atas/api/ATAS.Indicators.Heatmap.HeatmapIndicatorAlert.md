<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorAlert

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Payload for [RaiseAlertAsync(HeatmapIndicatorAlert, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RaiseAlertAsync_ATAS_Indicators_Heatmap_HeatmapIndicatorAlert_System_Threading_CancellationToken_). Colors are
renderer-neutral hex strings (#AARRGGBB / #RRGGBB) like the rest of the heatmap
indicator payloads; null colors fall back to the alert window defaults.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorAlert
```

**Inheritance**

 object

 HeatmapIndicatorAlert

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

### HeatmapIndicatorAlert()

```
public HeatmapIndicatorAlert()
```

## Properties

### BackgroundHex

 Alert row background, hex; null for default.

```
public string? BackgroundHex { get; init; }
```

#### Property Value

**string**

### ForegroundHex

 Alert row foreground, hex; null for default.

```
public string? ForegroundHex { get; init; }
```

#### Property Value

**string**

### Message

 User-facing alert text.

```
public required string Message { get; init; }
```

#### Property Value

**string**

### SoundFile

 Internal sound name (file name without extension) to play; null for silent.

```
public string? SoundFile { get; init; }
```

#### Property Value

**string**

## Methods

### Equals(HeatmapIndicatorAlert?)

```
public bool Equals(HeatmapIndicatorAlert? other)
```

#### Parameters

**`other` [HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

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

### operator ==(HeatmapIndicatorAlert?, HeatmapIndicatorAlert?)

```
public static bool operator ==(HeatmapIndicatorAlert? left, HeatmapIndicatorAlert? right)
```

#### Parameters

**`left` [HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

**`right` [HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorAlert?, HeatmapIndicatorAlert?)

```
public static bool operator !=(HeatmapIndicatorAlert? left, HeatmapIndicatorAlert? right)
```

#### Parameters

**`left` [HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

**`right` [HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

#### Returns

**bool**
