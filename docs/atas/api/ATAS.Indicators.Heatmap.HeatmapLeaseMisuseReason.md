<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapLeaseMisuseReason.html, scaricata il 2026-11-12 -->

# Enum HeatmapLeaseMisuseReason

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Why a [HeatmapLeaseMisuseException](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.md) was thrown. Lets callers
distinguish misuse classes without parsing the message text.

Added in ATAS 8.0.15.

```
public enum HeatmapLeaseMisuseReason
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`LeaseAlreadyHeld = 0`**

 [BeginUpdate()](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_BeginUpdate) was called while a previous
lease was still in flight. The platform serialises every callback on
a single per-instance task, so this almost always means the indicator
passed the lease across an `await` point or to a background task.

**`WrongDescriptor = 1`**

 A [HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md) minted from one descriptor was
presented to a state built from a different descriptor.

**`UnknownVisual = 2`**

 A handle's visual id is not present in the state — typically a stale
handle that survived a descriptor rebuild.

**`WrongVisual = 3`**

 A [HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md) was presented to the
wrong visual lease.

**`UnknownSeries = 4`**

 A series handle's id is not present on the visual — typically a stale
handle from a previous descriptor revision.

**`MissingValueProjection = 5`**

 A series handle was minted via the decimal fast-path
([Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, HeatmapIndicatorVisualStyle?, string?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md#ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_Series_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_OFT_Rendering_Heatmap_HeatmapIndicatorValueKind_OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_System_String_System_String_))
but the runtime `TValue` is not decimal. Use the
generic `Series(..., valueProjection)` overload to
bind a projection at descriptor build time.
