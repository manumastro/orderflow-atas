<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Settings.FontSetting.html, scaricata il 2026-11-12 -->

# Class FontSetting

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Settings](OFT.Rendering.Settings.md)

**Assembly**
OFT.Rendering.dll

 Class that represents rendering settings for fonts.

```
public class FontSetting : RenderSettingsBase
```

**Inheritance**

 object

 [RenderSettingsBase](OFT.Rendering.Settings.RenderSettingsBase-1.md)<[RenderFont](OFT.Rendering.Tools.RenderFont.md)>

 FontSetting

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

### FontSetting()

 Initializes a new instance of the [FontSetting](OFT.Rendering.Settings.FontSetting.md) class with default settings.

```
public FontSetting()
```

### FontSetting(string, int)

 Initializes a new instance of the [FontSetting](OFT.Rendering.Settings.FontSetting.md) class with the specified font family and size.

```
public FontSetting(string fontFamily, int size)
```

#### Parameters

**`fontFamily` string**

 The font family name.

**`size` int**

 The size of the font.

## Properties

### Bold

 Gets or sets a value indicating whether the font is bold.

```
[Display(ResourceType = typeof(Strings), Name = "Bold", Order = 3)]
public bool Bold { get; set; }
```

#### Property Value

**bool**

### FontFamily

 Gets or sets the font family name.

```
[Display(ResourceType = typeof(Strings), Name = "FontFamily", Order = 2)]
[ComboBoxEditor(typeof(FontSetting.FontFamiliesSource), IsTextEditable = true, AutoComplete = true)]
public string FontFamily { get; set; }
```

#### Property Value

**string**

### Italic

 Gets or sets a value indicating whether the font is italic.

```
[Display(ResourceType = typeof(Strings), Name = "Italic", Order = 3)]
public bool Italic { get; set; }
```

#### Property Value

**bool**

### Size

 Gets or sets the size of the font.

```
[Range(1, 100)]
[Display(ResourceType = typeof(Strings), Name = "Size", Order = 1)]
public int Size { get; set; }
```

#### Property Value

**int**

### Strikeout

 Gets or sets a value indicating whether the font is strikeout.

```
[Display(ResourceType = typeof(Strings), Name = "Strikeout", Order = 5)]
public bool Strikeout { get; set; }
```

#### Property Value

**bool**

### Underline

 Gets or sets a value indicating whether the font is underlined.

```
[Display(ResourceType = typeof(Strings), Name = "Underline", Order = 4)]
public bool Underline { get; set; }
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

 Creates the default render object.

```
protected override RenderFont CreateDefaultRenderObject()
```

#### Returns

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

 The default render object.

### Equals(FontSetting)

 Compares the font family (ordinal, case-sensitive), size and style flags with another font setting.

```
protected bool Equals(FontSetting other)
```

#### Parameters

**`other` [FontSetting](OFT.Rendering.Settings.FontSetting.md)**

 Setting to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when all values are equal.

### Equals(object?)

 Determines whether `obj` is a [FontSetting](OFT.Rendering.Settings.FontSetting.md) with the same font family, size and style flags.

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
protected override RenderFont GenerateRenderObject()
```

#### Returns

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

 The generated render object.

### GetHashCode()

 Returns a hash code computed from the font family, size and style flags.
The values are mutable, so do not change a setting while it is a key in a hash-based collection.

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code.

### ToString()

 Returns a string that represents the current font setting.

```
public override string ToString()
```

#### Returns

**string**

 A string that represents the current font setting.

## Operators

### operator ==(FontSetting?, FontSetting?)

 Determines whether two font settings have the same font family, size and style flags; two [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) values are equal.

```
public static bool operator ==(FontSetting? left, FontSetting? right)
```

#### Parameters

**`left` [FontSetting](OFT.Rendering.Settings.FontSetting.md)**

 First setting.

**`right` [FontSetting](OFT.Rendering.Settings.FontSetting.md)**

 Second setting.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the settings are equal.

### operator !=(FontSetting?, FontSetting?)

 Determines whether two font settings differ in font family, size or style flags.

```
public static bool operator !=(FontSetting? left, FontSetting? right)
```

#### Parameters

**`left` [FontSetting](OFT.Rendering.Settings.FontSetting.md)**

 First setting.

**`right` [FontSetting](OFT.Rendering.Settings.FontSetting.md)**

 Second setting.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the settings are not equal.
