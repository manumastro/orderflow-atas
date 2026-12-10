<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboIcebergStatus.html, scaricata il 2026-11-12 -->

# Enum MboIcebergStatus

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Lifecycle state of an iceberg order.

Added in ATAS 8.0.15.

```
public enum MboIcebergStatus
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Active = 0`**

 The order is still in the book.

**`Closed = 1`**

 The Delete of the order was observed.

**`Expired = 2`**

 Terminal state for an iceberg whose Delete was never observed: the order
vanished across a session restart, a feed gap or retention pruning.
