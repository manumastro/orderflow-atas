<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.RenderControlMouseCaptureEventArgs.html, scaricata il 2026-11-12 -->

# Class RenderControlMouseCaptureEventArgs

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Control](OFT.Rendering.Control.md)

**Assembly**
OFT.Rendering.dll

 Data of [RenderControlMouseCaptureChanged](OFT.Rendering.Control.IRenderControl.md#OFT_Rendering_Control_IRenderControl_RenderControlMouseCaptureChanged).

```
public class RenderControlMouseCaptureEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 RenderControlMouseCaptureEventArgs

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

### RenderControlMouseCaptureEventArgs(bool)

 Creates the event data.

```
public RenderControlMouseCaptureEventArgs(bool captured)
```

#### Parameters

**`captured` bool**

 Whether the control now holds the mouse capture.

## Properties

### Captured

 Gets whether the control now holds the mouse capture; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) means the capture was lost or released.

```
public bool Captured { get; }
```

#### Property Value

**bool**

### Handled

 Gets or sets whether a handler processed the event. The render controls do not read it after raising the event.

```
public bool Handled { get; set; }
```

#### Property Value

**bool**

### WinForms

 Gets or sets whether the capture change comes from the WinForms host control used by the hardware-accelerated
surfaces in classic WPF, rather than from the WPF control itself.

```
public bool WinForms { get; set; }
```

#### Property Value

**bool**
