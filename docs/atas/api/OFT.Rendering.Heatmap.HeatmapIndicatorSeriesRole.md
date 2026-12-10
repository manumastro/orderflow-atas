<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.html, scaricata il 2026-11-12 -->

# Enum HeatmapIndicatorSeriesRole

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Closed v1 set of series roles used by renderers. For unique cross-indicator
lookups, prefer [MetricId](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesDescriptor_MetricId).
See [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md) for the v1 → registry
forward-compatibility note.

Added in ATAS 8.0.15.

```
public enum HeatmapIndicatorSeriesRole
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Price = 0`**

 The line of a [PriceLine](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_PriceLine) visual.

**`Poc = 1`**

 The point of control of a [ValueArea](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_ValueArea) visual.

**`ValueAreaHigh = 2`**

 The value area high of a [ValueArea](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_ValueArea) visual.

**`ValueAreaLow = 3`**

 The value area low of a [ValueArea](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_ValueArea) visual.

**`Scalar = 4`**

 The value of a [SubPanelScalar](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_SubPanelScalar) visual.

**`Buy = 5`**

 The buy side of a [SubPanelPair](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_SubPanelPair) visual.

**`Sell = 6`**

 The sell side of a [SubPanelPair](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_SubPanelPair) visual.

**`Level = 7`**

 One level of a [LevelLine](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_LevelLine) visual.

**`Histogram = 8`**

 The data of a [Histogram](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_Histogram) visual, read by its custom renderer.
