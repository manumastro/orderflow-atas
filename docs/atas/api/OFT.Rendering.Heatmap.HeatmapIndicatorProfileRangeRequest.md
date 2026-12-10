<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.html, scaricata il 2026-11-12 -->

# Struct HeatmapIndicatorProfileRangeRequest

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 A request for market-profile snapshots, passed to [GetProfilesAsync(HeatmapIndicatorProfileRangeRequest, CancellationToken)](OFT.Rendering.Heatmap.IHeatmapIndicatorProfileRangeSource.md#OFT_Rendering_Heatmap_IHeatmapIndicatorProfileRangeSource_GetProfilesAsync_OFT_Rendering_Heatmap_HeatmapIndicatorProfileRangeRequest_System_Threading_CancellationToken_).
All times are in nanoseconds since the Unix epoch.

Added in ATAS 8.0.15.

```
public readonly struct HeatmapIndicatorProfileRangeRequest
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Remarks

 The profile source of the platform heatmap returns the latest snapshot of [Period](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorProfileRangeRequest_Period) and does not filter
it by the times of the request.

## Constructors

### HeatmapIndicatorProfileRangeRequest(HeatmapProfilePeriod, long, long, long)

 A request for market-profile snapshots, passed to [GetProfilesAsync(HeatmapIndicatorProfileRangeRequest, CancellationToken)](OFT.Rendering.Heatmap.IHeatmapIndicatorProfileRangeSource.md#OFT_Rendering_Heatmap_IHeatmapIndicatorProfileRangeSource_GetProfilesAsync_OFT_Rendering_Heatmap_HeatmapIndicatorProfileRangeRequest_System_Threading_CancellationToken_).
All times are in nanoseconds since the Unix epoch.

```
public HeatmapIndicatorProfileRangeRequest(HeatmapProfilePeriod Period, long ViewStartTimeNanos, long ViewEndTimeNanos, long CutoffTimeNanos)
```

#### Parameters

**`Period` [HeatmapProfilePeriod](OFT.Rendering.Heatmap.HeatmapProfilePeriod.md)**

 The profile period to return snapshots for.

**`ViewStartTimeNanos` long**

 The start of the time range the caller is interested in.

**`ViewEndTimeNanos` long**

 The end of the time range the caller is interested in.

**`CutoffTimeNanos` long**

 The time up to which the caller has data, usually equal to
`ViewEndTimeNanos`.

#### Remarks

 The profile source of the platform heatmap returns the latest snapshot of [Period](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorProfileRangeRequest_Period) and does not filter
it by the times of the request.

## Properties

### CutoffTimeNanos

 The time up to which the caller has data, usually equal to
`ViewEndTimeNanos`.

```
public long CutoffTimeNanos { get; init; }
```

#### Property Value

**long**

### Period

 The profile period to return snapshots for.

```
public HeatmapProfilePeriod Period { get; init; }
```

#### Property Value

**[HeatmapProfilePeriod](OFT.Rendering.Heatmap.HeatmapProfilePeriod.md)**

### ViewEndTimeNanos

 The end of the time range the caller is interested in.

```
public long ViewEndTimeNanos { get; init; }
```

#### Property Value

**long**

### ViewStartTimeNanos

 The start of the time range the caller is interested in.

```
public long ViewStartTimeNanos { get; init; }
```

#### Property Value

**long**

## Methods

### Deconstruct(out HeatmapProfilePeriod, out long, out long, out long)

```
public void Deconstruct(out HeatmapProfilePeriod Period, out long ViewStartTimeNanos, out long ViewEndTimeNanos, out long CutoffTimeNanos)
```

#### Parameters

**`Period` [HeatmapProfilePeriod](OFT.Rendering.Heatmap.HeatmapProfilePeriod.md)**

**`ViewStartTimeNanos` long**

**`ViewEndTimeNanos` long**

**`CutoffTimeNanos` long**

### Equals(HeatmapIndicatorProfileRangeRequest)

```
public bool Equals(HeatmapIndicatorProfileRangeRequest other)
```

#### Parameters

**`other` [HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)**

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

### operator ==(HeatmapIndicatorProfileRangeRequest, HeatmapIndicatorProfileRangeRequest)

```
public static bool operator ==(HeatmapIndicatorProfileRangeRequest left, HeatmapIndicatorProfileRangeRequest right)
```

#### Parameters

**`left` [HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)**

**`right` [HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorProfileRangeRequest, HeatmapIndicatorProfileRangeRequest)

```
public static bool operator !=(HeatmapIndicatorProfileRangeRequest left, HeatmapIndicatorProfileRangeRequest right)
```

#### Parameters

**`left` [HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)**

**`right` [HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)**

#### Returns

**bool**
