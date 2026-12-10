<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MarketDepthHistoryLevel.html, scaricata il 2026-11-12 -->

# Struct MarketDepthHistoryLevel

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 One historical order-book level update: at [TimeNanos](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_TimeNanos) (UTC, Unix-epoch
nanoseconds) the resting volume at [Price](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_Price) on the given side became
[Volume](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_Volume) (0 removes the level). Replaying the chronologically ordered
updates rebuilds the historical book.

Added in ATAS 8.0.15.

```
public readonly struct MarketDepthHistoryLevel
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### MarketDepthHistoryLevel(long, decimal, decimal, bool)

 One historical order-book level update: at [TimeNanos](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_TimeNanos) (UTC, Unix-epoch
nanoseconds) the resting volume at [Price](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_Price) on the given side became
[Volume](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_Volume) (0 removes the level). Replaying the chronologically ordered
updates rebuilds the historical book.

```
public MarketDepthHistoryLevel(long TimeNanos, decimal Price, decimal Volume, bool IsAsk)
```

#### Parameters

**`TimeNanos` long**

**`Price` decimal**

**`Volume` decimal**

**`IsAsk` bool**

## Properties

### IsAsk

```
public bool IsAsk { get; init; }
```

#### Property Value

**bool**

### Price

```
public decimal Price { get; init; }
```

#### Property Value

**decimal**

### TimeNanos

```
public long TimeNanos { get; init; }
```

#### Property Value

**long**

### Volume

```
public decimal Volume { get; init; }
```

#### Property Value

**decimal**

## Methods

### Deconstruct(out long, out decimal, out decimal, out bool)

```
public void Deconstruct(out long TimeNanos, out decimal Price, out decimal Volume, out bool IsAsk)
```

#### Parameters

**`TimeNanos` long**

**`Price` decimal**

**`Volume` decimal**

**`IsAsk` bool**

### Equals(MarketDepthHistoryLevel)

```
public bool Equals(MarketDepthHistoryLevel other)
```

#### Parameters

**`other` [MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)**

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

### operator ==(MarketDepthHistoryLevel, MarketDepthHistoryLevel)

```
public static bool operator ==(MarketDepthHistoryLevel left, MarketDepthHistoryLevel right)
```

#### Parameters

**`left` [MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)**

**`right` [MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)**

#### Returns

**bool**

### operator !=(MarketDepthHistoryLevel, MarketDepthHistoryLevel)

```
public static bool operator !=(MarketDepthHistoryLevel left, MarketDepthHistoryLevel right)
```

#### Parameters

**`left` [MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)**

**`right` [MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)**

#### Returns

**bool**
