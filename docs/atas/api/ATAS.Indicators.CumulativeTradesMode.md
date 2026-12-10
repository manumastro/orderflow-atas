<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CumulativeTradesMode.html, scaricata il 2026-11-12 -->

# Enum CumulativeTradesMode

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Specifies the mode used to filter cumulative trades by their aggregated volume.

Added in ATAS 8.0.15.

```
public enum CumulativeTradesMode : byte
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Strong = 0`**

 Strong filtering mode.

**`Medium = 1`**

 Medium filtering mode.

**`Weak = 2`**

 Weak filtering mode.

**`Filter = 3`**

 Custom volume filter.

**`FilterLimited = 4`**

 Custom volume filter with limited count of trades.
