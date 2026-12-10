<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboOrderUpdateType.html, scaricata il 2026-11-12 -->

# Enum MboOrderUpdateType

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Normalized Market-By-Order update type.

Added in ATAS 8.0.15.

```
public enum MboOrderUpdateType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Snapshot = 0`**

 The order is a row of an order book snapshot.

**`New = 1`**

 The order was added to the book.

**`Change = 2`**

 The order price or volume changed.

**`Delete = 3`**

 The order was removed from the book.
