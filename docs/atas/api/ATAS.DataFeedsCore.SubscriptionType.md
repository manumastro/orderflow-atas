<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.SubscriptionType.html, scaricata il 2026-11-12 -->

# Enum SubscriptionType

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Kinds of market data a subscription covers. The values are flags and can be combined.

```
[Flags]
public enum SubscriptionType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.GetSubscriptionTypes(SubscriptionType)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_GetSubscriptionTypes_ATAS_DataFeedsCore_SubscriptionType_)

## Fields

**`None = 0`**

 None

**`Prints = 1`**

 Single ticks

**`Best = 2`**

 Best bid/ask prices

**`Quotes = 4`**

 Depth of Market (DOM)

**`MarketByOrder = 8`**

 Market by Order (MBO)

**`Summary = 16`**

 Summary (OHLCV and etc.)
