<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ChartObject.html, scaricata il 2026-11-12 -->

# Class ChartObject

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base class for objects in a chart.

```
[DataContract]
public class ChartObject : TrackedPropertyBase
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 ChartObject

**Derived**

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

**Inherited Members**

 [TrackedPropertyBase.SetProperty(ref TProperty, TProperty, Action, Func, string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_SetProperty__1___0____0_System_Action_System_Func___0_System_Boolean__System_String_)

 [TrackedPropertyBase.SetTrackedProperty(ref TProperty, TProperty, Action, string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_SetTrackedProperty__1___0____0_System_Action_System_String__System_String_)

 [TrackedPropertyBase.OnChangeProperty(string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_OnChangeProperty_System_String_)

 [TrackedPropertyBase.PropertyChanged](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_PropertyChanged)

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

### ChartObject()

 Initializes a visible, unlocked chart object.

```
public ChartObject()
```

## Properties

### AllowedInteraction

 Gets a value indicating whether interaction with the chart object is allowed.

```
[Browsable(false)]
public bool AllowedInteraction { get; }
```

#### Property Value

**bool**

### Locked

 Gets or sets a value indicating whether the chart object is locked.

```
[DataMember]
[Browsable(false)]
public bool Locked { get; set; }
```

#### Property Value

**bool**

### Visible

 Gets or sets a value indicating whether the chart object is visible.

```
[DataMember]
[Browsable(false)]
public bool Visible { get; set; }
```

#### Property Value

**bool**

## Methods

### GetCursor(RenderControlMouseEventArgs)

 Gets the cursor to display when the mouse is over the chart object.

```
public virtual StdCursor GetCursor(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**[StdCursor](OFT.Rendering.StdCursor.md)**

 The standard cursor to display.

### LockedOnChanged()

 Called when the [Locked](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Locked) property changes.

```
protected virtual void LockedOnChanged()
```

### OnVisibleChanged()

 Called when the [Visible](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Visible) property changes.

```
protected virtual void OnVisibleChanged()
```

### ProcessKeyDown(KeyEventArgs)

 Processes a key down event on the chart object.

```
public virtual bool ProcessKeyDown(KeyEventArgs e)
```

#### Parameters

**`e` KeyEventArgs**

 The key event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessKeyUp(KeyEventArgs)

 Processes a key up event on the chart object.

```
public virtual bool ProcessKeyUp(KeyEventArgs e)
```

#### Parameters

**`e` KeyEventArgs**

 The key event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseClick(RenderControlMouseEventArgs)

 Processes a mouse click event on the chart object.

```
public virtual bool ProcessMouseClick(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseDoubleClick(RenderControlMouseEventArgs)

 Processes a mouse double click event on the chart object.

```
public virtual bool ProcessMouseDoubleClick(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseDown(RenderControlMouseEventArgs)

 Processes a mouse down event on the chart object.

```
public virtual bool ProcessMouseDown(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseMove(RenderControlMouseEventArgs)

 Processes a mouse move event on the chart object.

```
public virtual bool ProcessMouseMove(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseUp(RenderControlMouseEventArgs)

 Processes a mouse up event on the chart object.

```
public virtual bool ProcessMouseUp(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseWheel(int)

 Processes a mouse wheel event on the chart object.

```
public virtual bool ProcessMouseWheel(int delta)
```

#### Parameters

**`delta` int**

 The mouse wheel delta value.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.
