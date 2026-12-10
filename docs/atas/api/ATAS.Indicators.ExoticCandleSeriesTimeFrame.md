<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ExoticCandleSeriesTimeFrame.html, scaricata il 2026-11-12 -->

# Class ExoticCandleSeriesTimeFrame

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 An exotic candle series timeframe. Create instances via the factory methods.
Kept separate from [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md): these types carry extra
parameters, and the common struct stays two-field forever.

Added in ATAS 8.0.15.

```
public sealed class ExoticCandleSeriesTimeFrame
```

**Inheritance**

 object

 ExoticCandleSeriesTimeFrame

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

### Probe

 ReversalX probe value.

```
public int Probe { get; }
```

#### Property Value

**int**

### TickReversal

 RangeUS tick reversal.

```
public int TickReversal { get; }
```

#### Property Value

**int**

### TickTrend

 RangeUS tick trend.

```
public int TickTrend { get; }
```

#### Property Value

**int**

### Type

 The aggregation type.

```
public CandleSeriesExoticType Type { get; }
```

#### Property Value

**[CandleSeriesExoticType](ATAS.Indicators.CandleSeriesExoticType.md)**

### Value

 The primary parameter: range ticks for RangeX/XV/Z, open offset for RangeUS,
reversal value for ReversalX.

```
public int Value { get; }
```

#### Property Value

**int**

## Methods

### RangeUS(int, int, int)

 Creates a [RangeUS](ATAS.Indicators.CandleSeriesExoticType.md#ATAS_Indicators_CandleSeriesExoticType_RangeUS) timeframe.

```
public static ExoticCandleSeriesTimeFrame RangeUS(int openOffset, int tickTrend, int tickReversal)
```

#### Parameters

**`openOffset` int**

 The open offset in ticks: after a session break the first candle opens at a price (in ticks) that is a
multiple of this value; `0` opens at the first trade. Must not be negative.

**`tickTrend` int**

 The move in ticks beyond the previous close, in the previous candle's direction, that closes a candle; must be positive.

**`tickReversal` int**

 The move in ticks beyond the previous close, against the previous candle's direction, that closes a candle; must be positive.

#### Returns

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `openOffset` is negative, or `tickTrend` or `tickReversal` is zero or negative.

### RangeX(int)

 Creates a [RangeX](ATAS.Indicators.CandleSeriesExoticType.md#ATAS_Indicators_CandleSeriesExoticType_RangeX) timeframe.

```
public static ExoticCandleSeriesTimeFrame RangeX(int ticks)
```

#### Parameters

**`ticks` int**

 The range in ticks; must be positive.

#### Returns

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `ticks` is zero or negative.

### RangeXV(int)

 Creates a [RangeXV](ATAS.Indicators.CandleSeriesExoticType.md#ATAS_Indicators_CandleSeriesExoticType_RangeXV) timeframe.

```
public static ExoticCandleSeriesTimeFrame RangeXV(int ticks)
```

#### Parameters

**`ticks` int**

 The range in ticks; must be positive.

#### Returns

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `ticks` is zero or negative.

### RangeZ(int)

 Creates a [RangeZ](ATAS.Indicators.CandleSeriesExoticType.md#ATAS_Indicators_CandleSeriesExoticType_RangeZ) timeframe.

```
public static ExoticCandleSeriesTimeFrame RangeZ(int ticks)
```

#### Parameters

**`ticks` int**

 The range in ticks; must be positive.

#### Returns

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `ticks` is zero or negative.

### ReversalX(int, int)

 Creates a [ReversalX](ATAS.Indicators.CandleSeriesExoticType.md#ATAS_Indicators_CandleSeriesExoticType_ReversalX) timeframe.

```
public static ExoticCandleSeriesTimeFrame ReversalX(int value, int probe)
```

#### Parameters

**`value` int**

 The reversal in ticks: a candle closes when price retraces this many ticks from its high (rising candle)
or low (falling candle). Must be positive.

**`probe` int**

 The minimum high-low range in ticks a candle must reach before it can close on a reversal; must not be negative.

#### Returns

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `value` is zero or negative, or `probe` is negative.

### ToString()

 Returns a short display name of the timeframe.

```
public override string ToString()
```

#### Returns

**string**

 The type and its parameters, e.g. `RangeX 10`, `RangeUS 4/2/6` (open offset/tick trend/tick reversal)
or `ReversalX 10/7` (value/probe).
