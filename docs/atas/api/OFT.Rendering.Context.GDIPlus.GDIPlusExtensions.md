<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Context.GDIPlus.GDIPlusExtensions.html, scaricata il 2026-11-12 -->

# Class GDIPlusExtensions

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Context](OFT.Rendering.Context.md).[GDIPlus](OFT.Rendering.Context.GDIPlus.md)

**Assembly**
OFT.Rendering.dll

 Conversions between the backend-neutral drawing tools ([RenderPen](OFT.Rendering.Tools.RenderPen.md), [RenderFont](OFT.Rendering.Tools.RenderFont.md),
[RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)) and the `System.Drawing` (GDI+) objects. In ATAS X builds the pen and font
conversions use the cross-platform `UniversalPen` and `UniversalFont` types instead of `Pen` and `Font`.

```
public static class GDIPlusExtensions
```

**Inheritance**

 object

 GDIPlusExtensions

## Methods

### ToBrush(Color)

 Returns a GDI+ solid brush of `color`. For the known colors `Color.White` and `Color.Black`
it returns the shared system brushes, which must not be disposed; for other colors it creates a new brush that the caller owns.

```
public static SolidBrush ToBrush(this Color color)
```

#### Parameters

**`color` Color**

 Brush color.

#### Returns

**SolidBrush**

 The brush.

### ToGDIPlus(RenderFont?, double)

 Creates a GDI+ font with the family, style and unit of `font` and its size multiplied by `dpiY`.
The caller owns and disposes the result.

Added in ATAS 8.0.15.

```
public static Font? ToGDIPlus(this RenderFont? font, double dpiY = 1)
```

#### Parameters

**`font` [RenderFont](OFT.Rendering.Tools.RenderFont.md)**

 Font to convert, can be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**`dpiY` double**

 Vertical DPI scale applied to the size, 1.0 for 96 DPI.

#### Returns

**Font**

 The new GDI+ font, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `font` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### ToGDIPlus(RenderStringFormat?)

 Creates a GDI+ string format with the alignment, line alignment, format flags and trimming of `stringFormat`.
The caller owns and disposes the result.

Added in ATAS 8.0.15.

```
public static StringFormat? ToGDIPlus(this RenderStringFormat? stringFormat)
```

#### Parameters

**`stringFormat` [RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)**

 Format to convert, can be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

#### Returns

**StringFormat**

 The new GDI+ format, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `stringFormat` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### ToPen(RenderPen, float)

 Creates a GDI+ pen from `renderPen`. Width and arrow cap sizes are multiplied by `scale`;
the line join is `MiterClipped`. The caller owns and disposes the result.

Added in ATAS 8.0.15.

```
public static Pen ToPen(this RenderPen renderPen, float scale = 1)
```

#### Parameters

**`renderPen` [RenderPen](OFT.Rendering.Tools.RenderPen.md)**

 Pen to convert.

**`scale` float**

 Scale factor for the width and cap sizes.

#### Returns

**Pen**

 The new pen.

#### Exceptions

**ArgumentNullException**

 `renderPen` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**ArgumentException**

 The dash pattern of `renderPen` is rejected by GDI+; the error is logged before rethrowing.

### ToRender(Font?, double)

 Converts a GDI+ font to a [RenderFont](OFT.Rendering.Tools.RenderFont.md) with the same family name, size, style, unit and character set.

Added in ATAS 8.0.15.

```
public static RenderFont? ToRender(this Font? font, double dpiY = 1)
```

#### Parameters

**`font` Font**

 Font to convert, can be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**`dpiY` double**

 Ignored; the size is not scaled.

#### Returns

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

 The new render font, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `font` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### ToRender(Pen?)

 Converts a GDI+ pen to a [RenderPen](OFT.Rendering.Tools.RenderPen.md): color, width, dash style, a custom dash pattern and adjustable arrow caps.

Added in ATAS 8.0.15.

```
public static RenderPen? ToRender(this Pen? pen)
```

#### Parameters

**`pen` Pen**

 Pen to convert, can be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

#### Returns

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

 The new render pen, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `pen` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### ToRender(StringFormat?)

 Converts a GDI+ string format to a [RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md) with the same alignment, line alignment, format flags and trimming.

Added in ATAS 8.0.15.

```
public static RenderStringFormat? ToRender(this StringFormat? stringFormat)
```

#### Parameters

**`stringFormat` StringFormat**

 Format to convert, can be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

#### Returns

**[RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)**

 The new render format, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `stringFormat` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).
