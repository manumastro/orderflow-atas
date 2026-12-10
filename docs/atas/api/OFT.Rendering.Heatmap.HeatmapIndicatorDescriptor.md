<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorDescriptor

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 The static description of a heatmap indicator: its identifier, label and visuals. Built once per indicator type,
usually with `HeatmapIndicatorDescriptorBuilder` (ATAS.Indicators), and shared by all its instances.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorDescriptor
```

**Inheritance**

 object

 HeatmapIndicatorDescriptor

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### HeatmapIndicatorDescriptor(string, string?, IReadOnlyList)

 The static description of a heatmap indicator: its identifier, label and visuals. Built once per indicator type,
usually with `HeatmapIndicatorDescriptorBuilder` (ATAS.Indicators), and shared by all its instances.

```
public HeatmapIndicatorDescriptor(string IndicatorId, string? Label, IReadOnlyList Visuals)
```

#### Parameters

**`IndicatorId` string**

 The identifier of the indicator type; `Describe()` takes it from the
TypeId of the `[HeatmapIndicator]` attribute.

**`Label` string**

 The display name of the indicator, shown in the list of active indicators over the heatmap;
the type identifier is shown when it is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or blank.

**`Visuals` IReadOnlyList**

 The visuals of the indicator, each with a [VisualId](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualDescriptor_VisualId)
unique within the descriptor.

## Properties

### Identity

 Builder-issued identity. Set when the descriptor was built via the
fluent `HeatmapIndicatorDescriptorBuilder`; the state builder uses
this to cross-check supplied visual / series handles. Default value
(no token) for descriptors built via the record literal — those
descriptors do not get the cross-check, but they also cannot mint
handles, so misuse is impossible.

```
public HeatmapIndicatorDescriptorIdentity Identity { get; init; }
```

#### Property Value

**[HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)**

### IndicatorId

 The identifier of the indicator type; `Describe()` takes it from the
TypeId of the `[HeatmapIndicator]` attribute.

```
public string IndicatorId { get; init; }
```

#### Property Value

**string**

### Label

 The display name of the indicator, shown in the list of active indicators over the heatmap;
the type identifier is shown when it is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or blank.

```
public string? Label { get; init; }
```

#### Property Value

**string**

### Visuals

 The visuals of the indicator, each with a [VisualId](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualDescriptor_VisualId)
unique within the descriptor.

```
public IReadOnlyList Visuals { get; init; }
```

#### Property Value

**IReadOnlyList**

## Methods

### Deconstruct(out string, out string?, out IReadOnlyList)

```
public void Deconstruct(out string IndicatorId, out string? Label, out IReadOnlyList Visuals)
```

#### Parameters

**`IndicatorId` string**

**`Label` string**

**`Visuals` IReadOnlyList**

### Equals(HeatmapIndicatorDescriptor?)

```
public bool Equals(HeatmapIndicatorDescriptor? other)
```

#### Parameters

**`other` [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

#### Returns

**bool**

### Equals(object?)

```
public override bool Equals(object? obj)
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

### operator ==(HeatmapIndicatorDescriptor?, HeatmapIndicatorDescriptor?)

```
public static bool operator ==(HeatmapIndicatorDescriptor? left, HeatmapIndicatorDescriptor? right)
```

#### Parameters

**`left` [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

**`right` [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorDescriptor?, HeatmapIndicatorDescriptor?)

```
public static bool operator !=(HeatmapIndicatorDescriptor? left, HeatmapIndicatorDescriptor? right)
```

#### Parameters

**`left` [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

**`right` [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

#### Returns

**bool**
