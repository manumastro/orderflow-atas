<!-- Fonte: https://docs.atas.net/api/Utils.Common.Network.ReconnectionTimer.html, scaricata il 2026-11-12 -->

# Class ReconnectionTimer

**Namespace**
Utils.[Common](Utils.Common.md).[Network](Utils.Common.Network.md)

**Assembly**
Utils.Common.dll

 Repeats connect attempts on a timer after a connection loss, with an interval that grows with the number of attempts
([Periods](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Periods)). Each [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) call allows one attempt: the owner calls [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) again after
a failed attempt, and a tick that finds the connection established calls [Stop()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Stop).
[Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) and [Stop()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Stop) are thread-safe; the timer callbacks, including the connect delegate,
run on thread-pool threads.

```
public class ReconnectionTimer
```

**Inheritance**

 object

 ReconnectionTimer

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### ReconnectionTimer(ILoggerSource, Func, Action)

 Creates a stopped timer with the default [Periods](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Periods) and [IsEnabled](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_IsEnabled) set.

```
public ReconnectionTimer(ILoggerSource loggerSource, Func isConnected, Action connect)
```

#### Parameters

**`loggerSource` [ILoggerSource](Utils.Common.Logging.ILoggerSource.md)**

 The source the timer writes its log records to.

**`isConnected` Func**

 Returns whether the connection is established; checked on every tick.

**`connect` Action**

 Starts one connect attempt; its exceptions are logged and swallowed.

#### Exceptions

**ArgumentNullException**

 One of the arguments is null.

## Properties

### From

 The start of the UTC time-of-day window in which attempts are made; ticks outside the window are skipped.
When [From](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_From) equals [To](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_To) (both zero by default) there is no window; when [From](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_From) is
later than [To](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_To), the window spans midnight. Both bounds are inclusive.

```
public TimeSpan From { get; set; }
```

#### Property Value

**TimeSpan**

### IsEnabled

 Whether [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) starts the reconnection; true by default. When false, [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) only logs.
Clearing it does not stop a reconnection that is already running.

```
public bool IsEnabled { get; set; }
```

#### Property Value

**bool**

### IsReconnecting

 True from [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) until [Stop()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Stop), including the waits between attempts.

```
public bool IsReconnecting { get; }
```

#### Property Value

**bool**

### Period

 The current interval between ticks; System.TimeSpan.Zero while not reconnecting.

```
public TimeSpan Period { get; }
```

#### Property Value

**TimeSpan**

### Periods

 The interval between attempts by the number of attempts made since the last [Stop()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Stop): an entry applies from
its key on. The defaults are 1 second from 0 attempts, 5 seconds from 5 and 30 seconds from 10. The entry used is the last
one in enumeration order whose key does not exceed the attempt count, so add the keys in ascending order and keep a key 0;
without a matching entry the lookup throws System.InvalidOperationException. Not synchronized: change it before [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start).

```
public IDictionary Periods { get; }
```

#### Property Value

**IDictionary**

### To

 The end of the UTC time-of-day window in which attempts are made; see [From](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_From).

```
public TimeSpan To { get; set; }
```

#### Property Value

**TimeSpan**

## Methods

### Start()

 Starts the reconnection or, when it is already running, allows the next attempt. The first call arms the timer with the
period for the current attempt count, so the first attempt is made one period later. On each tick: an established
connection stops the timer; a tick outside the [From](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_From)-[To](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_To) window is skipped; a tick that
changes [Period](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Period) re-arms the timer and is skipped; otherwise the connect delegate is called once and no
further attempt is made until the next [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start). Does nothing but log when [IsEnabled](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_IsEnabled) is false.

```
public void Start()
```

### Stop()

 Stops the reconnection: disposes the timer and resets the attempt count and [Period](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Period).
Does nothing when not reconnecting; does not wait for a connect attempt that is already running.

```
public void Stop()
```
