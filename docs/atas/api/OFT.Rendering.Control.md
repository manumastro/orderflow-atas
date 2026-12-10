<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.html, scaricata il 2026-11-12 -->

# Namespace OFT.Rendering.Control

### Classes

**[RenderControlDragEventArgs](OFT.Rendering.Control.RenderControlDragEventArgs.md)**

 Data of a drag-and-drop event of [IRenderControl](OFT.Rendering.Control.IRenderControl.md).

Added in ATAS 8.0.15.

**[RenderControlMouseCaptureEventArgs](OFT.Rendering.Control.RenderControlMouseCaptureEventArgs.md)**

 Data of [RenderControlMouseCaptureChanged](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_RenderControlMouseCaptureChanged).

**[RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 Data of a mouse event of [IRenderControl](OFT.Rendering.Control.IRenderControl.md). Coordinates are in physical pixels relative to the top-left corner of the canvas.

### Interfaces

**[IRenderControl](OFT.Rendering.Control.IRenderControl.md)**

 UI control that hosts a render surface: it raises [Render](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_Render) to draw a frame and translates the input
of the UI framework (classic WPF `RenderControl` or the ATAS X Avalonia `SkiaRenderControl`)
into framework-neutral events. Mouse event coordinates are in physical pixels of the canvas.

### Enums

**[RenderControlDragDropEffects](OFT.Rendering.Control.RenderControlDragDropEffects.md)**

 Framework-neutral drag-and-drop effect flags. Values match both
`System.Windows.DragDropEffects` and `System.Windows.Forms.DragDropEffects`,
so direct numeric casts between them are safe.

Added in ATAS 8.0.15.

**[RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)**

 Modifier keys held down during a mouse event of [IRenderControl](OFT.Rendering.Control.IRenderControl.md).

**[RenderControlMouseButtons](OFT.Rendering.Control.RenderControlMouseButtons.md)**

 Specifies constants that define which mouse button was pressed.

### Delegates

**[RenderControlDragEventHandler](OFT.Rendering.Control.RenderControlDragEventHandler.md)**

 Handles the drag-and-drop events of [IRenderControl](OFT.Rendering.Control.IRenderControl.md).

Added in ATAS 8.0.15.

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

 Handles the mouse events of [IRenderControl](OFT.Rendering.Control.IRenderControl.md).
