<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.html, scaricata il 2026-11-12 -->

# Struct HeatmapMboStatus

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md).[Mbo](OFT.Rendering.Heatmap.Mbo.md)

**Assembly**
OFT.Rendering.dll

 State of the MBO (market by order) data of the heatmap for an instrument, as the `Status` of
`HeatmapMboDataSnapshot`. Check [Kind](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatus_Kind) before using the data.

Added in ATAS 8.0.15.

```
public readonly struct HeatmapMboStatus
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### HeatmapMboStatus(HeatmapMboStatusKind, string, bool)

 Creates a status.

```
public HeatmapMboStatus(HeatmapMboStatusKind kind, string message = "", bool isGracePeriod = false)
```

#### Parameters

**`kind` [HeatmapMboStatusKind](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md)**

 The state of the data.

**`message` string**

 Text for the user that explains the state; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) is stored as an empty string.

**`isGracePeriod` bool**

 Whether a [NoData](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_NoData) state is provisional.

## Properties

### IsGracePeriod

 Whether a [NoData](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_NoData) state is provisional: the history is loaded and empty, and the
first live MBO updates may still arrive (the heatmap shows "Waiting for MBO data..." instead of "no data").

```
public bool IsGracePeriod { get; }
```

#### Property Value

**bool**

### Kind

 The state of the data.

```
public HeatmapMboStatusKind Kind { get; }
```

#### Property Value

**[HeatmapMboStatusKind](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md)**

### Message

 Text for the user that explains the state (localized, except an error, which is the exception type and message);
empty when there is none, for example for [Ok](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_Ok), and [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) in a
`default` value.

```
public string Message { get; }
```

#### Property Value

**string**

## Methods

### Equals(HeatmapMboStatus)

```
public bool Equals(HeatmapMboStatus other)
```

#### Parameters

**`other` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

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

### operator ==(HeatmapMboStatus, HeatmapMboStatus)

```
public static bool operator ==(HeatmapMboStatus left, HeatmapMboStatus right)
```

#### Parameters

**`left` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

**`right` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

#### Returns

**bool**

### operator !=(HeatmapMboStatus, HeatmapMboStatus)

```
public static bool operator !=(HeatmapMboStatus left, HeatmapMboStatus right)
```

#### Parameters

**`left` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

**`right` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

#### Returns

**bool**
