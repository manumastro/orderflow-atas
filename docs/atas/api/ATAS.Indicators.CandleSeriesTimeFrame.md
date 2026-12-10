<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandleSeriesTimeFrame.html, scaricata il 2026-11-12 -->

# Struct CandleSeriesTimeFrame

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A candle series timeframe: aggregation type plus its numeric parameter
(minutes, seconds, ticks, lots or price-range ticks depending on the type).
Create instances via the factory methods.

Added in ATAS 8.0.15.

```
public readonly struct CandleSeriesTimeFrame
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Chart

 The "same as chart" sentinel used by [CalculationTimeFrame](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CalculationTimeFrame):
the indicator calculates on the chart's own series (default behavior).

```
public static CandleSeriesTimeFrame Chart { get; }
```

#### Property Value

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

### IsChart

 True for the "same as chart" sentinel ([Chart](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Chart), the default value):
no fixed timeframe of its own, the consumer substitutes the chart's series.

```
[Browsable(false)]
public bool IsChart { get; }
```

#### Property Value

**bool**

### PeriodType

 The aggregation type.

```
[Browsable(false)]
public CandleSeriesPeriodType PeriodType { get; }
```

#### Property Value

**[CandleSeriesPeriodType](ATAS.Indicators.CandleSeriesPeriodType.md)**

### TimeBasedDuration

 The bar duration for time-based aggregation types (Minutes, Seconds, Daily, Weekly);
[null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for the [Chart](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Chart) sentinel and for event-based types
(ticks, volume, delta, range, renko), whose bar duration is not fixed.

```
[Browsable(false)]
public TimeSpan? TimeBasedDuration { get; }
```

#### Property Value

**TimeSpan?**

### Value

 The aggregation parameter: minutes, seconds, ticks, lots or range/renko ticks.
1 for [Daily](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Daily) and [Weekly](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Weekly).

```
[Browsable(false)]
public int Value { get; }
```

#### Property Value

**int**

## Methods

### Daily()

 Creates the [Daily](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Daily) timeframe.

```
public static CandleSeriesTimeFrame Daily()
```

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

### Delta(int)

 Creates a [Delta](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Delta) timeframe.

```
public static CandleSeriesTimeFrame Delta(int delta)
```

#### Parameters

**`delta` int**

 The absolute delta at which a candle closes; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `delta` is zero or negative.

### Equals(CandleSeriesTimeFrame)

```
public bool Equals(CandleSeriesTimeFrame other)
```

#### Parameters

**`other` [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

#### Returns

**bool**

### Equals(object)

```
public override bool Equals(object obj)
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

### Hours(int)

 Creates an hourly timeframe, stored as [Minutes](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Minutes) with `hours * 60` minutes.

```
public static CandleSeriesTimeFrame Hours(int hours)
```

#### Parameters

**`hours` int**

 The candle duration in hours; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `hours` is zero or negative.

**OverflowException**

 The number of minutes does not fit in int.

### Minutes(int)

 Creates a [Minutes](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Minutes) timeframe.

```
public static CandleSeriesTimeFrame Minutes(int minutes)
```

#### Parameters

**`minutes` int**

 The candle duration in minutes; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `minutes` is zero or negative.

### Range(int)

 Creates a [Range](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Range) timeframe.

```
public static CandleSeriesTimeFrame Range(int ticks)
```

#### Parameters

**`ticks` int**

 The candle range in ticks; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `ticks` is zero or negative.

### Renko(int)

 Creates a [Renko](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Renko) timeframe.

```
public static CandleSeriesTimeFrame Renko(int ticks)
```

#### Parameters

**`ticks` int**

 The Renko period in ticks; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `ticks` is zero or negative.

### Seconds(int)

 Creates a [Seconds](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Seconds) timeframe.

```
public static CandleSeriesTimeFrame Seconds(int seconds)
```

#### Parameters

**`seconds` int**

 The candle duration in seconds; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `seconds` is zero or negative.

### Ticks(int)

 Creates a [Ticks](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Ticks) timeframe.

```
public static CandleSeriesTimeFrame Ticks(int ticks)
```

#### Parameters

**`ticks` int**

 The number of trades per candle; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `ticks` is zero or negative.

### ToString()

 Returns a short display name of the timeframe.

```
public override string ToString()
```

#### Returns

**string**

 `Chart` for the [Chart](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Chart) sentinel; otherwise e.g. `M5`, `S30`, `100T`,
`Vol 500`, `Delta 200`, `Range 10`, `Renko 4`, `Daily`, `Weekly`.

### Volume(int)

 Creates a [Volume](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Volume) timeframe.

```
public static CandleSeriesTimeFrame Volume(int volume)
```

#### Parameters

**`volume` int**

 The traded volume at which a candle closes; must be positive.

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

#### Exceptions

**ArgumentOutOfRangeException**

 `volume` is zero or negative.

### Weekly()

 Creates the [Weekly](ATAS.Indicators.CandleSeriesPeriodType.md#ATAS_Indicators_CandleSeriesPeriodType_Weekly) timeframe.

```
public static CandleSeriesTimeFrame Weekly()
```

#### Returns

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 The timeframe.

## Operators

### operator ==(CandleSeriesTimeFrame, CandleSeriesTimeFrame)

```
public static bool operator ==(CandleSeriesTimeFrame left, CandleSeriesTimeFrame right)
```

#### Parameters

**`left` [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

**`right` [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

#### Returns

**bool**

### operator !=(CandleSeriesTimeFrame, CandleSeriesTimeFrame)

```
public static bool operator !=(CandleSeriesTimeFrame left, CandleSeriesTimeFrame right)
```

#### Parameters

**`left` [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

**`right` [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

#### Returns

**bool**
