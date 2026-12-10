<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.html, scaricata il 2026-11-12 -->

# Enum HeatmapIndicatorVisualKind

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Closed v1 set of visual kinds the renderer can draw. Authors compose
indicators from these kinds; introducing a new kind requires a
coordinated platform release. A future major version may switch to a
slug-based registry; v1 enum values are a forward-compatible subset of
any such slug space, so v1 indicators survive that change unchanged.

Added in ATAS 8.0.15.

```
public enum HeatmapIndicatorVisualKind
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`PriceLine = 0`**

 A line over the heatmap through the prices of the [Price](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Price) series.

**`ValueArea = 1`**

 A POC line over the heatmap from the [Poc](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Poc) series, with value area lines
when the [ValueAreaHigh](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_ValueAreaHigh) and [ValueAreaLow](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_ValueAreaLow)
series are declared.

**`SubPanelScalar = 2`**

 A sub-panel below the heatmap plotting the [Scalar](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Scalar) series over time.

**`SubPanelPair = 3`**

 A sub-panel below the heatmap plotting the [Buy](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Buy) and
[Sell](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Sell) series over time on a 0..100 scale.

**`LevelLine = 4`**

 Horizontal lines over the heatmap at the latest price of each [Level](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Level) series.

**`Histogram = 5`**

 A histogram; the built-in renderer has no drawing for it, so it is drawn only by the custom renderer named in
[RendererId](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualDescriptor_RendererId).
