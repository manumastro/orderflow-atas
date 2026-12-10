<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MissingDataCases.html, scaricata il 2026-11-12 -->

# Enum MissingDataCases

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Describes what part of the [HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md) was incomplete

```
public enum MissingDataCases
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 The trade has complete data

**`Opening = 1`**

 Missing the opening part of the trade

**`Closing = 2`**

 Missing the closing part of the trade
