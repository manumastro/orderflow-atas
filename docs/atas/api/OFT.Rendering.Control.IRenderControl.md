<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.IRenderControl.html, scaricata il 2026-11-12 -->

# Interface IRenderControl

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Control](OFT.Rendering.Control.md)

**Assembly**
OFT.Rendering.dll

 UI control that hosts a render surface: it raises [Render](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_Render) to draw a frame and translates the input
of the UI framework (classic WPF `RenderControl` or the ATAS X Avalonia `SkiaRenderControl`)
into framework-neutral events. Mouse event coordinates are in physical pixels of the canvas.

```
public interface IRenderControl
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### AllowControlDrop

 Gets or sets whether the control accepts drag-and-drop; enables the `RenderControlDrag*` events.

Added in ATAS 8.0.15.

```
bool AllowControlDrop { get; set; }
```

#### Property Value

**bool**

### CanvasSize

 Gets the size of the drawing canvas in physical pixels: the control size multiplied by the DPI scale.

```
Size CanvasSize { get; }
```

#### Property Value

**Size**

### VsyncEnabled

 Gets or sets whether presentation is synchronized with the monitor refresh rate. In classic WPF the value is
passed to the render surface; in ATAS X it is stored only, because the native Skia host owns the presentation sync.

```
bool VsyncEnabled { get; set; }
```

#### Property Value

**bool**

## Methods

### DeInit()

 Releases the render surface. The control does not render after this call.

```
void DeInit()
```

### DoDragDrop(object)

 Starts a drag-and-drop operation from the control with the copy effect.
In ATAS X the operation is started only from a pointer event and `data` stays in-process.

Added in ATAS 8.0.15.

```
void DoDragDrop(object data)
```

#### Parameters

**`data` object**

 Object to drag.

### GetData(object, Type)

 Extracts the dragged object of type `format` from the data object of a drag event ([Data](OFT.Rendering.Control.RenderControlDragEventArgs.md#OFT_Rendering_Control_RenderControlDragEventArgs_Data)).

Added in ATAS 8.0.15.

```
object? GetData(object data, Type format)
```

#### Parameters

**`data` object**

 Data object received in a drag event.

**`format` Type**

 Expected type of the dragged object.

#### Returns

**object**

 The dragged object, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `data` does not contain an object of that type.

### InvalidateAsync()

 Requests a new frame. Can be called from any thread; repeated requests are coalesced into one render pass.

```
Task InvalidateAsync()
```

#### Returns

**Task**

 A task that completes when the requested pass is processed (classic WPF) or when the request reaches the UI thread (ATAS X).
In classic WPF a control covered by another window returns a completed task without rendering.

### InvalidateVisual()

 Invalidates the control. In ATAS X it requests a repaint of the native Skia surface, the same as [InvalidateAsync()](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_InvalidateAsync);
in classic WPF it is the WPF element invalidation of the control.

```
void InvalidateVisual()
```

### Invoke(Action)

 Runs `invoke` synchronously on the UI thread of the control with render priority.

```
void Invoke(Action invoke)
```

#### Parameters

**`invoke` Action**

 Action to run.

### InvokeAsync(Action)

 Queues `invoke` to the UI thread of the control with render priority.

```
Task InvokeAsync(Action invoke)
```

#### Parameters

**`invoke` Action**

 Action to run.

#### Returns

**Task**

 A task that completes after the action has run.

### SetCursor(StdCursor)

 Sets the mouse cursor over the control. Default implementation keeps
custom [IRenderControl](OFT.Rendering.Control.IRenderControl.md) implementations source-compatible.

Added in ATAS 8.0.15.

```
void SetCursor(StdCursor cursor)
```

#### Parameters

**`cursor` [StdCursor](OFT.Rendering.StdCursor.md)**

## Events

### Render

 Raised on each frame with the render context to draw into.

```
event Action Render
```

#### Event Type

**Action**

### RenderControlDragDrop

 Raised when dragged data is dropped on the control.

Added in ATAS 8.0.15.

```
event RenderControlDragEventHandler RenderControlDragDrop
```

#### Event Type

**[RenderControlDragEventHandler](OFT.Rendering.Control.RenderControlDragEventHandler.md)**

### RenderControlDragEnter

 Raised when dragged data enters the control; set [Effects](OFT.Rendering.Control.RenderControlDragEventArgs.md#OFT_Rendering_Control_RenderControlDragEventArgs_Effects) to accept or reject the drop.

Added in ATAS 8.0.15.

```
event RenderControlDragEventHandler RenderControlDragEnter
```

#### Event Type

**[RenderControlDragEventHandler](OFT.Rendering.Control.RenderControlDragEventHandler.md)**

### RenderControlDragLeave

 Raised when dragged data leaves the control.

Added in ATAS 8.0.15.

```
event EventHandler RenderControlDragLeave
```

#### Event Type

**EventHandler**

### RenderControlDragOver

 Raised while dragged data moves over the control; set [Effects](OFT.Rendering.Control.RenderControlDragEventArgs.md#OFT_Rendering_Control_RenderControlDragEventArgs_Effects) to accept or reject the drop.

Added in ATAS 8.0.15.

```
event RenderControlDragEventHandler RenderControlDragOver
```

#### Event Type

**[RenderControlDragEventHandler](OFT.Rendering.Control.RenderControlDragEventHandler.md)**

### RenderControlLoaded

 Raised when the control is loaded into the visual tree, including after a docking change.

Added in ATAS 8.0.15.

```
event EventHandler RenderControlLoaded
```

#### Event Type

**EventHandler**

### RenderControlMouseCaptureChanged

 Raised when the control gets or loses the mouse capture. Not raised in ATAS X.

```
event EventHandler RenderControlMouseCaptureChanged
```

#### Event Type

**EventHandler**

### RenderControlMouseClick

 Raised for a click: in classic WPF after every [RenderControlMouseUp](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_RenderControlMouseUp); in ATAS X after a right button release and on a left button tap.

```
event RenderControlMouseEventHandler RenderControlMouseClick
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

### RenderControlMouseDoubleClick

 Raised on a double click.

```
event RenderControlMouseEventHandler RenderControlMouseDoubleClick
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

### RenderControlMouseDown

 Raised when a mouse button is pressed over the control.

```
event RenderControlMouseEventHandler RenderControlMouseDown
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

### RenderControlMouseEnter

 Raised when the pointer enters the control.

```
event EventHandler RenderControlMouseEnter
```

#### Event Type

**EventHandler**

### RenderControlMouseLeave

 Raised when the pointer leaves the control.

```
event EventHandler RenderControlMouseLeave
```

#### Event Type

**EventHandler**

### RenderControlMouseMove

 Raised when the pointer moves over the control or while the mouse is captured.

```
event RenderControlMouseEventHandler RenderControlMouseMove
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

### RenderControlMouseUp

 Raised when a mouse button is released.

```
event RenderControlMouseEventHandler RenderControlMouseUp
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

### RenderControlMouseWheel

 Raised when the mouse wheel is rotated; see [Delta](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Delta) and [PreciseDelta](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_PreciseDelta).

```
event RenderControlMouseEventHandler RenderControlMouseWheel
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**

### RenderControlResize

 Raised when the size of the control changes.

```
event EventHandler RenderControlResize
```

#### Event Type

**EventHandler**

### RenderControlShowContextMenu

 Raised on a right mouse button release when the control has no own context menu and the release was not handled.
Not raised in ATAS X.

```
event RenderControlMouseEventHandler RenderControlShowContextMenu
```

#### Event Type

**[RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)**
