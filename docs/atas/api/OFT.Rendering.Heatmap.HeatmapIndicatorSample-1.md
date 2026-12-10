<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.html, scaricata il 2026-11-12 -->

# Struct HeatmapIndicatorSample

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Typed timestamped sample produced by indicator authors. Carries a
nanosecond timestamp and an arbitrary value type — the storage layer
projects it to [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md) via the series'
value projection before committing through an
`IHeatmapSeriesLease`.

Added in ATAS 8.0.15.

```
public readonly struct HeatmapIndicatorSample
```

#### Type Parameters

**`TValue`**

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### HeatmapIndicatorSample(long, TValue)

 Typed timestamped sample produced by indicator authors. Carries a
nanosecond timestamp and an arbitrary value type — the storage layer
projects it to [HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md) via the series'
value projection before committing through an
`IHeatmapSeriesLease`.

```
public HeatmapIndicatorSample(long TimestampNanos, TValue Value)
```

#### Parameters

**`TimestampNanos` long**

**`Value` TValue**

## Properties

### TimestampNanos

```
public long TimestampNanos { get; init; }
```

#### Property Value

**long**

### Value

```
public TValue Value { get; init; }
```

#### Property Value

**TValue**

## Methods

### Deconstruct(out long, out TValue)

```
public void Deconstruct(out long TimestampNanos, out TValue Value)
```

#### Parameters

**`TimestampNanos` long**

**`Value` TValue**

### Equals(HeatmapIndicatorSample)

```
public bool Equals(HeatmapIndicatorSample other)
```

#### Parameters

**`other` [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)**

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

### operator ==(HeatmapIndicatorSample, HeatmapIndicatorSample)

```
public static bool operator ==(HeatmapIndicatorSample left, HeatmapIndicatorSample right)
```

#### Parameters

**`left` [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)**

**`right` [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorSample, HeatmapIndicatorSample)

```
public static bool operator !=(HeatmapIndicatorSample left, HeatmapIndicatorSample right)
```

#### Parameters

**`left` [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)**

**`right` [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)**

#### Returns

**bool**
