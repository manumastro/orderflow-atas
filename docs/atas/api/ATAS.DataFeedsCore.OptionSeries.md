<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.OptionSeries.html, scaricata il 2026-11-12 -->

# Struct OptionSeries

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 An option series of an underlying instrument: the options with one expiration, as returned by
[GetOptionSeriesAsync(Security)](ATAS.DataFeedsCore.IOptionsDataFeed.md#ATAS_DataFeedsCore_IOptionsDataFeed_GetOptionSeriesAsync_ATAS_DataFeedsCore_Security_) and passed back to
[GetOptionsAsync(OptionSeries)](ATAS.DataFeedsCore.IOptionsDataFeed.md#ATAS_DataFeedsCore_IOptionsDataFeed_GetOptionsAsync_ATAS_DataFeedsCore_OptionSeries_) to get its contracts.

```
public readonly struct OptionSeries
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Code

 The connector's identifier of the series; the connector uses it to look the series up again in
[GetOptionsAsync(OptionSeries)](ATAS.DataFeedsCore.IOptionsDataFeed.md#ATAS_DataFeedsCore_IOptionsDataFeed_GetOptionsAsync_ATAS_DataFeedsCore_OptionSeries_).

```
public required string Code { get; init; }
```

#### Property Value

**string**

### Exchange

 The exchange of the options.

```
public required string Exchange { get; init; }
```

#### Property Value

**string**

### Expiration

 The expiration date of the options of the series.

```
public required DateTime Expiration { get; init; }
```

#### Property Value

**DateTime**

### Type

 The kind of the series by its expiration schedule.

Added in ATAS 8.0.15.

```
public required OptionSeriesType Type { get; init; }
```

#### Property Value

**[OptionSeriesType](ATAS.DataFeedsCore.OptionSeriesType.md)**

### UnderlyingCode

 The code of the underlying instrument.

Added in ATAS 8.0.15.

```
public required string UnderlyingCode { get; init; }
```

#### Property Value

**string**

## Methods

### Equals(OptionSeries)

```
public bool Equals(OptionSeries other)
```

#### Parameters

**`other` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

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

### GetMaxExpirationsByMonth(IEnumerable)

 Builds a set of maximum expiration dates per month from a collection of expiration dates.

Added in ATAS 8.0.15.

```
public static HashSet GetMaxExpirationsByMonth(IEnumerable expirations)
```

#### Parameters

**`expirations` IEnumerable**

#### Returns

**HashSet**

### GetWeeklySeriesType(DateTime, HashSet)

 Determines the type of weekly option series based on expiration date.
Returns EndOfMonth if the expiration is the maximum within its month, otherwise Weekly.

Added in ATAS 8.0.15.

```
public static OptionSeriesType GetWeeklySeriesType(DateTime expiration, HashSet maxExpirationsByMonth)
```

#### Parameters

**`expiration` DateTime**

**`maxExpirationsByMonth` HashSet**

#### Returns

**[OptionSeriesType](ATAS.DataFeedsCore.OptionSeriesType.md)**

### ToString()

 Returns the display text of the series: the expiration date in the current UI culture, the underlying code and
the series code, e.g. `18 Dec 26 ES (ES)`.

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(OptionSeries, OptionSeries)

```
public static bool operator ==(OptionSeries left, OptionSeries right)
```

#### Parameters

**`left` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

**`right` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

#### Returns

**bool**

### operator !=(OptionSeries, OptionSeries)

```
public static bool operator !=(OptionSeries left, OptionSeries right)
```

#### Parameters

**`left` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

**`right` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

#### Returns

**bool**
