<!-- Fonte: https://docs.atas.net/api/Utils.Common.Network.ITimeSyncManager.html, scaricata il 2026-11-12 -->

# Interface ITimeSyncManager

**Namespace**
Utils.[Common](Utils.Common.md).[Network](Utils.Common.Network.md)

**Assembly**
Utils.Common.dll

 Measures the offset between the clock of a server (or an NTP server) and the local clock and keeps it up to date.
A connector initializes it on connect, starts the periodic refresh while connected and stops it on disconnect.

```
public interface ITimeSyncManager : ILoggerSource
```

**Inherited Members**

 [ILoggerSource.LoggerId](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerId)

 [ILoggerSource.LoggerName](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerName)

 [ILoggerSource.LoggingLevel](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggingLevel)

 [ILoggerSource.ParentLoggerSource](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_ParentLoggerSource)

 [ILoggerSource.ChildLoggerSources](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_ChildLoggerSources)

 [ILoggerSource.LoggerSettingsChanged](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerSettingsChanged)

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [LoggerHelper.DisposeLogger(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_Utils_Common_Logging_ILoggerSource_)

 [LoggerHelper.GetLoggingLevel(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_GetLoggingLevel_Utils_Common_Logging_ILoggerSource_)

 [LoggerHelper.IsDebug(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_IsDebug_Utils_Common_Logging_ILoggerSource_)

 [LoggerHelper.LogDebug(ILoggerSource, string, Func)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Func_System_Object__)

 [LoggerHelper.LogDebug(ILoggerSource, string, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogDebug(ILoggerSource, string, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogDebug(ILoggerSource, string, object, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogDebug(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogDebugCensored(ILoggerSource, string?, string, params object[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebugCensored_Utils_Common_Logging_ILoggerSource_System_String_System_String_System_Object___)

 [LoggerHelper.LogDebugMultiCensored(ILoggerSource, string?, string?, string, params object[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebugMultiCensored_Utils_Common_Logging_ILoggerSource_System_String_System_String_System_String_System_Object___)

 [LoggerHelper.LogError(ILoggerSource, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(ILoggerSource, string, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogError(ILoggerSource, string, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogError(ILoggerSource, string, object, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogError(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogFatal(ILoggerSource, string, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_Utils_Common_Logging_ILoggerSource_System_String_System_Boolean_)

 [LoggerHelper.LogFatal(ILoggerSource, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_Utils_Common_Logging_ILoggerSource_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object?, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object, object, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogWarn(ILoggerSource, string, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Boolean_)

 [LoggerHelper.LogWarn(ILoggerSource, string, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogWarn(ILoggerSource, string, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogWarn(ILoggerSource, string, object?, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogWarn(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogWarnWithFloodProtection(ILoggerSource, string, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarnWithFloodProtection_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### IsInitialized

 True after the first successful measurement of [TimeDifference](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_TimeDifference); it stays true after [Stop()](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_Stop).

```
bool IsInitialized { get; }
```

#### Property Value

**bool**

### TimeDifference

 Shows how much the data provider's clock is ahead of the local clock

```
TimeSpan TimeDifference { get; }
```

#### Property Value

**TimeSpan**

#### Remarks

 Negative when the server clock is behind. System.TimeSpan.Zero until the first measurement. The built-in
managers take the median of three samples, each compensated for half of the request round trip.

### TimeProvider

 The clock that consumers of the manager read the current local time from; `TimeProvider.System` by default.
The built-in managers do not use it for their own measurements.

```
TimeProvider TimeProvider { get; set; }
```

#### Property Value

**TimeProvider**

## Methods

### InitAsync(CancellationToken)

 Measures [TimeDifference](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_TimeDifference) once and sets [IsInitialized](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_IsInitialized).

```
Task InitAsync(CancellationToken cancellationToken = default)
```

#### Parameters

**`cancellationToken` CancellationToken**

 Cancels the measurement.

#### Returns

**Task**

 A task that completes when the measurement is done.

#### Exceptions

**TimeoutException**

 The built-in managers fail the task when the average network latency of the samples exceeds 15 seconds.

### Start()

 Starts the background refresh of [TimeDifference](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_TimeDifference) (every minute in the built-in managers); refresh errors are
logged, not thrown. The built-in managers throw System.InvalidOperationException when the refresh is already started;
a wrapper around a shared manager does nothing.

```
void Start()
```

### Stop()

 Stops the background refresh started by [Start()](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_Start); does nothing when it is not running.
The last measured [TimeDifference](Utils.Common.Network.ITimeSyncManager.md#Utils_Common_Network_ITimeSyncManager_TimeDifference) is kept.

```
void Stop()
```
