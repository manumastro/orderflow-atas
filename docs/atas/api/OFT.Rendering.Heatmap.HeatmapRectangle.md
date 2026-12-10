<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapRectangle.html, scaricata il 2026-11-12 -->

# Struct HeatmapRectangle

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Area of a bar-indexed heatmap: a range of bars and a range of prices.

```
public struct HeatmapRectangle
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### BarsCount

 Number of bars from [StartBar](OFT.Rendering.Heatmap.HeatmapRectangle.md#OFT_Rendering_Heatmap_HeatmapRectangle_StartBar) to [EndBar](OFT.Rendering.Heatmap.HeatmapRectangle.md#OFT_Rendering_Heatmap_HeatmapRectangle_EndBar) inclusive.

```
public int BarsCount { get; }
```

#### Property Value

**int**

### EndBar

 Index of the last bar of the area, inclusive.

```
public int EndBar { readonly get; set; }
```

#### Property Value

**int**

### HighPrice

 Highest price of the area.

```
public decimal HighPrice { readonly get; set; }
```

#### Property Value

**decimal**

### LowPrice

 Lowest price of the area.

```
public decimal LowPrice { readonly get; set; }
```

#### Property Value

**decimal**

### StartBar

 Index of the first bar of the area.

```
public int StartBar { readonly get; set; }
```

#### Property Value

**int**

## Methods

### Contains(HeatmapLevel)

 Determines whether a level lies within this area; the bounds are inclusive.

```
public bool Contains(HeatmapLevel level)
```

#### Parameters

**`level` [HeatmapLevel](OFT.Rendering.Heatmap.HeatmapLevel.md)**

 The level to test.

#### Returns

**bool**

 True when the bar and price of `level` lie within this area.

### Contains(HeatmapRectangle)

 Determines whether this area fully covers another one; the bounds are inclusive.

```
public bool Contains(HeatmapRectangle displayRectangle)
```

#### Parameters

**`displayRectangle` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 The area to test.

#### Returns

**bool**

 True when the bars and prices of `displayRectangle` lie within this area.

### Equals(HeatmapRectangle)

 Determines whether this area has the same bars and prices as `other`.

```
public bool Equals(HeatmapRectangle other)
```

#### Parameters

**`other` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 The area to compare with.

#### Returns

**bool**

 True when all four bounds are equal.

### Equals(object?)

 Determines whether `obj` is a [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md) equal to this one.

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

 The object to compare with.

#### Returns

**bool**

 True when `obj` is an equal [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md).

### GetHashCode()

 Returns a hash code combining the four bounds.

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code.

### ToString()

 Returns the bounds of the area as text, for diagnostics.

```
public override string ToString()
```

#### Returns

**string**

 The bars and prices of the area.

## Operators

### operator ==(HeatmapRectangle, HeatmapRectangle)

 Determines whether two areas are equal.

```
public static bool operator ==(HeatmapRectangle left, HeatmapRectangle right)
```

#### Parameters

**`left` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 The first area.

**`right` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 The second area.

#### Returns

**bool**

 True when the areas are equal.

### operator !=(HeatmapRectangle, HeatmapRectangle)

 Determines whether two areas differ.

```
public static bool operator !=(HeatmapRectangle left, HeatmapRectangle right)
```

#### Parameters

**`left` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 The first area.

**`right` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 The second area.

#### Returns

**bool**

 True when the areas are not equal.
