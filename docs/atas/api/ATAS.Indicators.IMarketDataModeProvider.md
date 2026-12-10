<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IMarketDataModeProvider.html, scaricata il 2026-11-12 -->

# Interface IMarketDataModeProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Tells an indicator whether the platform shows the live market or plays history (Market Replay).
Indicators that load external data by time use it to stop taking live updates during replay and to know
which window is played. Resolved through [IIndicatorServiceProvider](ATAS.Indicators.IIndicatorServiceProvider.md); hosts that do not register
it have no replay, so its absence means live.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface IMarketDataModeProvider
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

 A mode change reloads the charts and re-creates their indicators, so the mode can be read once
when the indicator starts its data flow.

## Properties

### IsReplay

 True while a replay session is loaded: the chart shows history cut at the replay position.

```
bool IsReplay { get; }
```

#### Property Value

**bool**

### PlaybackRange

 The played window in UTC; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not in replay.

```
MarketDataPlaybackRange? PlaybackRange { get; }
```

#### Property Value

**[MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)?**
