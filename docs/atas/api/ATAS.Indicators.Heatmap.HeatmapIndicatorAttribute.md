<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorAttribute

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Marks a class as a heatmap indicator type and supplies discovery metadata.
Apply to a concrete class that derives from [HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md)
(or implements [IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md) directly).

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class HeatmapIndicatorAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 HeatmapIndicatorAttribute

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

### HeatmapIndicatorAttribute(string, string?)

 Marks the class as a heatmap indicator with the given type identifier and optional display name.

```
public HeatmapIndicatorAttribute(string id, string? displayName = null)
```

#### Parameters

**`id` string**

 Stable type identifier (TypeId) under which the platform saves the indicator in heatmap templates and
workspaces, in the form `.`, for example `mycompany.vwap-icebergs`.
The vendors `heatmap` and `atas` are reserved for the built-in indicators. Never change it for a released indicator.

**`displayName` string**

 Display name of the indicator. In the indicator list a name resolved through [ResourceType](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md#ATAS_Indicators_Heatmap_HeatmapIndicatorAttribute_ResourceType) and
[DisplayNameKey](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md#ATAS_Indicators_Heatmap_HeatmapIndicatorAttribute_DisplayNameKey) takes precedence; when no such name resolves and this is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty, the class name is shown.

## Properties

### DescriptionKey

 Localisation key for Description.

```
public string? DescriptionKey { get; init; }
```

#### Property Value

**string**

### DisplayName

 Localisable display name. If omitted, the class name is used.

```
public string? DisplayName { get; init; }
```

#### Property Value

**string**

### DisplayNameKey

 Localisation key for DisplayName when ResourceType is set.

```
public string? DisplayNameKey { get; init; }
```

#### Property Value

**string**

### HelpLink

 Optional documentation URL shown in the editor.

```
public string? HelpLink { get; init; }
```

#### Property Value

**string**

### Id

 Stable type identifier, e.g. "heatmap.ohlc-plus". Convention:
"<vendor>.<indicator-name>" using lowercase-with-dots. Must be unique
within all assemblies scanned by discovery.

```
public string Id { get; }
```

#### Property Value

**string**

### ResourceType

 Localisation resource type for DisplayName / Description.

```
public Type? ResourceType { get; init; }
```

#### Property Value

**Type**
