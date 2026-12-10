<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapViewport.html, scaricata il 2026-11-12 -->

# Struct HeatmapViewport

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 A rectangular slice of the heatmap timeline currently visible to the
user. Carried by [Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport).
[PixelWidth](ATAS.Indicators.Heatmap.HeatmapViewport.md#ATAS_Indicators_Heatmap_HeatmapViewport_PixelWidth) is the rendered horizontal extent in physical
pixels (DPI-corrected) — useful for choosing decimation step.

Added in ATAS 8.0.15.

```
public readonly struct HeatmapViewport
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### HeatmapViewport(long, long, int)

 A rectangular slice of the heatmap timeline currently visible to the
user. Carried by [Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport).
[PixelWidth](ATAS.Indicators.Heatmap.HeatmapViewport.md#ATAS_Indicators_Heatmap_HeatmapViewport_PixelWidth) is the rendered horizontal extent in physical
pixels (DPI-corrected) — useful for choosing decimation step.

```
public HeatmapViewport(long StartTimeNanos, long EndTimeNanos, int PixelWidth)
```

#### Parameters

**`StartTimeNanos` long**

**`EndTimeNanos` long**

**`PixelWidth` int**

## Properties

### DurationNanos

 Span of the viewport in nanoseconds (>= 0).

```
public long DurationNanos { get; }
```

#### Property Value

**long**

### EndTimeNanos

```
public long EndTimeNanos { get; init; }
```

#### Property Value

**long**

### PixelWidth

```
public int PixelWidth { get; init; }
```

#### Property Value

**int**

### StartTimeNanos

```
public long StartTimeNanos { get; init; }
```

#### Property Value

**long**

## Methods

### Deconstruct(out long, out long, out int)

```
public void Deconstruct(out long StartTimeNanos, out long EndTimeNanos, out int PixelWidth)
```

#### Parameters

**`StartTimeNanos` long**

**`EndTimeNanos` long**

**`PixelWidth` int**

### Equals(HeatmapViewport)

```
public bool Equals(HeatmapViewport other)
```

#### Parameters

**`other` [HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**

#### Returns

**bool**

### Equals(object)

```
public override bool Equals(object obj)
```

#### Parameters

**`obj` object**

#### Returns

**bool**

### GetHashCode()

```
public override int GetHashCode()
```

#### Returns

**int**

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(HeatmapViewport, HeatmapViewport)

```
public static bool operator ==(HeatmapViewport left, HeatmapViewport right)
```

#### Parameters

**`left` [HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**

**`right` [HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**

#### Returns

**bool**

### operator !=(HeatmapViewport, HeatmapViewport)

```
public static bool operator !=(HeatmapViewport left, HeatmapViewport right)
```

#### Parameters

**`left` [HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**

**`right` [HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**

#### Returns

**bool**
