<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IOnlineDataProvider.html, scaricata il 2026-11-12 -->

# Interface IOnlineDataProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for an online data provider that provides access to real-time market data.

```
public interface IOnlineDataProvider : IKnowFixedProfiles, IMarketByOrdersDataProvider, IMarketTimeProvider
```

**Inherited Members**

 [IKnowFixedProfiles.GetFixedProfile(FixedProfileRequest)](ATAS.Indicators.IKnowFixedProfiles.md#ATAS_Indicators_IKnowFixedProfiles_GetFixedProfile_ATAS_Indicators_FixedProfileRequest_)

 [IKnowFixedProfiles.RequestFixedProfileAsync(FixedProfileRequest)](ATAS.Indicators.IKnowFixedProfiles.md#ATAS_Indicators_IKnowFixedProfiles_RequestFixedProfileAsync_ATAS_Indicators_FixedProfileRequest_)

 [IKnowFixedProfiles.FixedProfileReceived](ATAS.Indicators.IKnowFixedProfiles.md#ATAS_Indicators_IKnowFixedProfiles_FixedProfileReceived)

 [IKnowFixedProfiles.FixedProfileBothCandlesReceived](ATAS.Indicators.IKnowFixedProfiles.md#ATAS_Indicators_IKnowFixedProfiles_FixedProfileBothCandlesReceived)

 [IMarketByOrdersDataProvider.MarketByOrders](ATAS.Indicators.IMarketByOrdersDataProvider.md#ATAS_Indicators_IMarketByOrdersDataProvider_MarketByOrders)

 [IMarketTimeProvider.SubscribeToTimer(TimeSpan, Action)](ATAS.Indicators.IMarketTimeProvider.md#ATAS_Indicators_IMarketTimeProvider_SubscribeToTimer_System_TimeSpan_System_Action_)

 [IMarketTimeProvider.UnsubscribeFromTimer(TimeSpan, Action)](ATAS.Indicators.IMarketTimeProvider.md#ATAS_Indicators_IMarketTimeProvider_UnsubscribeFromTimer_System_TimeSpan_System_Action_)

 [IMarketTimeProvider.MarketTime](ATAS.Indicators.IMarketTimeProvider.md#ATAS_Indicators_IMarketTimeProvider_MarketTime)

 [IMarketTimeProvider.UtcTime](ATAS.Indicators.IMarketTimeProvider.md#ATAS_Indicators_IMarketTimeProvider_UtcTime)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [MboAnalyticsDataProviderExtensions.GetMboAnalyticsDataProvider(IOnlineDataProvider?)](ATAS.Indicators.MboAnalyticsDataProviderExtensions.md#ATAS_Indicators_MboAnalyticsDataProviderExtensions_GetMboAnalyticsDataProvider_ATAS_Indicators_IOnlineDataProvider_)

 [MboAnalyticsDataProviderExtensions.TryGetMboAnalyticsDataProvider(IOnlineDataProvider?, out IMboAnalyticsDataProvider?)](ATAS.Indicators.MboAnalyticsDataProviderExtensions.md#ATAS_Indicators_MboAnalyticsDataProviderExtensions_TryGetMboAnalyticsDataProvider_ATAS_Indicators_IOnlineDataProvider_ATAS_DataFeedsCore_IMboAnalyticsDataProvider__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### CumulativeDomAsks

 Gets the cumulative DOM (Depth of Market) asks volume.

```
decimal CumulativeDomAsks { get; }
```

#### Property Value

**decimal**

### CumulativeDomBids

 Gets the cumulative DOM (Depth of Market) bids volume.

```
decimal CumulativeDomBids { get; }
```

#### Property Value

**decimal**

## Methods

### AddAlert(string, string, string, Color, Color)

 Adds an alert with the specified parameters.

```
void AddAlert(string soundFile, string instrument, string message, Color background, Color foreground)
```

#### Parameters

**`soundFile` string**

 The path of the sound file to be played as part of the alert.

**`instrument` string**

 The name of the instrument associated with the alert.

**`message` string**

 The message text of the alert.

**`background` Color**

 The background color to be used for the alert.

**`foreground` Color**

 The foreground color to be used for the alert.

### AddAlert(string, string, string, Color, Color, DateTime)

 Adds an alert with the specified details to the indicator.

```
void AddAlert(string soundFile, string instrument, string message, Color background, Color foreground, DateTime time)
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

**`time` DateTime**

 Time when alert was triggered

### AddAlert(string, string, string, Color, Color, DateTime, bool)

 Adds an alert and controls whether a popup notification is shown.

Not in ATAS 8.0.15 yet: available from the next version.

```
void AddAlert(string soundFile, string instrument, string message, Color background, Color foreground, DateTime time, bool showPopup)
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

**`time` DateTime**

 Time when alert was triggered

**`showPopup` bool**

 Whether the alert also shows a popup notification.

### GetContractRolloversAsync(DateTime, DateTime, ContractRolloverType, CancellationToken)

 Retrieves historical contract rollover data for a continuous instrument.

Added in ATAS 8.0.15.

```
Task GetContractRolloversAsync(DateTime from, DateTime to, ContractRolloverType type, CancellationToken cancellation = default)
```

#### Parameters

**`from` DateTime**

 Start date (inclusive) for retrieving rollover history.

**`to` DateTime**

 End date (inclusive) for retrieving rollover history.

**`type` [ContractRolloverType](ATAS.Indicators.ContractRolloverType.md)**

 Rollover calculation method to use. See [ContractRolloverType](ATAS.Indicators.ContractRolloverType.md) for available options.

**`cancellation` CancellationToken**

 Optional cancellation token to interrupt the operation.

#### Returns

**Task**

 A task representing the asynchronous operation.
The result contains historical rollover dates and associated contracts for the instrument.

### GetCumulativeTradesMaxDepth(CumulativeTradesMode)

 Returns the maximum history depth of cumulative trades the server keeps for the
specified mode, or System.TimeSpan.Zero when the depth is unknown.

Added in ATAS 8.0.15.

```
TimeSpan GetCumulativeTradesMaxDepth(CumulativeTradesMode mode)
```

#### Parameters

**`mode` [CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)**

 The mode used to filter cumulative trades by their aggregated volume.

#### Returns

**TimeSpan**

### GetCumulativeTradesSessionLimit(CumulativeTradesMode)

 Returns the maximum number of cumulative trades the server returns per trading session
for the specified mode, or 0 when the limit is unknown or not applied.

Added in ATAS 8.0.15.

```
int GetCumulativeTradesSessionLimit(CumulativeTradesMode mode)
```

#### Parameters

**`mode` [CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)**

 The mode used to filter cumulative trades by their aggregated volume.

#### Returns

**int**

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

### GetMarketByOrdersCache(TimeSpan)

 Returns a market by order data cache.

```
IMarketByOrdersCache GetMarketByOrdersCache(TimeSpan period)
```

#### Parameters

**`period` TimeSpan**

 Specifies the time period for which Market-by-Order updates are stored in [IMarketByOrdersCache](ATAS.Indicators.IMarketByOrdersCache.md).

#### Returns

**[IMarketByOrdersCache](ATAS.Indicators.IMarketByOrdersCache.md)**

 The [IMarketByOrdersCache](ATAS.Indicators.IMarketByOrdersCache.md) object representing the current state and allowing to receive real-time updates.

### GetMarketByOrdersWithTradesCache(TimeSpan)

 Returns a market by order data and trades cache.

```
IMarketByOrdersWithTradesCache GetMarketByOrdersWithTradesCache(TimeSpan period)
```

#### Parameters

**`period` TimeSpan**

 Specifies the time period for which trades are stored in [IMarketByOrdersWithTradesCache](ATAS.Indicators.IMarketByOrdersWithTradesCache.md).

#### Returns

**[IMarketByOrdersWithTradesCache](ATAS.Indicators.IMarketByOrdersWithTradesCache.md)**

 The [IMarketByOrdersWithTradesCache](ATAS.Indicators.IMarketByOrdersWithTradesCache.md) object representing the cache.

### GetMarketDepthSnapshot()

 Gets a snapshot of the current market depth data.

```
IEnumerable GetMarketDepthSnapshot()
```

#### Returns

**IEnumerable**

 An IEnumerable of [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the current market depth data.

### GetMarketDepthSnapshotsAsync(MarketDepthSnapshotRequest, CancellationToken)

 Asynchronously retrieves market depth snapshots from the server.

```
Task> GetMarketDepthSnapshotsAsync(MarketDepthSnapshotRequest request, CancellationToken cancellation = default)
```

#### Parameters

**`request` [MarketDepthSnapshotRequest](ATAS.Indicators.MarketDepthSnapshotRequest.md)**

 An object that describes parameters of the requested snapshots.

**`cancellation` CancellationToken**

 Cancellation token.

#### Returns

**Task>**

 Snapshots of market depth.

### GetSessionWorkingTime(DateTime)

 Returns the trading session working window containing the specified time,
or null when the time is outside a working window or the session schedule is unknown.

Added in ATAS 8.0.15.

```
SessionWorkingTime? GetSessionWorkingTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 A time within the session.

#### Returns

**[SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)?**

### GetTradesCache(TimeSpan)

 Returns a trades cache.

```
ITradesCache GetTradesCache(TimeSpan period)
```

#### Parameters

**`period` TimeSpan**

 Specifies the time period for which trades are stored in [ITradesCache](ATAS.Indicators.ITradesCache.md).

#### Returns

**[ITradesCache](ATAS.Indicators.ITradesCache.md)**

 The [ITradesCache](ATAS.Indicators.ITradesCache.md) object representing the trades cache.

### IsNewMonth(DateTime, DateTime)

 Checks if the provided new time indicates a new trading month compared to the previous time.

```
bool IsNewMonth(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

**`newTime` DateTime**

#### Returns

**bool**

### IsNewSession(DateTime, DateTime)

 Checks if the provided new time indicates a new trading session compared to the previous time.

```
bool IsNewSession(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

**`newTime` DateTime**

#### Returns

**bool**

### IsNewWeek(DateTime, DateTime)

 Checks if the provided new time indicates a new trading week compared to the previous time.

```
bool IsNewWeek(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

**`newTime` DateTime**

#### Returns

**bool**

### RedrawChart(RedrawArg)

 Redraws the chart based on the provided redraw argument.

```
void RedrawChart(RedrawArg redrawArg)
```

#### Parameters

**`redrawArg` [RedrawArg](ATAS.Indicators.RedrawArg.md)**

 The redraw argument specifying the region to redraw.

### RequestCumulativeTrades(CumulativeTradesRequest)

 Requests historical cumulative trade data based on the provided request.

```
void RequestCumulativeTrades(CumulativeTradesRequest request)
```

#### Parameters

**`request` [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md)**

 The cumulative trades request specifying the data range.

### Subscribe()

 Subscribes to the data provider to start receiving real-time data updates.

```
void Subscribe()
```

### SubscribeMarketByOrdersData()

 Subscribes to the market by order data.

```
Task SubscribeMarketByOrdersData()
```

#### Returns

**Task**

### Unsubscribe()

 Unsubscribes from the data provider to stop receiving real-time data updates.

```
void Unsubscribe()
```

## Events

### BestBidAskChanged

 Event that is raised when the best bid or ask prices have changed.

```
event Action BestBidAskChanged
```

#### Event Type

**Action**

#### Remarks

 The handler receives the [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the new best bid or ask prices.

### HistoricalCumulativeTrades

 Event that is raised when historical cumulative trades data is received.

```
event Action> HistoricalCumulativeTrades
```

#### Event Type

**Action>**

#### Remarks

 The handler receives the request object for historical cumulative trades and the collection of historical cumulative trades data.

### MarketByOrdersChanged

 Event that is raised when real-time market by order data have changed.

```
event Action> MarketByOrdersChanged
```

#### Event Type

**Action>**

#### Remarks

 The handler receives an System.Collections.Generic.IEnumerable<T> of [MarketByOrder](ATAS.DataFeedsCore.MarketByOrder.md) representing the changed market by order data.

### MarketDepthsChanged

 Event that is raised when market depths have changed.

```
event Action> MarketDepthsChanged
```

#### Event Type

**Action>**

#### Remarks

 The handler receives the collection of [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the updated market depths.

### NewCumulativeTrade

 Event that is raised when a new cumulative trade is received.

```
event Action NewCumulativeTrade
```

#### Event Type

**Action**

#### Remarks

 The handler receives the new cumulative trade object.

### NewTrades

 Event that is raised when new trades are received.

```
event Action> NewTrades
```

#### Event Type

**Action>**

#### Remarks

 The handler receives an System.Collections.Generic.IEnumerable<T> of [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the new trades.

### UpdateCumulativeTrade

 Event that is raised when an update to a cumulative trade is received.

```
event Action UpdateCumulativeTrade
```

#### Event Type

**Action**

#### Remarks

 The handler receives the updated cumulative trade object.
