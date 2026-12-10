<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboReasonSource.html, scaricata il 2026-11-12 -->

# Enum MboReasonSource

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Where the [Reason](ATAS.DataFeedsCore.MboOrderEvent.md#ATAS_DataFeedsCore_MboOrderEvent_Reason) of a normalized order event came from.

Not in ATAS 8.0.15 yet: available from the next version.

```
public enum MboReasonSource
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No reason is available for this event.

**`Native = 1`**

 The feed stated the reason.

**`DerivedFromFills = 2`**

 The reason was derived by joining the event with fills that carry the passive order id.
