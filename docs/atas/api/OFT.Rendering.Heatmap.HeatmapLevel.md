<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapLevel.html, scaricata il 2026-11-12 -->

# Struct HeatmapLevel

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Order book volume at one price of one bar of a bar-indexed heatmap ([HeatmapControl](OFT.Rendering.Heatmap.HeatmapControl.md)).

```
public struct HeatmapLevel
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Bar

 Index of the bar the level belongs to.

```
public int Bar { readonly get; set; }
```

#### Property Value

**int**

### IsAsk

 True for an ask level, false for a bid level.

```
public bool IsAsk { readonly get; set; }
```

#### Property Value

**bool**

### Price

 Price of the level.

```
public decimal Price { readonly get; set; }
```

#### Property Value

**decimal**

### Volume

 Volume resting at [Price](OFT.Rendering.Heatmap.HeatmapLevel.md#OFT_Rendering_Heatmap_HeatmapLevel_Price).

```
public decimal Volume { readonly get; set; }
```

#### Property Value

**decimal**
