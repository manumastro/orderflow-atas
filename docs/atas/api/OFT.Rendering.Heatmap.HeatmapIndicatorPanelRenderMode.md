<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorPanelRenderMode.html, scaricata il 2026-11-12 -->

# Enum HeatmapIndicatorPanelRenderMode

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Closed v1 set of sub-panel render modes. See [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)
for the v1 → registry forward-compatibility note.

Added in ATAS 8.0.15.

```
public enum HeatmapIndicatorPanelRenderMode
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Auto = 0`**

 The renderer default for the kind of the visual.

**`PositiveNegativeScalar = 1`**

 A scalar in two colours above and below the reference value; the built-in scalar sub-panel always draws this way.

**`StackedPair = 2`**

 Buy and sell lines on one 0..100 scale; the built-in drawing of a pair sub-panel unless [SplitPair](OFT.Rendering.Heatmap.HeatmapIndicatorPanelRenderMode.md#OFT_Rendering_Heatmap_HeatmapIndicatorPanelRenderMode_SplitPair) is set.

**`SplitPair = 3`**

 Buy values above the zero line and sell values mirrored below it.
