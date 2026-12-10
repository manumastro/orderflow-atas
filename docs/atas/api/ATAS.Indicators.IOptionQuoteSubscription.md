<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IOptionQuoteSubscription.html, scaricata il 2026-11-12 -->

# Interface IOptionQuoteSubscription

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A live subscription to one option's quotes. Dispose to unsubscribe.

Added in ATAS 8.0.15.

```
public interface IOptionQuoteSubscription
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

### Option

 The subscribed option security (strike, right and expiration are on the security).

```
Security Option { get; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### Summary

 The latest received summary (best bid/ask, last, open interest, day volume);
null until the first update arrives.

```
SecuritySummary? Summary { get; }
```

#### Property Value

**[SecuritySummary](ATAS.DataFeedsCore.SecuritySummary.md)**

## Events

### Changed

 Raised on a data-processing thread whenever [Summary](ATAS.Indicators.IOptionQuoteSubscription.md#ATAS_Indicators_IOptionQuoteSubscription_Summary) changes.

```
event Action? Changed
```

#### Event Type

**Action**
