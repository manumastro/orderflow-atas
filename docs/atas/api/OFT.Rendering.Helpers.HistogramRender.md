<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Helpers.HistogramRender.html, scaricata il 2026-11-12 -->

# Class HistogramRender

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Helpers](OFT.Rendering.Helpers.md)

**Assembly**
OFT.Rendering.dll

 Draws a horizontal histogram, one bar per price row (the DOM indicator draws the order book with it). Rows added
with [AddPrice(int, int, int, int)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_AddPrice_System_Int32_System_Int32_System_Int32_System_Int32_) in their order along the price axis are merged into polygons: adjacent rows of the
same length share one outline, so a thousand rows do not become a thousand rectangles. [Draw(RenderContext, Color, bool, bool)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Draw_OFT_Rendering_Context_RenderContext_System_Drawing_Color_System_Boolean_System_Boolean_)
paints the result; [Clear()](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Clear) starts the next frame.

```
public class HistogramRender
```

**Inheritance**

 object

 HistogramRender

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

### HistogramRender(bool)

 Creates a histogram whose bars grow from the zero line to the right (`leftToRight` true) or to the left.

```
public HistogramRender(bool leftToRight)
```

#### Parameters

**`leftToRight` bool**

### HistogramRender(bool, bool)

 Creates a histogram whose bars grow from the zero line to the right (`leftToRight` true) or
to the left, with the initial [Transparent](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Transparent) value.

```
public HistogramRender(bool leftToRight, bool transparent)
```

#### Parameters

**`leftToRight` bool**

**`transparent` bool**

## Properties

### DirectMode

 When true, every pixel row is kept on its own with the longest bar added for it and painted as a filled
rectangle, without merging rows into polygons. Fits price rows thinner than a pixel; set it before the first
[AddPrice(int, int, int, int)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_AddPrice_System_Int32_System_Int32_System_Int32_System_Int32_).

Added in ATAS 8.0.15.

```
public bool DirectMode { get; set; }
```

#### Property Value

**bool**

### Transparent

 When true, [AddPrice(int, int, int, int)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_AddPrice_System_Int32_System_Int32_System_Int32_System_Int32_) keeps nothing and [Draw(RenderContext, Color, bool, bool)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Draw_OFT_Rendering_Context_RenderContext_System_Drawing_Color_System_Boolean_System_Boolean_) paints nothing.

```
public bool Transparent { get; set; }
```

#### Property Value

**bool**

## Methods

### AddPrice(int, int, int, int)

 Adds the bar of one price row: from the zero line at `zeroX` to `x`, between
`upperY` and `bottomY` (screen coordinates, `upperY` is the
smaller one). Add the rows in their order along the price axis, so that adjacent rows merge. A row with
`x` equal to `zeroX` (no value) is skipped, as is every row while
[Transparent](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Transparent) is set.

```
public void AddPrice(int zeroX, int x, int bottomY, int upperY)
```

#### Parameters

**`zeroX` int**

**`x` int**

**`bottomY` int**

**`upperY` int**

### Clear()

 Drops the rows added so far; the buffers are kept for the next frame.

Added in ATAS 8.0.15.

```
public void Clear()
```

### Draw(RenderContext, Color, bool)

 Paints the rows added since [Clear()](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Clear), the zero line included ([Draw(RenderContext, Color, bool, bool)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Draw_OFT_Rendering_Context_RenderContext_System_Drawing_Color_System_Boolean_System_Boolean_) with `drawZeroValues` true).

```
public void Draw(RenderContext context, Color fillingBrush, bool fill)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`fillingBrush` Color**

**`fill` bool**

### Draw(RenderContext, Color, bool, bool)

 Paints the rows added since [Clear()](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Clear): the outline of every merged polygon in
`fillingBrush`, and its inside too when `fill` is true. With
`drawZeroValues` false the outline is cut where it returns to the zero line, so rows without a
value get no line along the zero line. Nothing is painted for a fully transparent color.

Added in ATAS 8.0.15.

```
public void Draw(RenderContext context, Color fillingBrush, bool fill, bool drawZeroValues)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`fillingBrush` Color**

**`fill` bool**

**`drawZeroValues` bool**
