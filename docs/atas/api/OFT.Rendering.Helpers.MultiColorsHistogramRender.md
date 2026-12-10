<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Helpers.MultiColorsHistogramRender.html, scaricata il 2026-11-12 -->

# Class MultiColorsHistogramRender

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Helpers](OFT.Rendering.Helpers.md)

**Assembly**
OFT.Rendering.dll

 A [HistogramRender](OFT.Rendering.Helpers.HistogramRender.md) with a color per row: one histogram per color, painted one after another.

```
public class MultiColorsHistogramRender
```

**Inheritance**

 object

 MultiColorsHistogramRender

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

### MultiColorsHistogramRender(Color, bool)

 Creates the histograms with one for `baseColor` ready; the bars grow from the zero line to
the right (`leftToRight` true) or to the left. A histogram for any other color is created
when its first row is added.

```
public MultiColorsHistogramRender(Color baseColor, bool leftToRight)
```

#### Parameters

**`baseColor` Color**

**`leftToRight` bool**

## Properties

### DirectMode

 [DirectMode](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_DirectMode) of every histogram, the ones created later included.

Added in ATAS 8.0.15.

```
public bool DirectMode { get; set; }
```

#### Property Value

**bool**

## Methods

### AddPrice(int, int, int, int, Color)

 Adds the bar of one price row in `color`; see [AddPrice(int, int, int, int)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_AddPrice_System_Int32_System_Int32_System_Int32_System_Int32_) for the coordinates.
Rows merge only with the adjacent rows of the same color.

```
public void AddPrice(int zeroX, int x, int bottomY, int upperY, Color color)
```

#### Parameters

**`zeroX` int**

**`x` int**

**`bottomY` int**

**`upperY` int**

**`color` Color**

### Clear()

 Drops the rows of every color; the histograms are kept for the next frame.

Added in ATAS 8.0.15.

```
public void Clear()
```

### Draw(RenderContext, bool)

 Paints every histogram in its color, the zero line included ([Draw(RenderContext, bool, bool)](OFT.Rendering.Helpers.MultiColorsHistogramRender.md#OFT_Rendering_Helpers_MultiColorsHistogramRender_Draw_OFT_Rendering_Context_RenderContext_System_Boolean_System_Boolean_) with `drawZeroValues` true).

```
public void Draw(RenderContext context, bool fill)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`fill` bool**

### Draw(RenderContext, bool, bool)

 Paints every histogram in its color, in the order the colors were first added; the parameters are those of
[Draw(RenderContext, Color, bool, bool)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Draw_OFT_Rendering_Context_RenderContext_System_Drawing_Color_System_Boolean_System_Boolean_).

Added in ATAS 8.0.15.

```
public void Draw(RenderContext context, bool fill, bool drawZeroValues)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`fill` bool**

**`drawZeroValues` bool**
