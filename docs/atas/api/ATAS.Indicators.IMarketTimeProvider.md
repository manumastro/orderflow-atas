<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IMarketTimeProvider.html, scaricata il 2026-11-12 -->

# Interface IMarketTimeProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Provides the current market and UTC time and timers driven by market data time.

```
public interface IMarketTimeProvider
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

### MarketTime

 Current market time.

```
DateTime MarketTime { get; }
```

#### Property Value

**DateTime**

### UtcTime

 Current UTC time.

```
DateTime UtcTime { get; }
```

#### Property Value

**DateTime**

## Methods

### SubscribeToTimer(TimeSpan, Action)

 Registers the callback and periodically calls it with specified period.

```
void SubscribeToTimer(TimeSpan period, Action callback)
```

#### Parameters

**`period` TimeSpan**

 A period of market data time used to repeatedly invoke the callback.

**`callback` Action**

 A method that is called each time a specified period of market data time passes.

### UnsubscribeFromTimer(TimeSpan, Action)

 Unregister the callback from periodic invocations.

```
void UnsubscribeFromTimer(TimeSpan period, Action callback)
```

#### Parameters

**`period` TimeSpan**

 Subscribed period of invocations.

**`callback` Action**

 A method to be unregistered.
