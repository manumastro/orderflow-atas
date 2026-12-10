<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapProfilePeriod.html, scaricata il 2026-11-12 -->

# Enum HeatmapProfilePeriod

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Period of a market profile delivered to heatmap indicators as [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md).

Added in ATAS 8.0.15.

```
public enum HeatmapProfilePeriod
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`CurrentDay = 0`**

 The current day.

**`LastDay = 1`**

 The previous day.

**`CurrentWeek = 2`**

 The current week.

**`LastWeek = 3`**

 The previous week.

**`CurrentMonth = 4`**

 The current month.

**`LastMonth = 5`**

 The previous month.

**`Contract = 6`**

 The whole history of the contract.
