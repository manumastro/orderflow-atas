<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IKnowSession.html, scaricata il 2026-11-12 -->

# Interface IKnowSession

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Detects trading session, week and month boundaries between two times; implemented by [Exchange](ATAS.DataFeedsCore.Exchange.md).

```
public interface IKnowSession
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### IsNewMonth(DateTime, DateTime)

 Checks whether two times belong to different months.

```
bool IsNewMonth(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 Previous time.

**`newTime` DateTime**

 New time.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when a new month starts.

### IsNewSession(DateTime, DateTime)

 Checks whether `newTime` starts a new trading session relative to `prevTime`.

```
bool IsNewSession(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 Previous time.

**`newTime` DateTime**

 New time.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when a new session starts.

### IsNewWeek(DateTime, DateTime)

 Checks whether two times belong to different weeks.

```
bool IsNewWeek(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 Previous time.

**`newTime` DateTime**

 New time.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when a new week starts.
