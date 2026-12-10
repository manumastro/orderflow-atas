<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PositionAveragePriceValueTypes.html, scaricata il 2026-11-12 -->

# Enum PositionAveragePriceValueTypes

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents different types of values for the average price of a position.
The average price is the average cost of all the trades that make up a position.

```
public enum PositionAveragePriceValueTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No specific average price value is set.

**`ReceivedFromServer = 1`**

 The average price is received from the server.

**`CalculatedByAllTrades = 2`**

 The average price is calculated using all trades that contribute to the position.

**`CalculatedByPartTrades = 3`**

 The average price is calculated using only a part of the trades that contribute to the position.

**`NotCalculated = 4`**

 The average price is not calculated or set for the position.
