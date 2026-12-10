<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FixedProfileResponse.html, scaricata il 2026-11-12 -->

# Struct FixedProfileResponse

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 The result of a fixed profile request: the profile of the requested period as candles at the chart price scale and at the instrument tick size.
A data provider that does not support fixed profiles returns the default value, in which both candles are [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

```
public struct FixedProfileResponse
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### FixedProfileResponse(IndicatorCandle, IndicatorCandle)

 The result of a fixed profile request: the profile of the requested period as candles at the chart price scale and at the instrument tick size.
A data provider that does not support fixed profiles returns the default value, in which both candles are [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

```
public FixedProfileResponse(IndicatorCandle Scaled, IndicatorCandle Original)
```

#### Parameters

**`Scaled` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

 The profile with price levels merged according to the chart scale; the same candle as `Original` when the chart is not scaled.

**`Original` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

 The profile with price levels at the instrument tick size.

## Properties

### Original

 The profile with price levels at the instrument tick size.

```
public IndicatorCandle Original { readonly get; set; }
```

#### Property Value

**[IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

### Scaled

 The profile with price levels merged according to the chart scale; the same candle as `Original` when the chart is not scaled.

```
public IndicatorCandle Scaled { readonly get; set; }
```

#### Property Value

**[IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

## Methods

### Deconstruct(out IndicatorCandle, out IndicatorCandle)

```
public readonly void Deconstruct(out IndicatorCandle Scaled, out IndicatorCandle Original)
```

#### Parameters

**`Scaled` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

**`Original` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

### Equals(FixedProfileResponse)

```
public readonly bool Equals(FixedProfileResponse other)
```

#### Parameters

**`other` [FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)**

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

### operator ==(FixedProfileResponse, FixedProfileResponse)

```
public static bool operator ==(FixedProfileResponse left, FixedProfileResponse right)
```

#### Parameters

**`left` [FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)**

**`right` [FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)**

#### Returns

**bool**

### operator !=(FixedProfileResponse, FixedProfileResponse)

```
public static bool operator !=(FixedProfileResponse left, FixedProfileResponse right)
```

#### Parameters

**`left` [FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)**

**`right` [FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)**

#### Returns

**bool**
