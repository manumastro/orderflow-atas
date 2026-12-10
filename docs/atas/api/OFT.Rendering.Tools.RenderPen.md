<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Tools.RenderPen.html, scaricata il 2026-11-12 -->

# Class RenderPen

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Tools](OFT.Rendering.Tools.md)

**Assembly**
OFT.Rendering.dll

 Defines an object used to draw lines and curves. This class cannot be inherited.

```
public sealed class RenderPen
```

**Inheritance**

 object

 RenderPen

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [GDIPlusExtensions.ToPen(RenderPen, float)](OFT.Rendering.Context.GDIPlus.GDIPlusExtensions.md#OFT_Rendering_Context_GDIPlus_GDIPlusExtensions_ToPen_OFT_Rendering_Tools_RenderPen_System_Single_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### RenderPen(Color)

 Initializes a new instance of the OFT.Rendering.Pen class with the specified color.

```
public RenderPen(Color color)
```

#### Parameters

**`color` Color**

 A System.Drawing.Color structure that indicates the color of this OFT.Rendering.Pen.

### RenderPen(Color, DashStyle)

 Initializes a new pen of width 1 with the specified color and dash style.

```
public RenderPen(Color color, DashStyle dashStyle)
```

#### Parameters

**`color` Color**

 Pen color.

**`dashStyle` DashStyle**

 Dash style of the lines.

### RenderPen(Color, float)

 Initializes a new instance of the OFT.Rendering.Pen class with the specified System.Drawing.Color and OFT.Rendering.Pen.Width properties.

```
public RenderPen(Color color, float width)
```

#### Parameters

**`color` Color**

 A System.Drawing.Color structure that indicates the color of this OFT.Rendering.Pen.

**`width` float**

 A value indicating the width of this OFT.Rendering.Pen.

### RenderPen(Color, float, DashStyle)

 Initializes a new pen with the specified color, width and dash style.

```
public RenderPen(Color color, float width, DashStyle dashStyle)
```

#### Parameters

**`color` Color**

 Pen color.

**`width` float**

 Pen width; must be positive.

**`dashStyle` DashStyle**

 Dash style of the lines.

#### Exceptions

**ArgumentOutOfRangeException**

 `width` is zero or negative.

## Properties

### Color

 Gets or sets the color of this OFT.Rendering.Pen.

```
public Color Color { get; }
```

#### Property Value

**Color**

 A System.Drawing.Color structure that represents the color of this OFT.Rendering.Pen.

### CustomEndCap

 Gets or sets a custom cap to use at the end of lines drawn with this OFT.Rendering.RenderPen.

```
public RenderAdjustableArrowCap? CustomEndCap { get; set; }
```

#### Property Value

**[RenderAdjustableArrowCap](OFT.Rendering.Tools.RenderAdjustableArrowCap.md)**

 A OFT.Rendering.RenderCustomLineCap that represents the cap used at the end of lines drawn with this OFT.Rendering.RenderPen.

### CustomStartCap

 Gets or sets a custom cap to use at the beginning of lines drawn with this OFT.Rendering.RenderPen.

```
public RenderAdjustableArrowCap? CustomStartCap { get; set; }
```

#### Property Value

**[RenderAdjustableArrowCap](OFT.Rendering.Tools.RenderAdjustableArrowCap.md)**

 A OFT.Rendering.RenderCustomLineCap that represents the cap used at the beginning of lines drawn with this OFT.Rendering.RenderPen.

### DashPattern

 Gets or sets an array of custom dashes and spaces.

```
public float[]? DashPattern { get; set; }
```

#### Property Value

**float[]**

 An array of real numbers that specifies the lengths of alternating dashes and spaces in dashed lines.

### DashStyle

 Gets or sets the style used for dashed lines drawn with this OFT.Rendering.RenderPen.

```
public DashStyle DashStyle { get; set; }
```

#### Property Value

**DashStyle**

 A OFT.Rendering.DashStyle that represents the style used for dashed lines drawn with this OFT.Rendering.RenderPen.

### Width

 Gets or sets the width of this OFT.Rendering.Pen, in units of the OFT.Rendering.Graphics object used for drawing.

```
public float Width { get; set; }
```

#### Property Value

**float**

 The width of this OFT.Rendering.Pen.

## Methods

### Equals(RenderPen?)

 Determines whether `other` draws the same lines: equal color and dash style, widths that differ by less than 0.1,
and equal dash pattern and caps. A cap or dash pattern that is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) on this pen is not compared.

```
public bool Equals(RenderPen? other)
```

#### Parameters

**`other` [RenderPen](OFT.Rendering.Tools.RenderPen.md)**

 Pen to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the pens are equal; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) for [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### Equals(object?)

 Determines whether `obj` is a [RenderPen](OFT.Rendering.Tools.RenderPen.md) equal to this pen; see [Equals(RenderPen?)](OFT.Rendering.Tools.RenderPen.md#OFT_Rendering_Tools_RenderPen_Equals_OFT_Rendering_Tools_RenderPen_).

Added in ATAS 8.0.15.

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

 Object to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the pens are equal.

### GetHashCode()

 Returns a hash code computed from the color, dash style, width rounded to one decimal place, caps and dash pattern.

Added in ATAS 8.0.15.

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code.
