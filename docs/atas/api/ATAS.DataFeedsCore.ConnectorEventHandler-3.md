<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ConnectorEventHandler-3.html, scaricata il 2026-11-12 -->

# Delegate ConnectorEventHandler

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Handles a connector event with three arguments.

```
public delegate void ConnectorEventHandler(IDataFeedConnector connector, T1 arg1, T2 arg2, T3 arg3)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector that raised the event.

**`arg1` T1**

 The first argument.

**`arg2` T2**

 The second argument.

**`arg3` T3**

 The third argument.

#### Type Parameters

**`T1`**

 The type of the first argument.

**`T2`**

 The type of the second argument.

**`T3`**

 The type of the third argument.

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

### ConnectorEventHandler(object, nint)

```
public ConnectorEventHandler(object @object, nint method)
```

#### Parameters

**`object` object**

**`method` nint**

## Methods

### BeginInvoke(IDataFeedConnector, T1, T2, T3, AsyncCallback, object)

```
public virtual IAsyncResult BeginInvoke(IDataFeedConnector connector, T1 arg1, T2 arg2, T3 arg3, AsyncCallback callback, object @object)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

**`arg1` T1**

**`arg2` T2**

**`arg3` T3**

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

### Invoke(IDataFeedConnector, T1, T2, T3)

```
public virtual void Invoke(IDataFeedConnector connector, T1 arg1, T2 arg2, T3 arg3)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

**`arg1` T1**

**`arg2` T2**

**`arg3` T3**
