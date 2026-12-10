<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicator.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Author-facing entry points for the heatmap indicator API. The non-generic
`HeatmapIndicator` coexists with the generic
[HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md) base class — different arities
disambiguate them at the type system level.

Added in ATAS 8.0.15.

```
public static class HeatmapIndicator
```

**Inheritance**

 object

 HeatmapIndicator

## Methods

### Describe(string, string?)

 Begin describing a heatmap indicator. The returned builder yields visual
and series handles that the author captures into `static readonly`
fields; the runtime [IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md) that backs the
indicator is materialised lazily by the base class.

```
public static HeatmapIndicatorDescriptorBuilder Describe(string indicatorId, string? label = null)
```

#### Parameters

**`indicatorId` string**

**`label` string**

#### Returns

**[HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md)**

### Describe(string?)

 Typed overload that resolves the indicator id and label from the
[HeatmapIndicatorAttribute](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md) applied to `TSelf`.
Equivalent to [Describe(string?)](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_Describe__1_System_String_) but
callable from any context (tests, factories) — author code inside the
static constructor of an indicator should prefer the inherited base-class
helper, which yields the shorter `Describe()` spelling.

```
public static HeatmapIndicatorDescriptorBuilder Describe(string? labelOverride = null) where TSelf : IHeatmapIndicator
```

#### Parameters

**`labelOverride` string**

#### Returns

**[HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md)**

#### Type Parameters

**`TSelf`**
