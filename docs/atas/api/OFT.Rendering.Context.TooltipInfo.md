<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Context.TooltipInfo.html, scaricata il 2026-11-12 -->

# Struct TooltipInfo

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Context](OFT.Rendering.Context.md)

**Assembly**
OFT.Rendering.dll

 Contains tooltip display information for centralized rendering.

Added in ATAS 8.0.15.

```
public readonly struct TooltipInfo
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### TooltipInfo(string, int, int, Color, Color, Color, RenderFont, bool, int, int)

 Creates tooltip information. [BorderWidth](OFT.Rendering.Context.TooltipInfo.md#OFT_Rendering_Context_TooltipInfo_BorderWidth), [OutlinePointer](OFT.Rendering.Context.TooltipInfo.md#OFT_Rendering_Context_TooltipInfo_OutlinePointer) and [Bounds](OFT.Rendering.Context.TooltipInfo.md#OFT_Rendering_Context_TooltipInfo_Bounds) are set with initializers.

```
public TooltipInfo(string text, int x, int y, Color borderColor, Color backgroundColor, Color textColor, RenderFont font, bool right = true, int xOffset = 20, int yOffset = 12)
```

#### Parameters

**`text` string**

 Tooltip text.

**`x` int**

 X coordinate of the target point.

**`y` int**

 Y coordinate of the target point.

**`borderColor` Color**

 Border and pointer color.

**`backgroundColor` Color**

 Box fill color.

**`textColor` Color**

 Text color.

**`font` [RenderFont](OFT.Rendering.Tools.RenderFont.md)**

 Text font.

**`right` bool**

 Whether the box is placed to the right of the target point.

**`xOffset` int**

 Horizontal gap between the target point and the box.

**`yOffset` int**

 Vertical gap between the target point and the box.

## Fields

### BackgroundColor

 Fill color of the tooltip box.

```
public readonly Color BackgroundColor
```

#### Field Value

**Color**

### BorderColor

 Color of the border and, unless [OutlinePointer](OFT.Rendering.Context.TooltipInfo.md#OFT_Rendering_Context_TooltipInfo_OutlinePointer) is set, of the filled pointer triangle.

```
public readonly Color BorderColor
```

#### Field Value

**Color**

### Font

 Font of the tooltip text.

```
public readonly RenderFont Font
```

#### Field Value

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

### Right

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to place the box to the right of the target point, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to the left.
With [Bounds](OFT.Rendering.Context.TooltipInfo.md#OFT_Rendering_Context_TooltipInfo_Bounds) set, the side is switched when the box does not fit.

```
public readonly bool Right
```

#### Field Value

**bool**

### Text

 Tooltip text. Nothing is drawn when it is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null), empty or `"0"`; lines are separated by `\n`.

```
public readonly string Text
```

#### Field Value

**string**

### TextColor

 Color of the tooltip text.

```
public readonly Color TextColor
```

#### Field Value

**Color**

### X

 X coordinate of the point the tooltip pointer targets, in render context pixels.

```
public readonly int X
```

#### Field Value

**int**

### XOffset

 Horizontal gap between the target point and the near edge of the box, in pixels.

```
public readonly int XOffset
```

#### Field Value

**int**

### Y

 Y coordinate of the point the tooltip pointer targets, in render context pixels.

```
public readonly int Y
```

#### Field Value

**int**

### YOffset

 Vertical gap between the target point and the bottom of the box, in pixels; the box is drawn above the point, or below it when it does not fit in [Bounds](OFT.Rendering.Context.TooltipInfo.md#OFT_Rendering_Context_TooltipInfo_Bounds).

```
public readonly int YOffset
```

#### Field Value

**int**

## Properties

### BorderWidth

 Border thickness; the default preserves the existing tooltip style.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
public float BorderWidth { get; init; }
```

#### Property Value

**float**

### Bounds

 Optional drawing bounds for wrapping and keeping the tooltip visible.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
public Rectangle? Bounds { get; init; }
```

#### Property Value

**Rectangle?**

### OutlinePointer

 Draws a narrow, background-filled pointer with two outlined edges.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
public bool OutlinePointer { get; init; }
```

#### Property Value

**bool**
