<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.OrderStatus.html, scaricata il 2026-11-12 -->

# Enum OrderStatus

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents the possible status of an order.

```
public enum OrderStatus
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 The order has no specific status.

**`Placed = 1`**

 The order has been placed successfully.

**`Filled = 2`**

 The order has been fully filled (executed).

**`PartlyFilled = 3`**

 The order has been partly filled (partially executed).

**`Canceled = 4`**

 The order has been canceled.
