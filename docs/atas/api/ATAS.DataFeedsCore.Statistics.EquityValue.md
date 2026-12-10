<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.EquityValue.html, scaricata il 2026-11-12 -->

# Struct EquityValue

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Statistics](ATAS.DataFeedsCore.Statistics.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A point of the cumulative closed-trade PnL curve ([Equity](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md#ATAS_DataFeedsCore_Statistics_ITradingStatistics_Equity)).
One point is added for every completed round trip in the order the trades are processed.

```
public struct EquityValue
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### EquityValue(string, DateTime, decimal, decimal)

 A point of the cumulative closed-trade PnL curve ([Equity](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md#ATAS_DataFeedsCore_Statistics_ITradingStatistics_Equity)).
One point is added for every completed round trip in the order the trades are processed.

```
public EquityValue(string SecurityId, DateTime Time, decimal TotalEquity, decimal Equity)
```

#### Parameters

**`SecurityId` string**

 Security id of the round trip that produced the point.

**`Time` DateTime**

 Close time of that round trip; when it is not later than the previous point's time,
the previous time plus one tick is used, so the times are strictly increasing.

**`TotalEquity` decimal**

 Cumulative [PnL](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_PnL) minus the absolute commission of every round trip so far.

**`Equity` decimal**

 Cumulative [PnL](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_PnL) of every round trip so far, commission not included.

## Properties

### Equity

 Cumulative [PnL](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_PnL) of every round trip so far, commission not included.

```
public decimal Equity { readonly get; set; }
```

#### Property Value

**decimal**

### SecurityId

 Security id of the round trip that produced the point.

```
public string SecurityId { readonly get; set; }
```

#### Property Value

**string**

### Time

 Close time of that round trip; when it is not later than the previous point's time,
the previous time plus one tick is used, so the times are strictly increasing.

```
public DateTime Time { readonly get; set; }
```

#### Property Value

**DateTime**

### TotalEquity

 Cumulative [PnL](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_PnL) minus the absolute commission of every round trip so far.

```
public decimal TotalEquity { readonly get; set; }
```

#### Property Value

**decimal**

## Methods

### Deconstruct(out string, out DateTime, out decimal, out decimal)

```
public readonly void Deconstruct(out string SecurityId, out DateTime Time, out decimal TotalEquity, out decimal Equity)
```

#### Parameters

**`SecurityId` string**

**`Time` DateTime**

**`TotalEquity` decimal**

**`Equity` decimal**

### Equals(EquityValue)

```
public readonly bool Equals(EquityValue other)
```

#### Parameters

**`other` [EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)**

#### Returns

**bool**

### Equals(object)

```
public override readonly bool Equals(object obj)
```

#### Parameters

**`obj` object**

#### Returns

**bool**

### GetHashCode()

```
public override readonly int GetHashCode()
```

#### Returns

**int**

### ToString()

```
public override readonly string ToString()
```

#### Returns

**string**

## Operators

### operator ==(EquityValue, EquityValue)

```
public static bool operator ==(EquityValue left, EquityValue right)
```

#### Parameters

**`left` [EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)**

**`right` [EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)**

#### Returns

**bool**

### operator !=(EquityValue, EquityValue)

```
public static bool operator !=(EquityValue left, EquityValue right)
```

#### Parameters

**`left` [EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)**

**`right` [EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)**

#### Returns

**bool**
