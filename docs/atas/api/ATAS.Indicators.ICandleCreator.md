<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ICandleCreator.html, scaricata il 2026-11-12 -->

# Interface ICandleCreator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents an interface for creating and managing indicator candles.

```
public interface ICandleCreator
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

### Candles

 Gets the list of [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) created by the candle creator.

```
List Candles { get; }
```

#### Property Value

**List**

### Name

 Gets the name of the candle creator.

```
string Name { get; }
```

#### Property Value

**string**

## Events

### OnCandleChanged

 Event raised when an [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) is changed.

```
event Action OnCandleChanged
```

#### Event Type

**Action**

### OnNewCandle

 Event raised when a new [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) is created.

```
event Action OnNewCandle
```

#### Event Type

**Action**

### OnRemoveCandle

 Event raised when an [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) is removed.

```
event Action OnRemoveCandle
```

#### Event Type

**Action**
