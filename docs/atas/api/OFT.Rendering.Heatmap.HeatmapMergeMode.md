<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapMergeMode.html, scaricata il 2026-11-12 -->

# Enum HeatmapMergeMode

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 How new levels of a bar are combined with the levels the bar already has.

```
public enum HeatmapMergeMode
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`NoMerge = 0`**

 Writes all values clearing all previous levels

**`MergeOverwrite = 1`**

 Keep previous levels and overwrite with new values

**`MergeKeepMax = 2`**

 Keep previous levels and choose max value when merge
