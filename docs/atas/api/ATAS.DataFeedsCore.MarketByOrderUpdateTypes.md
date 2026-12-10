<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MarketByOrderUpdateTypes.html, scaricata il 2026-11-12 -->

# Enum MarketByOrderUpdateTypes

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Type of market by order update.

```
public enum MarketByOrderUpdateTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Snapshot = 0`**

 Indicates that the MBO data is from a cache and not from the real-time data stream.

**`New = 1`**

 Indicates that the MBO data represents a new order added to the order book of this instrument.

**`Change = 2`**

 Indicates that the MBO data represents a change to an existing order.

**`Delete = 3`**

 Indicates that the MBO data represents a deletion of an existing order.
