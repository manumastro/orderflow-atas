<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Settings.PenSettings.html, scaricata il 2026-11-12 -->

# Class PenSettings

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Settings](OFT.Rendering.Settings.md)

**Assembly**
OFT.Rendering.dll

 Represents settings for a pen used for rendering.

```
[TypeConverter(typeof(ExpandableObjectConverter))]
public class PenSettings : RenderSettingsBase
```

**Inheritance**

 object

 [RenderSettingsBase](OFT.Rendering.Settings.RenderSettingsBase-1.md)<[RenderPen](OFT.Rendering.Tools.RenderPen.md)>

 PenSettings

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

### PenSettings()

```
public PenSettings()
```

## Properties

### Color

 Get or set the color of the pen.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Common", Order = 20)]
public Color Color { get; set; }
```

#### Property Value

**Color**

### LineDashStyle

 Get or set the line dash style of the pen.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "LineDashStyle", GroupName = "Common", Order = 30)]
public LineDashStyle LineDashStyle { get; set; }
```

#### Property Value

**[LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)**

### Width

 Get or set the width of the pen.

```
[Display(ResourceType = typeof(Strings), Name = "Width", GroupName = "Common", Order = 40)]
[Range(1, 30)]
public int Width { get; set; }
```

#### Property Value

**int**

## Methods

### Clone()

 Creates a new [PenSettings](OFT.Rendering.Settings.PenSettings.md) with the same color, dash style and width.

```
public override object Clone()
```

#### Returns

**object**

 The copy.

### CreateDefaultRenderObject()

 Creates the default render object.

```
protected override RenderPen CreateDefaultRenderObject()
```

#### Returns

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

 The default render object.

### Equals(PenSettings)

 Compares the color, width and dash style with another pen settings object.

```
protected bool Equals(PenSettings other)
```

#### Parameters

**`other` [PenSettings](OFT.Rendering.Settings.PenSettings.md)**

 Settings to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the color, width and dash style are equal.

### Equals(object?)

 Determines whether `obj` is a [PenSettings](OFT.Rendering.Settings.PenSettings.md) with the same color, width and dash style.

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

 Object to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the settings are equal.

### GenerateRenderObject()

 Generates the render object based on the current settings.

```
protected override RenderPen GenerateRenderObject()
```

#### Returns

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

 The generated render object.

### GetHashCode()

 Returns a hash code computed from the color, width and dash style.
The values are mutable, so do not change a settings object while it is a key in a hash-based collection.

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code.

## Operators

### operator ==(PenSettings?, PenSettings?)

 Determines whether two pen settings have the same color, width and dash style; two [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) values are equal.

```
public static bool operator ==(PenSettings? left, PenSettings? right)
```

#### Parameters

**`left` [PenSettings](OFT.Rendering.Settings.PenSettings.md)**

 First settings.

**`right` [PenSettings](OFT.Rendering.Settings.PenSettings.md)**

 Second settings.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the settings are equal.

### operator !=(PenSettings?, PenSettings?)

 Determines whether two pen settings differ in color, width or dash style.

```
public static bool operator !=(PenSettings? left, PenSettings? right)
```

#### Parameters

**`left` [PenSettings](OFT.Rendering.Settings.PenSettings.md)**

 First settings.

**`right` [PenSettings](OFT.Rendering.Settings.PenSettings.md)**

 Second settings.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the settings are not equal.
