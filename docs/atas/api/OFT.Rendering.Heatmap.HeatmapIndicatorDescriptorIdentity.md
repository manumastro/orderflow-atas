<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.html, scaricata il 2026-11-12 -->

# Struct HeatmapIndicatorDescriptorIdentity

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Opaque token identifying a descriptor instance produced by the fluent
builder. Visual / series handles carry this token so the state builder can
verify they belong to the descriptor they are being used against. Authors
rarely interact with this type — minted by `HeatmapIndicatorDescriptorBuilder`,
stored on the descriptor, compared internally. Calling
[Create()](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md#OFT_Rendering_Heatmap_HeatmapIndicatorDescriptorIdentity_Create) directly returns a fresh, unrelated identity that
will not match any other identity in the system.

Added in ATAS 8.0.15.

```
public readonly struct HeatmapIndicatorDescriptorIdentity
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Methods

### Create()

 Mint a fresh identity. Used internally by
`HeatmapIndicatorDescriptorBuilder`; authors should not call this.
Two identities returned from [Create()](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md#OFT_Rendering_Heatmap_HeatmapIndicatorDescriptorIdentity_Create) are always unequal.

```
public static HeatmapIndicatorDescriptorIdentity Create()
```

#### Returns

**[HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

### Equals(HeatmapIndicatorDescriptorIdentity)

```
public bool Equals(HeatmapIndicatorDescriptorIdentity other)
```

#### Parameters

**`other` [HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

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

### operator ==(HeatmapIndicatorDescriptorIdentity, HeatmapIndicatorDescriptorIdentity)

```
public static bool operator ==(HeatmapIndicatorDescriptorIdentity left, HeatmapIndicatorDescriptorIdentity right)
```

#### Parameters

**`left` [HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

**`right` [HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorDescriptorIdentity, HeatmapIndicatorDescriptorIdentity)

```
public static bool operator !=(HeatmapIndicatorDescriptorIdentity left, HeatmapIndicatorDescriptorIdentity right)
```

#### Parameters

**`left` [HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

**`right` [HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

#### Returns

**bool**
