<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapBarData.html, scaricata il 2026-11-12 -->

# Struct HeatmapBarData

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Extended bar data with all layers (volumes, best prices, trades)

Added in ATAS 8.0.15.

```
public struct HeatmapBarData
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Bar

 Bar index

```
public int Bar { readonly get; set; }
```

#### Property Value

**int**

### BestAsk

 Best ask price for this bar

```
public decimal? BestAsk { readonly get; set; }
```

#### Property Value

**decimal?**

### BestBid

 Best bid price for this bar

```
public decimal? BestBid { readonly get; set; }
```

#### Property Value

**decimal?**

### Levels

 Volume levels at each price

```
public HeatmapLevel[]? Levels { readonly get; set; }
```

#### Property Value

**[HeatmapLevel](OFT.Rendering.Heatmap.HeatmapLevel.md)[]**

### Trades

 Aggregated trades for this bar

```
public AggregatedTrade[]? Trades { readonly get; set; }
```

#### Property Value

**[AggregatedTrade](OFT.Rendering.Heatmap.AggregatedTrade.md)[]**
