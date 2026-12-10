<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Tools.RenderBrush.html, scaricata il 2026-11-12 -->

# Class RenderBrush

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Tools](OFT.Rendering.Tools.md)

**Assembly**
OFT.Rendering.dll

 Defines an object used to fill objects. This class cannot be inherited.

```
public sealed class RenderBrush
```

**Inheritance**

 object

 RenderBrush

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

### RenderBrush()

 Initializes a new solid brush with the default (empty) color.

```
public RenderBrush()
```

### RenderBrush(Color)

 Initializes a new solid brush.

```
public RenderBrush(Color color)
```

#### Parameters

**`color` Color**

 Fill color.

### RenderBrush(Color, Color)

 Initializes a new linear gradient brush; [UseEndColor](OFT.Rendering.Tools.RenderBrush.md#OFT_Rendering_Tools_RenderBrush_UseEndColor) is [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

```
public RenderBrush(Color startColor, Color endColor)
```

#### Parameters

**`startColor` Color**

 Start color of the gradient.

**`endColor` Color**

 End color of the gradient.

## Properties

### EndColor

 Get or set end color for linear gradient.

```
public Color EndColor { get; }
```

#### Property Value

**Color**

 System.Drawing.Color

### StartColor

 Gets or sets the start color for linear gradient or solid color.

```
public Color StartColor { get; }
```

#### Property Value

**Color**

 System.Drawing.Color

### UseEndColor

 Get or set use end color for linear gradient.

```
public bool UseEndColor { get; }
```

#### Property Value

**bool**

 bool

## Methods

### Equals(RenderBrush?)

 Determines whether `other` has the same start color, end color and [UseEndColor](OFT.Rendering.Tools.RenderBrush.md#OFT_Rendering_Tools_RenderBrush_UseEndColor) value.
object.Equals(object) and object.GetHashCode() are not overridden and compare references.

Added in ATAS 8.0.15.

```
public bool Equals(RenderBrush? other)
```

#### Parameters

**`other` [RenderBrush](OFT.Rendering.Tools.RenderBrush.md)**

 Brush to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the brushes are equal; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) for [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).
