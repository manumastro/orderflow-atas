<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.StatisticsParameter.html, scaricata il 2026-11-12 -->

# Class StatisticsParameter

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Statistics](ATAS.DataFeedsCore.Statistics.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Base class of the trading metrics: keeps [Value](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Value) and raises [PropertyChanged](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_PropertyChanged) when it changes.
Derived classes calculate the value in [OnProcess(HistoryMyTrade)](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_OnProcess_ATAS_DataFeedsCore_HistoryMyTrade_); the round trips are expected in close time order.

```
public abstract class StatisticsParameter : IStatisticsParameter
```

**Inheritance**

 object

 StatisticsParameter

**Implements**

 [IStatisticsParameter](ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md)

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

### StatisticsParameter()

```
protected StatisticsParameter()
```

## Properties

### Name

 Localized display name from the type's System.ComponentModel.DisplayNameAttribute, or the type name when it has none.

```
public string Name { get; }
```

#### Property Value

**string**

### Value

 Current value of the metric; 0 before any round trip was processed and after [Clear()](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Clear).

```
public decimal Value { get; }
```

#### Property Value

**decimal**

## Methods

### Clear()

 Resets the metric: calls [OnClear()](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_OnClear) and sets [Value](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Value) to 0.

```
public void Clear()
```

### OnClear()

 Resets the accumulated state of a derived metric. Does nothing by default.

```
protected virtual void OnClear()
```

### OnProcess(HistoryMyTrade)

 Calculates the new value of the metric after a round trip.

```
protected abstract decimal OnProcess(HistoryMyTrade trade)
```

#### Parameters

**`trade` [HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)**

 The round trip.

#### Returns

**decimal**

 The new value; [Value](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Value) still holds the previous one.

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_PropertyChanged).

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 Name of the changed property.

### Process(HistoryMyTrade)

 Updates [Value](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Value) with the result of [OnProcess(HistoryMyTrade)](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_OnProcess_ATAS_DataFeedsCore_HistoryMyTrade_) for a round trip.

```
public void Process(HistoryMyTrade trade)
```

#### Parameters

**`trade` [HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)**

 The round trip.

#### Exceptions

**ArgumentNullException**

 `trade` is `null`.

## Events

### PropertyChanged

 Raised when [Value](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Value) changes.

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
