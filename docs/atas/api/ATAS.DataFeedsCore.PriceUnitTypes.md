<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PriceUnitTypes.html, scaricata il 2026-11-12 -->

# Enum PriceUnitTypes

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Unit in which a [PriceUnit](ATAS.DataFeedsCore.PriceUnit.md) distance is expressed, for example a stop-loss or take-profit offset.
An unknown value read from settings is deserialized as [Tick](ATAS.DataFeedsCore.PriceUnitTypes.md#ATAS_DataFeedsCore_PriceUnitTypes_Tick).

```
[NewtonsoftJsonSerializer.EnumFallbackValue(1)]
public enum PriceUnitTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Price = 0`**

 A price distance.

**`Tick = 1`**

 A number of ticks.

**`Percent = 2`**

 A percentage of the price.

**`Money = 3`**

 An amount of money: the distance at which the profit or loss of the position volume reaches it.

Not in ATAS 8.0.15 yet: available from the next version.
