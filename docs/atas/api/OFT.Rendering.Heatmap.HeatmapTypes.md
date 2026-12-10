<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapTypes.html, scaricata il 2026-11-12 -->

# Enum HeatmapTypes

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Color palette of a heatmap. Volumes are mapped onto the palette from its first color (the lowest volume) to its
last one (the highest volume); each palette is an image embedded in this assembly, see
[TryGetImage(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_TryGetImage_OFT_Rendering_Heatmap_HeatmapTypes_).

```
public enum HeatmapTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [HeatmapExtensions.IsCombinedHeatmap(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_IsCombinedHeatmap_OFT_Rendering_Heatmap_HeatmapTypes_)

 [HeatmapExtensions.TryGetImage(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_TryGetImage_OFT_Rendering_Heatmap_HeatmapTypes_)

## Fields

**`[Display(Name = "DarkToOrange", Order = 0)]
DarkToOrange = 0`**

 From dark to orange.

**`[Display(Name = "DarkToRed", Order = 1)]
DarkToRed = 1`**

 From dark to red.

**`[Display(Name = "LightToRed", Order = 2)]
LightToRed = 2`**

 From light to red.

**`[Display(Name = "Grayscale", Order = 3)]
Grayscale = 3`**

 Shades of gray.

**`[Display(Name = "VioletToYellow", Order = 4)]
VioletToYellow = 4`**

 From violet to yellow.

**`[Display(Name = "VioletToYellow2", Order = 5)]
VioletToYellow2 = 5`**

 From violet to yellow, an alternative variant of [VioletToYellow](OFT.Rendering.Heatmap.HeatmapTypes.md#OFT_Rendering_Heatmap_HeatmapTypes_VioletToYellow).

**`[Display(Name = "RedToLightToGreen", Order = 20)]
RedToLightToGreen = 6`**

 From red through light to green; a two-sided palette (see [IsCombinedHeatmap(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_IsCombinedHeatmap_OFT_Rendering_Heatmap_HeatmapTypes_)).

**`[Browsable(false)]
[Display(Name = "OrangeToPinkToBlueToGreen", Order = 7)]
OrangeToPinkToBlueToGreen = 7`**

 From orange through pink and blue to green; hidden from property grids.

**`[Display(Name = "OrangeToDarkToGreen", Order = 21)]
OrangeToDarkToGreen = 8`**

 From orange through dark to green; a two-sided palette (see [IsCombinedHeatmap(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_IsCombinedHeatmap_OFT_Rendering_Heatmap_HeatmapTypes_)).

**`[Display(Name = "RedToDarkToGreen", Order = 22)]
RedToDarkToGreen = 9`**

 From red through dark to green; a two-sided palette (see [IsCombinedHeatmap(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_IsCombinedHeatmap_OFT_Rendering_Heatmap_HeatmapTypes_)).

**`[Display(Name = "DarkToVioletToRed", Order = 10)]
DarkToVioletToRed = 10`**

 From dark through violet to red.

**`[Display(Name = "DarkToBlue", Order = 11)]
DarkToBlue = 11`**

 From dark to blue.

**`[Display(Name = "DarkToBlueToGreen", Order = 12)]
DarkToBlueToGreen = 12`**

 From dark through blue to green.

**`[Display(Name = "DarkToGreen", Order = 13)]
DarkToGreen = 13`**

 From dark to green.

**`[Display(Name = "DarkToRedToLight", Order = 14)]
DarkToRedToLight = 14`**

 From dark through red to light.

**`[Display(Name = "LightToPink", Order = 15)]
LightToPink = 15`**

 From light to pink.

**`[Display(Name = "LightToBlue", Order = 16)]
LightToBlue = 16`**

 From light to blue.

**`[Display(Name = "LightToDarkToGreen", Order = 17)]
LightToDarkToGreen = 17`**

 From light through dark to green.

**`[Display(Name = "LightToGreen", Order = 18)]
LightToGreen = 18`**

 From light to green.

**`[Display(Name = "LightToPinkToRed", Order = 19)]
LightToPinkToRed = 19`**

 From light through pink to red.

**`[Display(Name = "PinkRedGraBlue", Order = 20)]
PinkRedGraBlue = 20`**

 Pink, red and blue; a two-sided palette (see [IsCombinedHeatmap(HeatmapTypes)](OFT.Rendering.Heatmap.HeatmapExtensions.md#OFT_Rendering_Heatmap_HeatmapExtensions_IsCombinedHeatmap_OFT_Rendering_Heatmap_HeatmapTypes_)).
