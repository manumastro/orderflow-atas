<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Helpers.html, scaricata il 2026-11-12 -->

# Namespace OFT.Rendering.Helpers

### Classes

**[HistogramRender](OFT.Rendering.Helpers.HistogramRender.md)**

 Draws a horizontal histogram, one bar per price row (the DOM indicator draws the order book with it). Rows added
with [AddPrice(int, int, int, int)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_AddPrice_System_Int32_System_Int32_System_Int32_System_Int32_) in their order along the price axis are merged into polygons: adjacent rows of the
same length share one outline, so a thousand rows do not become a thousand rectangles. [Draw(RenderContext, Color, bool, bool)](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Draw_OFT_Rendering_Context_RenderContext_System_Drawing_Color_System_Boolean_System_Boolean_)
paints the result; [Clear()](OFT.Rendering.Helpers.HistogramRender.md#OFT_Rendering_Helpers_HistogramRender_Clear) starts the next frame.

**[MultiColorsHistogramRender](OFT.Rendering.Helpers.MultiColorsHistogramRender.md)**

 A [HistogramRender](OFT.Rendering.Helpers.HistogramRender.md) with a color per row: one histogram per color, painted one after another.
