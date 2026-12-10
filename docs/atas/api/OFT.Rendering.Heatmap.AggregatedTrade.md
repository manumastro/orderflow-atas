<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.AggregatedTrade.html, scaricata il 2026-11-12 -->

# Struct AggregatedTrade

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Aggregated trade data for visualization

Added in ATAS 8.0.15.

```
public struct AggregatedTrade
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Count

 Number of individual trades aggregated (for LOD)

```
public int Count { readonly get; set; }
```

#### Property Value

**int**

### IsBuy

 True if this is a buy (taker bought), false if sell

```
public bool IsBuy { readonly get; set; }
```

#### Property Value

**bool**

### Price

 Trade price

```
public decimal Price { readonly get; set; }
```

#### Property Value

**decimal**

### Volume

 Total volume of aggregated trades

```
public decimal Volume { readonly get; set; }
```

#### Property Value

**decimal**
