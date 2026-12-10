<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.IStatisticsParameterGroup.html, scaricata il 2026-11-12 -->

# Interface IStatisticsParameterGroup

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Statistics](ATAS.DataFeedsCore.Statistics.md)

**Assembly**
ATAS.DataFeedsCore.dll

 One metric calculated over all round trips, over the long ones and over the short ones.

```
public interface IStatisticsParameterGroup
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

### Long

 The metric over the long round trips.

Added in ATAS 8.0.15.

```
IStatisticsParameter Long { get; }
```

#### Property Value

**[IStatisticsParameter](ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md)**

### Name

 Display name of the metric.

```
string Name { get; }
```

#### Property Value

**string**

### Short

 The metric over the short round trips.

Added in ATAS 8.0.15.

```
IStatisticsParameter Short { get; }
```

#### Property Value

**[IStatisticsParameter](ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md)**

### Total

 The metric over all round trips.

Added in ATAS 8.0.15.

```
IStatisticsParameter Total { get; }
```

#### Property Value

**[IStatisticsParameter](ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md)**

### Type

 Type of the metric (a [StatisticsParameter](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md) descendant).

```
Type Type { get; }
```

#### Property Value

**Type**

## Methods

### Clear()

 Resets the total, long and short values.

```
void Clear()
```

### Process(HistoryMyTrade)

 Updates [Total](ATAS.DataFeedsCore.Statistics.IStatisticsParameterGroup.md#ATAS_DataFeedsCore_Statistics_IStatisticsParameterGroup_Total) and either [Long](ATAS.DataFeedsCore.Statistics.IStatisticsParameterGroup.md#ATAS_DataFeedsCore_Statistics_IStatisticsParameterGroup_Long) or [Short](ATAS.DataFeedsCore.Statistics.IStatisticsParameterGroup.md#ATAS_DataFeedsCore_Statistics_IStatisticsParameterGroup_Short) with a round trip.

```
void Process(HistoryMyTrade trade)
```

#### Parameters

**`trade` [HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)**

 The round trip.
