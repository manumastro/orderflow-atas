<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.html, scaricata il 2026-11-12 -->

# Class HeatmapMarketProfileSnapshot

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Point-in-time values of the instrument's market profile for one period, delivered to heatmap indicators.
All price members are prices, not tick indexes.

Added in ATAS 8.0.15.

```
public sealed record HeatmapMarketProfileSnapshot
```

**Inheritance**

 object

 HeatmapMarketProfileSnapshot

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

### HeatmapMarketProfileSnapshot()

```
public HeatmapMarketProfileSnapshot()
```

## Properties

### Close

 Last price of the period.

```
public required decimal Close { get; init; }
```

#### Property Value

**decimal**

### Delta

 Delta of the period: buy volume minus sell volume.

```
public required decimal Delta { get; init; }
```

#### Property Value

**decimal**

### High

 Highest price of the period.

```
public required decimal High { get; init; }
```

#### Property Value

**decimal**

### Low

 Lowest price of the period.

```
public required decimal Low { get; init; }
```

#### Property Value

**decimal**

### Open

 Opening price of the period.

```
public required decimal Open { get; init; }
```

#### Property Value

**decimal**

### Period

 Period the profile covers.

```
public required HeatmapProfilePeriod Period { get; init; }
```

#### Property Value

**[HeatmapProfilePeriod](OFT.Rendering.Heatmap.HeatmapProfilePeriod.md)**

### Poc

 Point of control: the price with the largest traded volume in the period.

```
public required decimal Poc { get; init; }
```

#### Property Value

**decimal**

### TimestampNanos

 Time of the profile's last update in nanoseconds since the Unix epoch.

```
public required long TimestampNanos { get; init; }
```

#### Property Value

**long**

### ValueAreaHigh

 Upper boundary of the value area of the period.

```
public required decimal ValueAreaHigh { get; init; }
```

#### Property Value

**decimal**

### ValueAreaLow

 Lower boundary of the value area of the period.

```
public required decimal ValueAreaLow { get; init; }
```

#### Property Value

**decimal**

### Vwap

 Volume-weighted average price of the period.

```
public required decimal Vwap { get; init; }
```

#### Property Value

**decimal**

## Methods

### Equals(HeatmapMarketProfileSnapshot?)

```
public bool Equals(HeatmapMarketProfileSnapshot? other)
```

#### Parameters

**`other` [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)**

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

### operator ==(HeatmapMarketProfileSnapshot?, HeatmapMarketProfileSnapshot?)

```
public static bool operator ==(HeatmapMarketProfileSnapshot? left, HeatmapMarketProfileSnapshot? right)
```

#### Parameters

**`left` [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)**

**`right` [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)**

#### Returns

**bool**

### operator !=(HeatmapMarketProfileSnapshot?, HeatmapMarketProfileSnapshot?)

```
public static bool operator !=(HeatmapMarketProfileSnapshot? left, HeatmapMarketProfileSnapshot? right)
```

#### Parameters

**`left` [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)**

**`right` [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)**

#### Returns

**bool**
