<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IConnectorExchangeInfoProvider.html, scaricata il 2026-11-12 -->

# Interface IConnectorExchangeInfoProvider

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Defines methods to retrieve exchange information based on security or exchange codes.

Added in ATAS 8.0.15.

```
public interface IConnectorExchangeInfoProvider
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

 Implementations of this interface provide lookup functionality for mapping security codes to exchange
codes and retrieving exchange details. This is typically used in scenarios where securities are associated with
specific exchanges, and such associations need to be resolved programmatically.

## Methods

### TryGetExchangeCode(string, out string?)

 Attempts to retrieve the exchange code associated with the specified security code.

```
bool TryGetExchangeCode(string securityCode, out string? exchangeCode)
```

#### Parameters

**`securityCode` string**

 The security code for which to look up the corresponding exchange code. Cannot be null or empty.

**`exchangeCode` string**

 When this method returns, contains the exchange code associated with the specified security code, if found;
otherwise, null.

#### Returns

**bool**

 true if the exchange code was found for the specified security code; otherwise, false.
