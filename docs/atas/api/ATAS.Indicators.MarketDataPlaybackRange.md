<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.MarketDataPlaybackRange.html, scaricata il 2026-11-12 -->

# Struct MarketDataPlaybackRange

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A played history window, UTC.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
public readonly struct MarketDataPlaybackRange
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### MarketDataPlaybackRange(DateTime, DateTime)

 A played history window, UTC.

```
public MarketDataPlaybackRange(DateTime From, DateTime To)
```

#### Parameters

**`From` DateTime**

 The start of the window, UTC.

**`To` DateTime**

 The end of the window, UTC.

## Properties

### From

 The start of the window, UTC.

```
public DateTime From { get; init; }
```

#### Property Value

**DateTime**

### To

 The end of the window, UTC.

```
public DateTime To { get; init; }
```

#### Property Value

**DateTime**

## Methods

### Deconstruct(out DateTime, out DateTime)

```
public void Deconstruct(out DateTime From, out DateTime To)
```

#### Parameters

**`From` DateTime**

**`To` DateTime**

### Equals(MarketDataPlaybackRange)

```
public bool Equals(MarketDataPlaybackRange other)
```

#### Parameters

**`other` [MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)**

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

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(MarketDataPlaybackRange, MarketDataPlaybackRange)

```
public static bool operator ==(MarketDataPlaybackRange left, MarketDataPlaybackRange right)
```

#### Parameters

**`left` [MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)**

**`right` [MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)**

#### Returns

**bool**

### operator !=(MarketDataPlaybackRange, MarketDataPlaybackRange)

```
public static bool operator !=(MarketDataPlaybackRange left, MarketDataPlaybackRange right)
```

#### Parameters

**`left` [MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)**

**`right` [MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)**

#### Returns

**bool**
