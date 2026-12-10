<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IMarketDataPublisher.html, scaricata il 2026-11-12 -->

# Interface IMarketDataPublisher

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Reports the outcome of the market data subscription requests of a connector.

```
public interface IMarketDataPublisher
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

## Events

### SubscribeMarketDataResult

 Raised after a subscription request has been sent to the broker (the error is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null)) and when
a subscription fails or is refused (with the error); the arguments are the securities and the error.

```
event ConnectorEventHandler, Exception?>? SubscribeMarketDataResult
```

#### Event Type

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-2.md), Exception>**

### UnsubscribeMarketDataResult

 Raised when an unsubscription request fails; the arguments are the securities and the error.

```
event ConnectorEventHandler, Exception?>? UnsubscribeMarketDataResult
```

#### Event Type

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-2.md), Exception>**
