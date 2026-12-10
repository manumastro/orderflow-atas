<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorColorScheme

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Polymorphic colour specification carried on
[ColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_ColorScheme) for multi-colour
visuals. Single-colour visuals use the flat
[Color](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_Color) shortcut and ignore this.
Extend by adding new `record` derivatives — the renderer dispatches
via pattern matching, so adding a scheme doesn't break existing call sites.

Added in ATAS 8.0.15.

```
public abstract record HeatmapIndicatorColorScheme
```

**Inheritance**

 object

 HeatmapIndicatorColorScheme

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

### HeatmapIndicatorColorScheme()

```
protected HeatmapIndicatorColorScheme()
```

### HeatmapIndicatorColorScheme(HeatmapIndicatorColorScheme)

```
protected HeatmapIndicatorColorScheme(HeatmapIndicatorColorScheme original)
```

#### Parameters

**`original` [HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)**

## Properties

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

## Methods

### Equals(HeatmapIndicatorColorScheme?)

```
public virtual bool Equals(HeatmapIndicatorColorScheme? other)
```

#### Parameters

**`other` [HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)**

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

### PrintMembers(StringBuilder)

```
protected virtual bool PrintMembers(StringBuilder builder)
```

#### Parameters

**`builder` StringBuilder**

#### Returns

**bool**

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(HeatmapIndicatorColorScheme?, HeatmapIndicatorColorScheme?)

```
public static bool operator ==(HeatmapIndicatorColorScheme? left, HeatmapIndicatorColorScheme? right)
```

#### Parameters

**`left` [HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)**

**`right` [HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorColorScheme?, HeatmapIndicatorColorScheme?)

```
public static bool operator !=(HeatmapIndicatorColorScheme? left, HeatmapIndicatorColorScheme? right)
```

#### Parameters

**`left` [HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)**

**`right` [HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)**

#### Returns

**bool**
