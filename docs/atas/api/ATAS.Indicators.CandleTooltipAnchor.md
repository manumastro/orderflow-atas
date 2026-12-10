<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandleTooltipAnchor.html, scaricata il 2026-11-12 -->

# Enum CandleTooltipAnchor

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Determines which point of the candle is used as the tooltip anchor.

Added in ATAS 8.0.15.

```
public enum CandleTooltipAnchor
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Close = 0`**

 Tooltip is anchored to the Close value (default behavior).

**`Top = 1`**

 Tooltip is anchored to the top of the candle body — max(Open, Close).
