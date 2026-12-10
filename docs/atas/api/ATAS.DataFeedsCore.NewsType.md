<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.NewsType.html, scaricata il 2026-11-12 -->

# Enum NewsType

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Kind of a [News](ATAS.DataFeedsCore.News.md) message.

```
public enum NewsType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Text = 0`**

 Ordinary informational message.

**`Admin = 1`**

 Administrative message, e.g. a notice from the broker or the trading server administration.

**`Risk = 2`**

 Risk management message, e.g. a portfolio suspension or a failure that affects positions.
