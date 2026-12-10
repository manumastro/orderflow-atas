<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorScalarScaleMode.html, scaricata il 2026-11-12 -->

# Enum HeatmapIndicatorScalarScaleMode

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Closed v1 set of scalar-axis scale modes. See [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)
for the v1 → registry forward-compatibility note.

Added in ATAS 8.0.15.

```
public enum HeatmapIndicatorScalarScaleMode
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Fixed = 0`**

 The fixed range from [ScaleMinimum](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_ScaleMinimum) to
[ScaleMaximum](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_ScaleMaximum) (-100 and 100 when not set).

**`AutoVisible = 1`**

 Fits the range to the values in the visible time range, with padding.

**`AutoVisibleSymmetric = 2`**

 Fits the range to the values in the visible time range, symmetric around
[ReferenceValue](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_ReferenceValue).
