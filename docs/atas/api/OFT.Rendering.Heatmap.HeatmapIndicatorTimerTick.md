<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorTimerTick

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 A periodic timer tick passed to `IHeatmapTimerConsumer.ProcessTimerAsync` (ATAS.Indicators). The heatmap
raises it from its UI timer while it has indicator instances, and not while a live heatmap is stopped.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorTimerTick
```

**Inheritance**

 object

 HeatmapIndicatorTimerTick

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

### HeatmapIndicatorTimerTick()

```
public HeatmapIndicatorTimerTick()
```

## Properties

### Time

 UTC time derived from [TimestampNanos](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md#OFT_Rendering_Heatmap_HeatmapIndicatorTimerTick_TimestampNanos); convenience for code that needs a System.DateTime.

```
public DateTime Time { get; }
```

#### Property Value

**DateTime**

### TimestampNanos

 The UTC wall-clock time when the tick was raised, in nanoseconds since the Unix epoch.

```
public required long TimestampNanos { get; init; }
```

#### Property Value

**long**

## Methods

### Equals(HeatmapIndicatorTimerTick?)

```
public bool Equals(HeatmapIndicatorTimerTick? other)
```

#### Parameters

**`other` [HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)**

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

### operator ==(HeatmapIndicatorTimerTick?, HeatmapIndicatorTimerTick?)

```
public static bool operator ==(HeatmapIndicatorTimerTick? left, HeatmapIndicatorTimerTick? right)
```

#### Parameters

**`left` [HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)**

**`right` [HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorTimerTick?, HeatmapIndicatorTimerTick?)

```
public static bool operator !=(HeatmapIndicatorTimerTick? left, HeatmapIndicatorTimerTick? right)
```

#### Parameters

**`left` [HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)**

**`right` [HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)**

#### Returns

**bool**
