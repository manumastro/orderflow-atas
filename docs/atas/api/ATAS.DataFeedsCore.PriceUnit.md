<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PriceUnit.html, scaricata il 2026-11-12 -->

# Struct PriceUnit

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A price distance (for example a stop-loss or take-profit offset) together with its unit.
The default value is a zero [Price](ATAS.DataFeedsCore.PriceUnitTypes.md#ATAS_DataFeedsCore_PriceUnitTypes_Price) distance.

```
public readonly struct PriceUnit
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### PriceUnit(decimal, PriceUnitTypes)

 Initializes a distance.

```
public PriceUnit(decimal value, PriceUnitTypes type)
```

#### Parameters

**`value` decimal**

 The distance, in the units of `type`.

**`type` [PriceUnitTypes](ATAS.DataFeedsCore.PriceUnitTypes.md)**

 The unit.

## Properties

### Type

 Gets the unit of [Value](ATAS.DataFeedsCore.PriceUnit.md#ATAS_DataFeedsCore_PriceUnit_Value).

```
public PriceUnitTypes Type { get; init; }
```

#### Property Value

**[PriceUnitTypes](ATAS.DataFeedsCore.PriceUnitTypes.md)**

### Value

 Gets the distance, in the units of [Type](ATAS.DataFeedsCore.PriceUnit.md#ATAS_DataFeedsCore_PriceUnit_Type).

```
public decimal Value { get; init; }
```

#### Property Value

**decimal**

## Methods

### ToString()

 Returns the value followed by the unit suffix: none for a price, `T` for ticks, `%` for percent and `$` for money.

```
public override string ToString()
```

#### Returns

**string**

 The text, for example `10T`.

#### Exceptions

**ArgumentOutOfRangeException**

 [Type](ATAS.DataFeedsCore.PriceUnit.md#ATAS_DataFeedsCore_PriceUnit_Type) is not a defined unit.
