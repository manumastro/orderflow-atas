<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Tools.RenderStringFormat.html, scaricata il 2026-11-12 -->

# Class RenderStringFormat

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Tools](OFT.Rendering.Tools.md)

**Assembly**
OFT.Rendering.dll

 Encapsulates text layout information (such as alignment, orientation and tab stops) display manipulations (such as
ellipsis insertion and national digit substitution) and OpenType features. This class cannot be inherited.

```
public sealed class RenderStringFormat
```

**Inheritance**

 object

 RenderStringFormat

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [GDIPlusExtensions.ToGDIPlus(RenderStringFormat?)](OFT.Rendering.Context.GDIPlus.GDIPlusExtensions.md#OFT_Rendering_Context_GDIPlus_GDIPlusExtensions_ToGDIPlus_OFT_Rendering_Tools_RenderStringFormat_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### RenderStringFormat()

```
public RenderStringFormat()
```

## Properties

### Alignment

 Gets or sets text alignment information on the vertical plane.

```
public StringAlignment Alignment { get; set; }
```

#### Property Value

**StringAlignment**

 A OFT.Rendering.RenderStringAlignment enumeration that specifies text alignment information.

### FormatFlags

 Gets or sets a OFT.Rendering.RenderStringFormatFlags enumeration that contains formatting
information.

```
public StringFormatFlags FormatFlags { get; set; }
```

#### Property Value

**StringFormatFlags**

 A OFT.Rendering.RenderStringFormatFlags enumeration that contains formatting information.

### LineAlignment

 Gets or sets the line alignment on the horizontal plane.

```
public StringAlignment LineAlignment { get; set; }
```

#### Property Value

**StringAlignment**

 A OFT.Rendering.RenderStringAlignment enumeration that represents the line alignment.

### Trimming

 Gets or sets the OFT.Rendering.RenderStringTrimming enumeration for this
OFT.Rendering.StringFormat object.

```
public StringTrimming Trimming { get; set; }
```

#### Property Value

**StringTrimming**

 A OFT.Rendering.RenderStringTrimming enumeration that indicates how text drawn with this
OFT.Rendering.StringFormat object is trimmed when it exceeds the edges of the layout rectangle.

## Methods

### Clone()

 Creates a new format with the same alignment, line alignment, format flags and trimming.

```
public RenderStringFormat Clone()
```

#### Returns

**[RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)**

 The copy.

### Equals(RenderStringFormat?)

 Determines whether `other` has the same alignment, line alignment, format flags and trimming.

Added in ATAS 8.0.15.

```
public bool Equals(RenderStringFormat? other)
```

#### Parameters

**`other` [RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)**

 Format to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the formats are equal; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) for [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### Equals(object?)

 Determines whether `obj` is a [RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md) with the same values; see [Equals(RenderStringFormat?)](OFT.Rendering.Tools.RenderStringFormat.md#OFT_Rendering_Tools_RenderStringFormat_Equals_OFT_Rendering_Tools_RenderStringFormat_).

Added in ATAS 8.0.15.

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

 Object to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the formats are equal.

### GetHashCode()

 Returns a hash code computed from the alignment, format flags, line alignment and trimming.
The properties are mutable, so do not change a format while it is a key in a hash-based collection.

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code.

### ToString()

 Converts this OFT.Rendering.StringFormat object to a human-readable string.

```
public override string ToString()
```

#### Returns

**string**

 A string representation of this OFT.Rendering.StringFormat object.
