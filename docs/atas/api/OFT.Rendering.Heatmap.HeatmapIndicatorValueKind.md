<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.html, scaricata il 2026-11-12 -->

# Enum HeatmapIndicatorValueKind

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Closed v1 set of value domains for samples. See [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)
for the v1 → registry forward-compatibility note.

Added in ATAS 8.0.15.

```
public enum HeatmapIndicatorValueKind
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Price = 0`**

 A price (not a number of ticks). The built-in drawings over the heatmap use only series of this kind.

**`Scalar = 1`**

 An arbitrary number.

**`Integer = 2`**

 A whole number, such as a count.
