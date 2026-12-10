<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ConnectionStateEventArgs.html, scaricata il 2026-11-12 -->

# Class ConnectionStateEventArgs

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Arguments of a change of the connection state of a connector.

```
public class ConnectionStateEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 ConnectionStateEventArgs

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

### ConnectionStateEventArgs(IDataFeedConnector, ConnectionStates, ConnectionStates, Exception?)

 Initializes the arguments of a connection state change.

Not in ATAS 8.0.15 yet: available from the next version.

```
public ConnectionStateEventArgs(IDataFeedConnector connector, ConnectionStates oldState, ConnectionStates newState, Exception? error = null)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector whose state changed.

**`oldState` [ConnectionStates](Utils.Common.Network.Client.ConnectionStates.md)**

 The previous state.

**`newState` [ConnectionStates](Utils.Common.Network.Client.ConnectionStates.md)**

 The new state.

**`error` Exception**

 The error that caused the transition, if any.

## Properties

### Connector

 Gets the connector whose state changed.

```
public IDataFeedConnector Connector { get; }
```

#### Property Value

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

### Error

 The error that caused the transition, if any (e.g. the connection loss reason on switching to [Reconnecting](Utils.Common.Network.Client.ConnectionStates.md#Utils_Common_Network_Client_ConnectionStates_Reconnecting)).

Not in ATAS 8.0.15 yet: available from the next version.

```
public Exception? Error { get; }
```

#### Property Value

**Exception**

### NewState

 Gets the new state.

```
public ConnectionStates NewState { get; }
```

#### Property Value

**[ConnectionStates](Utils.Common.Network.Client.ConnectionStates.md)**

### OldState

 Gets the previous state.

```
public ConnectionStates OldState { get; }
```

#### Property Value

**[ConnectionStates](Utils.Common.Network.Client.ConnectionStates.md)**
