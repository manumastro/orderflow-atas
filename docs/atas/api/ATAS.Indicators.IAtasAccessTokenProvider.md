<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IAtasAccessTokenProvider.html, scaricata il 2026-11-12 -->

# Interface IAtasAccessTokenProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Gives an indicator the access token of the ATAS account the platform is signed in with: an access token of
the ATAS identity server (id.atas.net), which ATAS data services check before they answer. The Options X-Ray
indicators send it to the options data server, which serves ATAS accounts only.
Resolved through [IIndicatorServiceProvider](ATAS.Indicators.IIndicatorServiceProvider.md); hosts that do not register it have no token to
give, and so does a host whose account the identity server does not know.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface IAtasAccessTokenProvider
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

The token opens ATAS services in the name of the account. An indicator may send it to an ATAS service over
HTTPS and nowhere else, and must not store it: it is asked for before each request and lives for about an hour.

The Options X-Ray pack is built apart from the platform and finds this interface by its full name and the
two members by theirs: renaming any of them leaves its indicators without data once the open API of the
options data server is closed. See docs/PLAT-5216.

## Methods

### GetAccessTokenAsync(CancellationToken)

 Returns a valid access token, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when there is none: not signed in, a white label
build, the identity server rejected the account or is unreachable. Never throws.

```
Task GetAccessTokenAsync(CancellationToken cancellationToken)
```

#### Parameters

**`cancellationToken` CancellationToken**

#### Returns

**Task**

### Invalidate()

 Drops the cached token after a service rejected it, so the next call gets a new one.

```
void Invalidate()
```
