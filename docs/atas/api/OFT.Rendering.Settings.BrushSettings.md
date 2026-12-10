<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Settings.BrushSettings.html, scaricata il 2026-11-12 -->

# Class BrushSettings

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Settings](OFT.Rendering.Settings.md)

**Assembly**
OFT.Rendering.dll

 Editable fill settings (a solid color or a two-color gradient) for indicator and chart properties.
[RenderObject](OFT.Rendering.Settings.RenderSettingsBase-1.md#OFT_Rendering_Settings_RenderSettingsBase_1_RenderObject) is rebuilt as a [RenderBrush](OFT.Rendering.Tools.RenderBrush.md) whenever a property changes.

```
public class BrushSettings : RenderSettingsBase
```

**Inheritance**

 object

 [RenderSettingsBase](OFT.Rendering.Settings.RenderSettingsBase-1.md)<[RenderBrush](OFT.Rendering.Tools.RenderBrush.md)>

 BrushSettings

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

### BrushSettings()

```
public BrushSettings()
```

## Properties

### EndColor

 Gets or sets the second color of the gradient; used only when [UseEndColor](OFT.Rendering.Settings.BrushSettings.md#OFT_Rendering_Settings_BrushSettings_UseEndColor) is [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool). In classic WPF it is a WPF color.

```
[Display(ResourceType = typeof(Strings), Name = "EndColor", Order = 2)]
public Color EndColor { get; set; }
```

#### Property Value

**Color**

### StartColor

 Gets or sets the solid fill color or the first color of the gradient. In classic WPF it is a WPF color.

```
[Display(ResourceType = typeof(Strings), Name = "StartColor", Order = 1)]
public Color StartColor { get; set; }
```

#### Property Value

**Color**

### UseEndColor

 Gets or sets whether the fill is a gradient from `StartColor` to `EndColor`; when [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) only `StartColor` is used.

```
[Display(ResourceType = typeof(Strings), Name = "UseEndColor", Order = 3)]
public bool UseEndColor { get; set; }
```

#### Property Value

**bool**

## Methods

### Clone()

 Creates a new settings object with the same property values. The copy builds its own render object.

```
public override object Clone()
```

#### Returns

**object**

 The copy.

### CreateDefaultRenderObject()

 Returns a transparent solid brush, used until a property is changed.

```
protected override RenderBrush CreateDefaultRenderObject()
```

#### Returns

**[RenderBrush](OFT.Rendering.Tools.RenderBrush.md)**

 A transparent [RenderBrush](OFT.Rendering.Tools.RenderBrush.md).

### GenerateRenderObject()

 Generates the render object based on the current settings.

```
protected override RenderBrush GenerateRenderObject()
```

#### Returns

**[RenderBrush](OFT.Rendering.Tools.RenderBrush.md)**

 The generated render object.
