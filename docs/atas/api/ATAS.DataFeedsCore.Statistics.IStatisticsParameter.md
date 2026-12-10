<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.IStatisticsParameter.html, scaricata il 2026-11-12 -->

# Interface IStatisticsParameter

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Statistics](ATAS.DataFeedsCore.Statistics.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A trading metric calculated incrementally from round trips.

Added in ATAS 8.0.15.

```
public interface IStatisticsParameter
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

## Properties

### Name

 Display name of the metric.

```
string Name { get; }
```

#### Property Value

**string**

### Value

 Current value of the metric; 0 before any round trip was processed.

```
decimal Value { get; }
```

#### Property Value

**decimal**

## Methods

### Clear()

 Resets the metric to its initial state.

```
void Clear()
```

### Process(HistoryMyTrade)

 Updates the metric with a round trip.

```
void Process(HistoryMyTrade trade)
```

#### Parameters

**`trade` [HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)**

 The round trip.
