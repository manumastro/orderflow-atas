<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandleSeriesInstrument.html, scaricata il 2026-11-12 -->

# Struct CandleSeriesInstrument

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Identifies an instrument for a candle series request. Provide any one of the keys;
they are tried most-specific first: [ContractId](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_ContractId), [SecurityId](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_SecurityId),
[Code](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Code) + [Exchange](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Exchange), then [Code](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Code) alone.
A plain string converts implicitly to a code-only descriptor.

Added in ATAS 8.0.15.

```
public readonly struct CandleSeriesInstrument
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Code

 Instrument code (ticker), e.g. "ESU6" or "BTCUSDT".

```
[Browsable(false)]
public string? Code { get; init; }
```

#### Property Value

**string**

### ContractId

 Platform contract id, when known - the most precise key.

```
[Browsable(false)]
public long? ContractId { get; init; }
```

#### Property Value

**long?**

### Exchange

 Exchange of [Code](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Code); narrows the code lookup.

```
[Browsable(false)]
public string? Exchange { get; init; }
```

#### Property Value

**string**

### IsEmpty

 True when no key is provided (the chart's instrument is used).

```
[Browsable(false)]
public bool IsEmpty { get; }
```

#### Property Value

**bool**

### SecurityId

 Connector-level security id, when known.

```
[Browsable(false)]
public string? SecurityId { get; init; }
```

#### Property Value

**string**

## Methods

### Equals(CandleSeriesInstrument)

```
public bool Equals(CandleSeriesInstrument other)
```

#### Parameters

**`other` [CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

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

 Returns a short description of the instrument key for logs and display.

```
public override string ToString()
```

#### Returns

**string**

 `Code` or `Code@Exchange` when a code is set; otherwise the [SecurityId](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_SecurityId),
then the [ContractId](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_ContractId); `` when no key is set.

## Operators

### operator ==(CandleSeriesInstrument, CandleSeriesInstrument)

```
public static bool operator ==(CandleSeriesInstrument left, CandleSeriesInstrument right)
```

#### Parameters

**`left` [CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

**`right` [CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

#### Returns

**bool**

### implicit operator CandleSeriesInstrument(string?)

 Converts an instrument code into a descriptor with only [Code](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Code) set.

```
public static implicit operator CandleSeriesInstrument(string? code)
```

#### Parameters

**`code` string**

 The instrument code (ticker); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or blank gives an empty descriptor (the chart's instrument).

#### Returns

**[CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

### operator !=(CandleSeriesInstrument, CandleSeriesInstrument)

```
public static bool operator !=(CandleSeriesInstrument left, CandleSeriesInstrument right)
```

#### Parameters

**`left` [CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

**`right` [CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

#### Returns

**bool**
