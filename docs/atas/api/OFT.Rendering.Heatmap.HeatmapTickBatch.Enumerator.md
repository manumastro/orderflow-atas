<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapTickBatch.Enumerator.html, scaricata il 2026-11-12 -->

# Struct HeatmapTickBatch.Enumerator

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Allocation-free enumerator over the ticks of a [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md).

Added in ATAS 8.0.15.

```
public struct HeatmapTickBatch.Enumerator
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### Enumerator(ReadOnlyMemory)

 Creates an enumerator positioned before the first tick.

```
public Enumerator(ReadOnlyMemory memory)
```

#### Parameters

**`memory` ReadOnlyMemory**

 The ticks to enumerate.

## Properties

### Current

 The tick at the current position; valid after [MoveNext()](OFT.Rendering.Heatmap.HeatmapTickBatch.Enumerator.md#OFT_Rendering_Heatmap_HeatmapTickBatch_Enumerator_MoveNext) returned true.

```
public HeatmapTradeTick Current { get; }
```

#### Property Value

**[HeatmapTradeTick](OFT.Rendering.Heatmap.HeatmapTradeTick.md)**

## Methods

### MoveNext()

 Advances to the next tick.

```
public bool MoveNext()
```

#### Returns

**bool**

 True when there is a next tick; false at the end of the batch.
