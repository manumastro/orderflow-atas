<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.html, scaricata il 2026-11-12 -->

# Struct HeatmapIndicatorVisualSample

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Public sample shape committed to indicator visual state. The renderer
reads spans of this struct directly from the chunked series storage
every frame.

Added in ATAS 8.0.15.

```
public readonly struct HeatmapIndicatorVisualSample
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### HeatmapIndicatorVisualSample(long, decimal)

 Public sample shape committed to indicator visual state. The renderer
reads spans of this struct directly from the chunked series storage
every frame.

```
public HeatmapIndicatorVisualSample(long TimestampNanos, decimal Value)
```

#### Parameters

**`TimestampNanos` long**

**`Value` decimal**

## Properties

### TimestampNanos

```
public long TimestampNanos { get; init; }
```

#### Property Value

**long**

### Value

```
public decimal Value { get; init; }
```

#### Property Value

**decimal**

## Methods

### Deconstruct(out long, out decimal)

```
public void Deconstruct(out long TimestampNanos, out decimal Value)
```

#### Parameters

**`TimestampNanos` long**

**`Value` decimal**

### Equals(HeatmapIndicatorVisualSample)

```
public bool Equals(HeatmapIndicatorVisualSample other)
```

#### Parameters

**`other` [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md)**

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

### operator ==(HeatmapIndicatorVisualSample, HeatmapIndicatorVisualSample)

```
public static bool operator ==(HeatmapIndicatorVisualSample left, HeatmapIndicatorVisualSample right)
```

#### Parameters

**`left` [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md)**

**`right` [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorVisualSample, HeatmapIndicatorVisualSample)

```
public static bool operator !=(HeatmapIndicatorVisualSample left, HeatmapIndicatorVisualSample right)
```

#### Parameters

**`left` [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md)**

**`right` [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md)**

#### Returns

**bool**
