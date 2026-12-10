<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ISupportMarketDataRejects.html, scaricata il 2026-11-12 -->

# Interface ISupportMarketDataRejects

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A connector whose server can refuse the market data of one security while the connection stays up: the ATAS servers
(SBE) refuse a subscription to a security of an exchange the user's group has no rights to
(`Emulation/Server/Server_SBE.cs`, `ProcessMarketDataRequest`: "Access denied."). Nothing comes for that
security until the connector subscribes it again and the server grants it.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface ISupportMarketDataRejects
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

## Remarks

 A refusal is not a connector [Error](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_Error): the connection is healthy and every other security
keeps streaming, so it is reported per security, for a consumer that shows a security's market data to say why none
comes.

## Events

### MarketDataRejected

 The server refused the market data subscription of the security; the text is the server's reason.

```
event ConnectorEventHandler? MarketDataRejected
```

#### Event Type

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-2.md)**
