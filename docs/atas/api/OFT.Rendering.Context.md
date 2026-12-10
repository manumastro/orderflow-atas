<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Context.html, scaricata il 2026-11-12 -->

# Namespace OFT.Rendering.Context

### Classes

**[RenderContext](OFT.Rendering.Context.RenderContext.md)**

 Represents an abstract rendering context for drawing on a chart.

**[RenderContextExtensions](OFT.Rendering.Context.RenderContextExtensions.md)**

 Extension methods for RenderContext.

Added in ATAS 8.0.15.

### Structs

**[TooltipInfo](OFT.Rendering.Context.TooltipInfo.md)**

 Contains tooltip display information for centralized rendering.

Added in ATAS 8.0.15.

### Interfaces

**[IRenderContextSettings](OFT.Rendering.Context.IRenderContextSettings.md)**

 Represents the settings of a render context.

**[IStringMeasure](OFT.Rendering.Context.IStringMeasure.md)**

 Measures text drawn with a [RenderFont](OFT.Rendering.Tools.RenderFont.md). Implemented by [RenderContext](OFT.Rendering.Context.RenderContext.md), so the
measurements use the coordinate units of the context the text is drawn in.

### Enums

**[RenderInterpolationModes](OFT.Rendering.Context.RenderInterpolationModes.md)**

 The OFT.Rendering.InterpolationMode enumeration specifies the algorithm that is used when images are scaled or rotated.

**[RenderSmoothingModes](OFT.Rendering.Context.RenderSmoothingModes.md)**

 Specifies whether smoothing (antialiasing) is applied to lines and curves and the edges of filled areas.

**[RenderTextRenderingHint](OFT.Rendering.Context.RenderTextRenderingHint.md)**

 Specifies the quality of text rendering.
