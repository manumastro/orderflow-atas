<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.INewsProvider.html, scaricata il 2026-11-12 -->

# Interface INewsProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 Access to financial news, economic events, earnings and dividend data of the ATAS news server
(data sourced from EODHD). Requires the news feature of the user's subscription.

Added in ATAS 8.0.15.

```
public interface INewsProvider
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

Instruments are identified by the ATAS instrument code and exchange (for example, `AAPL` and `NASDAQ`);
the server maps them to the data-feed symbols. Earnings and dividend requests for an instrument without such a mapping fail.

A System.DateTime argument with System.DateTimeKind.Unspecified is treated as UTC and a local one is converted to UTC.
History requests for news and economic events cover at most the last 365 days.

Events may be raised on a background thread, not on the UI thread. Exceptions thrown by event handlers are swallowed.
Network methods throw System.InvalidOperationException when the news service is not available
(the feature is not enabled, the server address is unknown, there is no platform session, or the history
request failed after several attempts).

## Methods

### GetDividendsAsync(string, string, DateTime, CancellationToken)

 Loads the dividend payments of an instrument with an ex-dividend date on or after `from`, ordered by that date.

```
Task> GetDividendsAsync(string code, string exchange, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`from` DateTime**

 The earliest ex-dividend date to return.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The dividend payments.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### GetDividendsCalendarAsync(string, string, DateTime, CancellationToken)

 Loads the dividend calendar entries of an instrument, including upcoming ones, dated on or after `from`,
ordered by date.

```
Task> GetDividendsCalendarAsync(string code, string exchange, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`from` DateTime**

 The earliest date to return.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The calendar entries.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### GetEarningsAsync(string, string, DateTime, CancellationToken)

 Loads the earnings reports of an instrument, including scheduled ones, whose report date is on or after
`from`, ordered by report date. The server keeps about ten years of history.

```
Task> GetEarningsAsync(string code, string exchange, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`from` DateTime**

 The earliest report date to return.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The earnings records.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### GetEarningsTrendsAsync(string, string, CancellationToken)

 Loads the analyst estimates of an instrument for all available forecast horizons. The data has no date filter.

```
Task> GetEarningsTrendsAsync(string code, string exchange, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The estimate records.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### GetEconomicEventsAsync(string?, string?, EconomicEventComparison?, DateTime, CancellationToken)

 Loads economic events matching the filter without subscribing. The result covers the period from
`from` to 30 days ahead, so it includes scheduled releases; [EconomicEventsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EconomicEventsReceived) is not raised.

```
Task> GetEconomicEventsAsync(string? country, string? type, EconomicEventComparison? comparison, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`country` string**

 The ISO 3166-1 alpha-2 country code, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty to match any country.

**`type` string**

 The indicator name (see [GetEventTypesAsync(CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEventTypesAsync_System_Threading_CancellationToken_)), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty to match any type.

**`comparison` [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)?**

 The comparison basis, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) to match any.

**`from` DateTime**

 The start of the period to load.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The matching events.

#### Exceptions

**ArgumentException**

 None of `country`, `type` and `comparison` is specified.

### GetEventCountriesAsync(CancellationToken)

 Gets the ISO 3166-1 alpha-2 codes of the countries for which economic events are available.
The result is cached after the first successful request.

```
Task> GetEventCountriesAsync(CancellationToken ct = default)
```

#### Parameters

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The list of country codes.

### GetEventTypesAsync(CancellationToken)

 Gets the catalog of known economic indicator names, the values of [Type](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Type).
The result is cached after the first successful request.

```
Task> GetEventTypesAsync(CancellationToken ct = default)
```

#### Parameters

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The list of indicator names.

### GetTagsAsync(CancellationToken)

 Gets the catalog of known news topic tags (upper case, sorted). The result is cached after the first successful request.

```
Task> GetTagsAsync(CancellationToken ct = default)
```

#### Parameters

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task>**

 The list of tags.

### SubscribeEarningsAsync(string, string, CancellationToken)

 Subscribes to revisions of the earnings records of an instrument, delivered through [EarningsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EarningsReceived).

```
Task SubscribeEarningsAsync(string code, string exchange, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the subscription is active.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### SubscribeEconomicEventsAsync(string?, string?, EconomicEventComparison?, DateTime, CancellationToken)

 Subscribes to economic events matching the filter. The events since `from`, including releases
scheduled for the next 30 days, are delivered through [EconomicEventsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EconomicEventsReceived) before the task completes,
then new and updated events follow.

```
Task SubscribeEconomicEventsAsync(string? country, string? type, EconomicEventComparison? comparison, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`country` string**

 The ISO 3166-1 alpha-2 country code, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty to match any country.

**`type` string**

 The indicator name (see [GetEventTypesAsync(CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEventTypesAsync_System_Threading_CancellationToken_)), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty to match any type.

**`comparison` [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)?**

 The comparison basis, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) to match any.

**`from` DateTime**

 The start of the history to load.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the history is delivered and the live subscription is active.

#### Exceptions

**ArgumentException**

 None of `country`, `type` and `comparison` is specified.

### SubscribeNewsBySymbolAsync(string, string, DateTime, CancellationToken)

 Subscribes to news about an instrument. The history since `from` is delivered through
[NewsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_NewsReceived) before the task completes, then live articles follow.

```
Task SubscribeNewsBySymbolAsync(string code, string exchange, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`from` DateTime**

 The start of the history to load.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the history is delivered and the live subscription is active.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### SubscribeNewsByTagAsync(string, DateTime, CancellationToken)

 Subscribes to news with a topic tag. The history since `from` is delivered through
[NewsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_NewsReceived) before the task completes, then live articles follow.

```
Task SubscribeNewsByTagAsync(string tag, DateTime from, CancellationToken ct = default)
```

#### Parameters

**`tag` string**

 The topic tag; see [GetTagsAsync(CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetTagsAsync_System_Threading_CancellationToken_).

**`from` DateTime**

 The start of the history to load.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the history is delivered and the live subscription is active.

#### Exceptions

**ArgumentException**

 `tag` is empty.

### UnsubscribeEarningsAsync(string, string, CancellationToken)

 Cancels a subscription made by [SubscribeEarningsAsync(string, string, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_SubscribeEarningsAsync_System_String_System_String_System_Threading_CancellationToken_). Does nothing when there is no such subscription.

```
Task UnsubscribeEarningsAsync(string code, string exchange, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the subscription is cancelled.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### UnsubscribeEconomicEventsAsync(string?, string?, EconomicEventComparison?, CancellationToken)

 Cancels a subscription made by [SubscribeEconomicEventsAsync(string?, string?, EconomicEventComparison?, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_SubscribeEconomicEventsAsync_System_String_System_String_System_Nullable_ATAS_Indicators_News_EconomicEventComparison__System_DateTime_System_Threading_CancellationToken_) with the same filter.
Does nothing when there is no such subscription.

```
Task UnsubscribeEconomicEventsAsync(string? country, string? type, EconomicEventComparison? comparison, CancellationToken ct = default)
```

#### Parameters

**`country` string**

 The country code of the subscription, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**`type` string**

 The indicator name of the subscription, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**`comparison` [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)?**

 The comparison basis of the subscription, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the subscription is cancelled.

#### Exceptions

**ArgumentException**

 None of `country`, `type` and `comparison` is specified.

### UnsubscribeNewsBySymbolAsync(string, string, CancellationToken)

 Cancels a subscription made by [SubscribeNewsBySymbolAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_SubscribeNewsBySymbolAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_). Does nothing when there is no such subscription.

```
Task UnsubscribeNewsBySymbolAsync(string code, string exchange, CancellationToken ct = default)
```

#### Parameters

**`code` string**

 The ATAS instrument code.

**`exchange` string**

 The ATAS exchange of the instrument.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the subscription is cancelled.

#### Exceptions

**ArgumentException**

 `code` or `exchange` is empty.

### UnsubscribeNewsByTagAsync(string, CancellationToken)

 Cancels a subscription made by [SubscribeNewsByTagAsync(string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_SubscribeNewsByTagAsync_System_String_System_DateTime_System_Threading_CancellationToken_). Does nothing when there is no such subscription.

```
Task UnsubscribeNewsByTagAsync(string tag, CancellationToken ct = default)
```

#### Parameters

**`tag` string**

 The topic tag.

**`ct` CancellationToken**

 A token to cancel the request.

#### Returns

**Task**

 A task that completes when the subscription is cancelled.

## Events

### EarningsReceived

 Occurs when earnings records of instruments subscribed with [SubscribeEarningsAsync(string, string, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_SubscribeEarningsAsync_System_String_System_String_System_Threading_CancellationToken_) are revised
by the server (for example, when the actual figures are published on the report date).
No history is delivered through this event; use [GetEarningsAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEarningsAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_) for it.

```
event Action>? EarningsReceived
```

#### Event Type

**Action>**

### EconomicEventsReceived

 Occurs when economic events arrive: the history batch requested by [SubscribeEconomicEventsAsync(string?, string?, EconomicEventComparison?, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_SubscribeEconomicEventsAsync_System_String_System_String_System_Nullable_ATAS_Indicators_News_EconomicEventComparison__System_DateTime_System_Threading_CancellationToken_)
and then new or updated events (for example, a published [Actual](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Actual) value) for all active subscriptions.

```
event Action>? EconomicEventsReceived
```

#### Event Type

**Action>**

### NewsReceived

 Occurs when news articles arrive: the history batch requested by a subscription and then live articles
for all active news subscriptions.

```
event Action>? NewsReceived
```

#### Event Type

**Action>**
