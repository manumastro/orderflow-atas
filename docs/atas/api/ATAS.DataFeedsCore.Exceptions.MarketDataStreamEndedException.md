<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Exceptions.MarketDataStreamEndedException.html, scaricata il 2026-11-12 -->

# Class MarketDataStreamEndedException

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Exceptions](ATAS.DataFeedsCore.Exceptions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A connector that streamed a security's market data can no longer stream it while its connection stays up: the source
refused or dropped that one contract (an unknown symbol, a contract limit, a subscription the feed ended). Raised with
[SubscribeMarketDataResult](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_SubscribeMarketDataResult) for that security, it tells the platform's trading core that the
connector is no longer a market data source of the security's instruments, so another connector that streams them takes
over - the core's failover of a connector that went away, for one contract - and the platform tells the user (PLAT-5182:
the SBE connector of the ATAS servers raises it for a security the server refuses). A failed subscription of any other
kind keeps its meaning (the core ignores it).

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed class MarketDataStreamEndedException : Exception
```

**Inheritance**

 object

 Exception

 MarketDataStreamEndedException

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [ConnectionRefusalExtensions.FindConnectionRefusal(Exception?)](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md#ATAS_DataFeedsCore_ConnectionRefusalExtensions_FindConnectionRefusal_System_Exception_)

 [ConnectionRefusalExtensions.IsConnectionRefusal(Exception?)](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md#ATAS_DataFeedsCore_ConnectionRefusalExtensions_IsConnectionRefusal_System_Exception_)

 [ConnectionRefusalExtensions.TryGetConnectionRefusal(Exception?, out ConnectionRefusalReason)](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md#ATAS_DataFeedsCore_ConnectionRefusalExtensions_TryGetConnectionRefusal_System_Exception_ATAS_DataFeedsCore_ConnectionRefusalReason__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### MarketDataStreamEndedException(string)

 Initializes the exception.

```
public MarketDataStreamEndedException(string message)
```

#### Parameters

**`message` string**

 Why the source stopped streaming the security; shown to the user.
