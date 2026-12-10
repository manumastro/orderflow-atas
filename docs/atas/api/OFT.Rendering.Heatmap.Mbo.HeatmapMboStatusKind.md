<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.html, scaricata il 2026-11-12 -->

# Enum HeatmapMboStatusKind

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md).[Mbo](OFT.Rendering.Heatmap.Mbo.md)

**Assembly**
OFT.Rendering.dll

 State of the MBO (market by order) data of the heatmap for an instrument; the kind of [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md).

Added in ATAS 8.0.15.

```
public enum HeatmapMboStatusKind
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Unavailable = 0`**

 No MBO data: it is not provided for this instrument or connection, or the live MBO data is not active. Also the default value.

**`Subscribing = 1`**

 The MBO data is being subscribed.

**`LoadingHistory = 2`**

 Subscribed; the MBO history is loading.

**`NoData = 3`**

 The data is loaded but there is nothing to show: no live updates arrive, or nothing matches the filters.

**`Error = 4`**

 Subscribing to, loading or refreshing the MBO data failed; [Message](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatus_Message) holds the error.

**`Ok = 5`**

 The MBO data is available.
