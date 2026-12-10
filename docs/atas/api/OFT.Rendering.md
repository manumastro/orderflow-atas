<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.html, scaricata il 2026-11-12 -->

# Namespace OFT.Rendering

### Classes

**[DrawingLayout](OFT.Rendering.DrawingLayout.md)**

 Represents a layout used for drawing operations.

**[Extensions](OFT.Rendering.Extensions.md)**

 Helper extension methods of the rendering library: value comparison, stopwatch tick conversion and color helpers.

**[RenderException](OFT.Rendering.RenderException.md)**

 Custom exception class for rendering-related errors.

### Interfaces

**[IBitmapImage](OFT.Rendering.IBitmapImage.md)**

 Raster image in a backend-neutral form, drawn with `RenderContext.DrawStaticImage(IBitmapImage, Rectangle)`.
Backends read the raw pixel rows from [GetData()](OFT.Rendering.IBitmapImage.md#OFT_Rendering_IBitmapImage_GetData).

### Enums

**[StdCursor](OFT.Rendering.StdCursor.md)**

 Framework-neutral mouse cursor shapes, returned for example by `GetCursor` of indicators and drawing objects
and applied with `IRenderControl.SetCursor`.
