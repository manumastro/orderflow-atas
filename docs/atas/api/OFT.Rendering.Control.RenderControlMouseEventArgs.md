<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.RenderControlMouseEventArgs.html, scaricata il 2026-11-12 -->

# Class RenderControlMouseEventArgs

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Control](OFT.Rendering.Control.md)

**Assembly**
OFT.Rendering.dll

 Data of a mouse event of [IRenderControl](OFT.Rendering.Control.IRenderControl.md). Coordinates are in physical pixels relative to the top-left corner of the canvas.

```
public class RenderControlMouseEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 RenderControlMouseEventArgs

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

### RenderControlMouseEventArgs(RenderControlMouseButtons, int, int, int, int, RenderControlKeyModifiers)

 Initializes the arguments of a mouse event; the precise wheel delta is the sign of `delta`.

```
public RenderControlMouseEventArgs(RenderControlMouseButtons button, int clicks, int x, int y, int delta, RenderControlKeyModifiers modifiers = RenderControlKeyModifiers.None)
```

#### Parameters

**`button` [RenderControlMouseButtons](OFT.Rendering.Control.RenderControlMouseButtons.md)**

 The button of the event.

**`clicks` int**

 The number of clicks.

**`x` int**

 The X coordinate of the pointer in the control.

**`y` int**

 The Y coordinate of the pointer in the control.

**`delta` int**

 The wheel delta.

**`modifiers` [RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)**

 The modifier keys held down.

### RenderControlMouseEventArgs(RenderControlMouseButtons, int, int, int, int, RenderControlKeyModifiers, double)

 Initializes the arguments of a mouse event with a precise (fractional) wheel delta, as touchpads report it.

Not in ATAS 8.0.15 yet: available from the next version.

```
public RenderControlMouseEventArgs(RenderControlMouseButtons button, int clicks, int x, int y, int delta, RenderControlKeyModifiers modifiers, double preciseDelta)
```

#### Parameters

**`button` [RenderControlMouseButtons](OFT.Rendering.Control.RenderControlMouseButtons.md)**

 The button of the event.

**`clicks` int**

 The number of clicks.

**`x` int**

 The X coordinate of the pointer in the control.

**`y` int**

 The Y coordinate of the pointer in the control.

**`delta` int**

 The wheel delta.

**`modifiers` [RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)**

 The modifier keys held down.

**`preciseDelta` double**

 The precise wheel delta.

## Properties

### Alt

 Gets whether the Alt key is held down.

```
public virtual bool Alt { get; }
```

#### Property Value

**bool**

### Button

 Gets the button that changed state in a button event. For move and wheel events it is [None](OFT.Rendering.Control.RenderControlMouseButtons.md#OFT_Rendering_Control_RenderControlMouseButtons_None),
except on the WinForms host of classic WPF, where move events carry the buttons held down.

```
public RenderControlMouseButtons Button { get; }
```

#### Property Value

**[RenderControlMouseButtons](OFT.Rendering.Control.RenderControlMouseButtons.md)**

### ChangedButton

 Gets the same value as [Button](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Button).

```
public RenderControlMouseButtons ChangedButton { get; }
```

#### Property Value

**[RenderControlMouseButtons](OFT.Rendering.Control.RenderControlMouseButtons.md)**

### Clicks

 Gets the number of clicks: 2 for a double click, 0 for move and wheel events.

```
public int Clicks { get; }
```

#### Property Value

**int**

### Control

 Gets whether the Ctrl key (the Command key on macOS in ATAS X) is held down.

```
public bool Control { get; }
```

#### Property Value

**bool**

### Delta

 Gets the signed wheel rotation; positive values mean rotation away from the user. In classic WPF it is the raw WPF delta
(120 per notch); in ATAS X it is the number of notches, at least 1 in magnitude. 0 for non-wheel events.

```
public int Delta { get; }
```

#### Property Value

**int**

### Handled

 Gets or sets whether a handler processed the event. In classic WPF a handled right button release does not raise
[RenderControlShowContextMenu](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_RenderControlShowContextMenu).

```
public bool Handled { get; set; }
```

#### Property Value

**bool**

### IsMomentum

 True when this wheel event was generated by scroll inertia (momentum phase)
after the fingers left the precise input device, not by a direct gesture.

Not in ATAS 8.0.15 yet: available from the next version.

```
public bool IsMomentum { get; init; }
```

#### Property Value

**bool**

### Location

 Gets the pointer position ([X](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_X), [Y](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Y)).

```
public Point Location { get; }
```

#### Property Value

**Point**

### Modifiers

 Gets the modifier keys held down when the event occurred.

```
public RenderControlKeyModifiers Modifiers { get; }
```

#### Property Value

**[RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)**

### PreciseDelta

 Fractional wheel delta in notches (1.0 = one wheel notch).
Precise input devices (e.g. macOS trackpad) report many small fractional values here,
while [Delta](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Delta) keeps the legacy integer rounding for backward compatibility.
Events created without a precise delta (classic WPF) carry only the sign of [Delta](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Delta) here: ±1 per event,
whatever the number of notches.

Not in ATAS 8.0.15 yet: available from the next version.

```
public double PreciseDelta { get; }
```

#### Property Value

**double**

### Shift

 Gets whether the Shift key is held down.

```
public bool Shift { get; }
```

#### Property Value

**bool**

### X

 Gets the X coordinate of the pointer in canvas pixels.

```
public int X { get; }
```

#### Property Value

**int**

### Y

 Gets the Y coordinate of the pointer in canvas pixels.

```
public int Y { get; }
```

#### Property Value

**int**
