<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.RenderControlMouseEventHandler.html, scaricata il 2026-11-12 -->

# Delegate RenderControlMouseEventHandler

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Control](OFT.Rendering.Control.md)

**Assembly**
OFT.Rendering.dll

 Handles the mouse events of [IRenderControl](OFT.Rendering.Control.IRenderControl.md).

```
public delegate void RenderControlMouseEventHandler(object sender, RenderControlMouseEventArgs e)
```

#### Parameters

**`sender` object**

 Render control that raised the event.

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 Event data.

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

### RenderControlMouseEventHandler(object, nint)

```
public RenderControlMouseEventHandler(object @object, nint method)
```

#### Parameters

**`object` object**

**`method` nint**

## Methods

### BeginInvoke(object, RenderControlMouseEventArgs, AsyncCallback, object)

```
public virtual IAsyncResult BeginInvoke(object sender, RenderControlMouseEventArgs e, AsyncCallback callback, object @object)
```

#### Parameters

**`sender` object**

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

**`callback` AsyncCallback**

**`object` object**

#### Returns

**IAsyncResult**

### EndInvoke(IAsyncResult)

```
public virtual void EndInvoke(IAsyncResult result)
```

#### Parameters

**`result` IAsyncResult**

### Invoke(object, RenderControlMouseEventArgs)

```
public virtual void Invoke(object sender, RenderControlMouseEventArgs e)
```

#### Parameters

**`sender` object**

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**
