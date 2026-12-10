<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboAnalyticsDataStatus.html, scaricata il 2026-11-12 -->

# Class MboAnalyticsDataStatus

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Runtime state of Market-By-Order data reaching MBO analytics.

Added in ATAS 8.0.15.

```
public sealed class MboAnalyticsDataStatus
```

**Inheritance**

 object

 MboAnalyticsDataStatus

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

### MboAnalyticsDataStatus()

```
public MboAnalyticsDataStatus()
```

## Properties

### HasOrderEventsSinceStart

 Gets a value indicating whether at least one order event has been received since the last start.

```
public bool HasOrderEventsSinceStart { get; }
```

#### Property Value

**bool**

### IsRecordingDegraded

 Gets a value indicating whether the recording of order events to disk is falling behind: its queue overflowed and
events were dropped; it clears once the queue drains below half.

Not in ATAS 8.0.15 yet: available from the next version.

```
public bool IsRecordingDegraded { get; init; }
```

#### Property Value

**bool**

### IsStarted

 Gets a value indicating whether the MBO analytics of the instrument are running.

```
public bool IsStarted { get; init; }
```

#### Property Value

**bool**

### LastOrderEventUtc

 Gets the UTC time (local clock) the last order event was received; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when none has been received
since creation or the last reset.

```
public DateTime? LastOrderEventUtc { get; init; }
```

#### Property Value

**DateTime?**

### NotStarted

 Gets the shared status of analytics that have not been started and have received no data.

```
public static MboAnalyticsDataStatus NotStarted { get; }
```

#### Property Value

**[MboAnalyticsDataStatus](ATAS.DataFeedsCore.MboAnalyticsDataStatus.md)**

### OrderEventsSinceStart

 Gets the number of order events received since the analytics were last started.

```
public long OrderEventsSinceStart { get; init; }
```

#### Property Value

**long**

### StartedUtc

 Gets the UTC time the analytics were last started; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when they have not been started since
creation or the last reset. Not cleared when the analytics stop.

```
public DateTime? StartedUtc { get; init; }
```

#### Property Value

**DateTime?**

### StorageDropped

 Gets the number of order events that were not written to disk.

Not in ATAS 8.0.15 yet: available from the next version.

```
public long StorageDropped { get; init; }
```

#### Property Value

**long**

### TotalOrderEvents

 Gets the number of order events received since the analytics were created or last reset.

```
public long TotalOrderEvents { get; init; }
```

#### Property Value

**long**
