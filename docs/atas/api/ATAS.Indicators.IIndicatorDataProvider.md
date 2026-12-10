<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IIndicatorDataProvider.html, scaricata il 2026-11-12 -->

# Interface IIndicatorDataProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a data provider for an indicator, providing access to various data and services related to the indicator.

```
public interface IIndicatorDataProvider
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [MboAnalyticsDataProviderExtensions.GetMboAnalyticsDataProvider(IIndicatorDataProvider?)](ATAS.Indicators.MboAnalyticsDataProviderExtensions.md#ATAS_Indicators_MboAnalyticsDataProviderExtensions_GetMboAnalyticsDataProvider_ATAS_Indicators_IIndicatorDataProvider_)

 [MboAnalyticsDataProviderExtensions.TryGetMboAnalyticsDataProvider(IIndicatorDataProvider?, out IMboAnalyticsDataProvider?)](ATAS.Indicators.MboAnalyticsDataProviderExtensions.md#ATAS_Indicators_MboAnalyticsDataProviderExtensions_TryGetMboAnalyticsDataProvider_ATAS_Indicators_IIndicatorDataProvider_ATAS_DataFeedsCore_IMboAnalyticsDataProvider__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### CandlesDataProvider

 Gets the candle series provider (other timeframes / other instruments), or null when
the host does not supply candle series. See [IsAvailable](ATAS.Indicators.ICandlesDataProvider.md#ATAS_Indicators_ICandlesDataProvider_IsAvailable).
The default implementation keeps custom hosts source-compatible.

Added in ATAS 8.0.15.

```
ICandlesDataProvider? CandlesDataProvider { get; }
```

#### Property Value

**[ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md)**

### CandlesDataSeries

 Gets the collection of candle part series used by the indicator.

```
ObservableCollection CandlesDataSeries { get; }
```

#### Property Value

**ObservableCollection**

### ChartInfo

 Gets the chart information associated with the indicator.

```
IChart ChartInfo { get; }
```

#### Property Value

**[IChart](ATAS.Indicators.IChart.md)**

### GlobalPlatformSettings

 Gets the global platform settings used by the indicator.

```
IPlatformSettings GlobalPlatformSettings { get; }
```

#### Property Value

**[IPlatformSettings](ATAS.Indicators.IPlatformSettings.md)**

### InstrumentInfo

 Gets the instrument information associated with the indicator's instrument.

```
IInstrumentInfo InstrumentInfo { get; }
```

#### Property Value

**[IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)**

### InstrumentMarketDataProvider

 Gets the live market-data provider (trades / best bid-ask / order book of other
instruments), or null when the host does not supply it.
See [IsAvailable](ATAS.Indicators.IInstrumentMarketDataProvider.md#ATAS_Indicators_IInstrumentMarketDataProvider_IsAvailable).
The default implementation keeps custom hosts source-compatible.

Added in ATAS 8.0.15.

```
IInstrumentMarketDataProvider? InstrumentMarketDataProvider { get; }
```

#### Property Value

**[IInstrumentMarketDataProvider](ATAS.Indicators.IInstrumentMarketDataProvider.md)**

### MarketDepthInfoProvider

 Gets the market depth information provider used by the indicator to access market depth data.

```
MarketDepthInfoProvider MarketDepthInfoProvider { get; }
```

#### Property Value

**[MarketDepthInfoProvider](ATAS.Indicators.MarketDepthInfoProvider.md)**

### Name

 Gets the name of the indicator data provider.

```
string Name { get; }
```

#### Property Value

**string**

### OnlineDataProvider

 Gets the online data provider used by the indicator to fetch real-time data.

```
IOnlineDataProvider OnlineDataProvider { get; }
```

#### Property Value

**[IOnlineDataProvider](ATAS.Indicators.IOnlineDataProvider.md)**

### OptionsDataProvider

 Gets the options data provider for the chart's security, or null when the host
does not supply options data. See [IsAvailable](ATAS.Indicators.IOptionsDataProvider.md#ATAS_Indicators_IOptionsDataProvider_IsAvailable).
The default implementation keeps custom hosts source-compatible.

Added in ATAS 8.0.15.

```
IOptionsDataProvider? OptionsDataProvider { get; }
```

#### Property Value

**[IOptionsDataProvider](ATAS.Indicators.IOptionsDataProvider.md)**

### Panels

 Gets the collection of panels associated with the indicator.

```
ObservableCollection Panels { get; }
```

#### Property Value

**ObservableCollection**

### Storage

 Gets path-free storage scoped to the current indicator.

Not in ATAS 8.0.15 yet: available from the next version.

```
IIndicatorStorage Storage { get; }
```

#### Property Value

**[IIndicatorStorage](ATAS.Indicators.IIndicatorStorage.md)**

### TradingManager

 Gets the trading manager used by the indicator to manage trading-related tasks.

```
ITradingManager TradingManager { get; }
```

#### Property Value

**[ITradingManager](ATAS.Indicators.ITradingManager.md)**

### TradingStatisticsProvider

 Gets the trading statistics provider used by the indicator to access trading-related statistics.

```
ITradingStatisticsProvider TradingStatisticsProvider { get; }
```

#### Property Value

**[ITradingStatisticsProvider](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md)**

## Methods

### AddAlert(string, string, string, Color, Color, DateTime?)

 Adds an alert with the specified details to the indicator.

Added in ATAS 8.0.15.

```
void AddAlert(string soundFile, string instrument, string message, Color background, Color foreground, DateTime? time = null)
```

#### Parameters

**`soundFile` string**

 The sound file to play for the alert.

**`instrument` string**

 The instrument associated with the alert.

**`message` string**

 The alert message.

**`background` Color**

 The background color of the alert.

**`foreground` Color**

 The foreground color of the alert.

**`time` DateTime?**

 Exact time for alert

### AddAlert(string, string, string, Color, Color, DateTime?, bool)

 Adds an alert and controls whether a popup notification is shown.

Not in ATAS 8.0.15 yet: available from the next version.

```
void AddAlert(string soundFile, string instrument, string message, Color background, Color foreground, DateTime? time, bool showPopup)
```

#### Parameters

**`soundFile` string**

 The sound file to play for the alert.

**`instrument` string**

 The instrument associated with the alert.

**`message` string**

 The alert message.

**`background` Color**

 The background color of the alert.

**`foreground` Color**

 The foreground color of the alert.

**`time` DateTime?**

 Exact time for alert; the current market time of the instrument when [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**`showPopup` bool**

 Whether the alert also shows a popup notification.

### DoActionInGuiThread(Action)

 Executes the specified action on the GUI thread.

```
void DoActionInGuiThread(Action action)
```

#### Parameters

**`action` Action**

 The action to execute on the GUI thread.

### GetCustomStartTime(DateTime, TimeSpan)

 Gets custom candle begin time with specified timeframe and current time

```
DateTime GetCustomStartTime(DateTime time, TimeSpan timeFrame)
```

#### Parameters

**`time` DateTime**

**`timeFrame` TimeSpan**

#### Returns

**DateTime**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if a new trading session has started; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### GetService()

 Resolves registered services

```
 Added in ATAS 8.0.15.

```

```
T GetService()
```

#### Returns

**T**

 Instance of the service

#### Type Parameters

**`T`**

 ype of the service

### IsNewMonth(DateTime, DateTime)

 Checks whether a new trading month has started between the specified previous time and new time.

```
bool IsNewMonth(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 The previous time.

**`newTime` DateTime**

 The new time.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if a new trading month has started; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### IsNewSession(DateTime, DateTime)

 Checks whether a new trading session has started between the specified previous time and new time.

```
bool IsNewSession(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 The previous time.

**`newTime` DateTime**

 The new time.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if a new trading session has started; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### IsNewWeek(DateTime, DateTime)

 Checks whether a new trading week has started between the specified previous time and new time.

```
bool IsNewWeek(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 The previous time.

**`newTime` DateTime**

 The new time.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if a new trading week has started; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).
