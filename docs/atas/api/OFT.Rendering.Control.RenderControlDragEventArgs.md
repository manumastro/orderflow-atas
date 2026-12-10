<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.RenderControlDragEventArgs.html, scaricata il 2026-11-12 -->

# Class RenderControlDragEventArgs

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Control](OFT.Rendering.Control.md)

**Assembly**
OFT.Rendering.dll

 Data of a drag-and-drop event of [IRenderControl](OFT.Rendering.Control.IRenderControl.md).

Added in ATAS 8.0.15.

```
public class RenderControlDragEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 RenderControlDragEventArgs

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

### RenderControlDragEventArgs(object?, int, int, int)

 Creates drag event data with empty [Message](OFT.Rendering.Control.RenderControlDragEventArgs.md#OFT_Rendering_Control_RenderControlDragEventArgs_Message) and [MessageReplacementToken](OFT.Rendering.Control.RenderControlDragEventArgs.md#OFT_Rendering_Control_RenderControlDragEventArgs_MessageReplacementToken).

```
public RenderControlDragEventArgs(object? data, int keyState, int x, int y)
```

#### Parameters

**`data` object**

 Framework data object of the operation.

**`keyState` int**

 State of the modifier keys and mouse buttons.

**`x` int**

 X coordinate of the pointer.

**`y` int**

 Y coordinate of the pointer.

### RenderControlDragEventArgs(object?, int, int, int, string?, string?)

 Creates drag event data.

```
public RenderControlDragEventArgs(object? data, int keyState, int x, int y, string? message, string? messageReplacementToken)
```

#### Parameters

**`data` object**

 Framework data object of the operation.

**`keyState` int**

 State of the modifier keys and mouse buttons.

**`x` int**

 X coordinate of the pointer.

**`y` int**

 Y coordinate of the pointer.

**`message` string**

 Optional message describing the drop.

**`messageReplacementToken` string**

 Optional token in `message` to replace with the target name.

## Properties

### Data

 Gets the framework data object of the operation (a WinForms data object in classic WPF, an Avalonia data transfer in ATAS X).
Use [GetData(object, Type)](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_GetData_System_Object_System_Type_) to extract the dragged object.

```
public object? Data { get; }
```

#### Property Value

**object**

### Effects

 Gets or sets the effect of the operation. Handlers of the enter, over and drop events set it to accept
([Copy](OFT.Rendering.Control.RenderControlDragDropEffects.md#OFT_Rendering_Control_RenderControlDragDropEffects_Copy) and others) or reject ([None](OFT.Rendering.Control.RenderControlDragDropEffects.md#OFT_Rendering_Control_RenderControlDragDropEffects_None)) the drop;
in classic WPF the value is passed back to the drag source.

```
public RenderControlDragDropEffects Effects { get; set; }
```

#### Property Value

**[RenderControlDragDropEffects](OFT.Rendering.Control.RenderControlDragDropEffects.md)**

### KeyState

 Gets the state of the modifier keys and mouse buttons as WinForms/Win32 `MK_*` bit flags (4 = Shift, 8 = Ctrl, 32 = Alt; on macOS in ATAS X, Command sets the Ctrl bit).
In ATAS X only the modifier key bits are set.

```
public int KeyState { get; }
```

#### Property Value

**int**

### Message

 Gets or sets an optional message describing the drop. The built-in render controls do not display it.

```
public string? Message { get; set; }
```

#### Property Value

**string**

### MessageReplacementToken

 Gets or sets an optional token in [Message](OFT.Rendering.Control.RenderControlDragEventArgs.md#OFT_Rendering_Control_RenderControlDragEventArgs_Message) to replace with the target name. The built-in render controls do not use it.

```
public string? MessageReplacementToken { get; set; }
```

#### Property Value

**string**

### X

 Gets the X coordinate of the pointer: screen coordinates in classic WPF, canvas pixels in ATAS X.

```
public int X { get; }
```

#### Property Value

**int**

### Y

 Gets the Y coordinate of the pointer: screen coordinates in classic WPF, canvas pixels in ATAS X.

```
public int Y { get; }
```

#### Property Value

**int**
