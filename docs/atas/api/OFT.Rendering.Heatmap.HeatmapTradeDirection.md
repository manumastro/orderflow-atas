<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapTradeDirection.html, scaricata il 2026-11-12 -->

# Enum HeatmapTradeDirection

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 The aggressor side of a [HeatmapTradeTick](OFT.Rendering.Heatmap.HeatmapTradeTick.md).

Added in ATAS 8.0.15.

```
public enum HeatmapTradeDirection
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Unknown = 0`**

 The aggressor side is not known.

**`Buy = 1`**

 The buyer was the aggressor (a market buy).

**`Sell = 2`**

 The seller was the aggressor (a market sell).
