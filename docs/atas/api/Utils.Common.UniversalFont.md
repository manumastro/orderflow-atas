<!-- Fonte: https://docs.atas.net/api/Utils.Common.UniversalFont.html, scaricata il 2026-11-12 -->

# Class UniversalFont

**Namespace**
Utils.[Common](Utils.Common.md)

**Assembly**
Utils.Common.dll

 The cross-platform replacement of `System.Drawing.Font` in ATAS X builds: an immutable description of a font
(family name, size, style, unit) that owns no native resources and needs no disposal. Indicators built for ATAS X use it
in place of `Font`, and the font references of indicators compiled for the classic platform are retargeted to it when
they are loaded on ATAS X. The classic platform build uses `System.Drawing.Font` instead. The family name is not checked
against the installed fonts.

Added in ATAS 8.0.15.

```
public sealed class UniversalFont
```

**Inheritance**

 object

 UniversalFont

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### UniversalFont(string, float, FontStyle)

 Creates a font with the size in points.

```
public UniversalFont(string fontFamily, float size, FontStyle style)
```

#### Parameters

**`fontFamily` string**

 The name of the font family.

**`size` float**

 The em-size, in points.

**`style` FontStyle**

 The style of the font.

### UniversalFont(string, float, FontStyle, GraphicsUnit)

 Creates a font with the size in the given unit.

```
public UniversalFont(string fontFamily, float size, FontStyle style, GraphicsUnit unit)
```

#### Parameters

**`fontFamily` string**

 The name of the font family.

**`size` float**

 The em-size, in `unit` units.

**`style` FontStyle**

 The style of the font.

**`unit` GraphicsUnit**

 The unit of `size`.

### UniversalFont(string, float, FontStyle, GraphicsUnit, byte)

 Creates a font with the size in the given unit and the given GDI character set.

```
public UniversalFont(string fontFamily, float size, FontStyle style, GraphicsUnit unit, byte gdiCharSet)
```

#### Parameters

**`fontFamily` string**

 The name of the font family.

**`size` float**

 The em-size, in `unit` units.

**`style` FontStyle**

 The style of the font.

**`unit` GraphicsUnit**

 The unit of `size`.

**`gdiCharSet` byte**

 The GDI character set.

### UniversalFont(UniversalFontFamily, float, FontStyle, GraphicsUnit, byte)

 Creates a font of the given family with the size in the given unit and the given GDI character set.

```
public UniversalFont(UniversalFontFamily fontFamily, float size, FontStyle style, GraphicsUnit unit, byte gdiCharSet)
```

#### Parameters

**`fontFamily` [UniversalFontFamily](Utils.Common.UniversalFontFamily.md)**

 The font family.

**`size` float**

 The em-size, in `unit` units.

**`style` FontStyle**

 The style of the font.

**`unit` GraphicsUnit**

 The unit of `size`.

**`gdiCharSet` byte**

 The GDI character set.

## Properties

### FontFamily

 The font family.

```
public UniversalFontFamily FontFamily { get; }
```

#### Property Value

**[UniversalFontFamily](Utils.Common.UniversalFontFamily.md)**

### GdiCharSet

 The GDI character set passed to the chart renderer; 0 for the constructors that do not take it.

```
public byte GdiCharSet { get; }
```

#### Property Value

**byte**

### Size

 The em-size of the font, in [Unit](Utils.Common.UniversalFont.md#Utils_Common_UniversalFont_Unit) units.

```
public float Size { get; }
```

#### Property Value

**float**

### Style

 The style of the font: bold, italic, underline, strikeout or a combination.

```
public FontStyle Style { get; }
```

#### Property Value

**FontStyle**

### Unit

 The unit of [Size](Utils.Common.UniversalFont.md#Utils_Common_UniversalFont_Size); System.Drawing.GraphicsUnit.Point for the constructors that do not take it.

```
public GraphicsUnit Unit { get; }
```

#### Property Value

**GraphicsUnit**
