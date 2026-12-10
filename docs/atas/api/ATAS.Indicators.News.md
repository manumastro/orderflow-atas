<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.html, scaricata il 2026-11-12 -->

# Namespace ATAS.Indicators.News

### Classes

**[Dividend](ATAS.Indicators.News.Dividend.md)**

 A historical dividend payment of a stock, as returned by [GetDividendsAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetDividendsAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_).
Unlike [DividendEvent](ATAS.Indicators.News.DividendEvent.md) (the dividend calendar), it carries the paid amount and the related dates.
All dates are calendar dates (midnight) in UTC; their System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

Added in ATAS 8.0.15.

**[DividendEvent](ATAS.Indicators.News.DividendEvent.md)**

 A dividend calendar entry of a stock, as returned by [GetDividendsCalendarAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetDividendsCalendarAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_).
The calendar feed provides only the symbol and the date; use [Dividend](ATAS.Indicators.News.Dividend.md) for the amounts.

Added in ATAS 8.0.15.

**[EarningsEvent](ATAS.Indicators.News.EarningsEvent.md)**

 An earnings report of a stock (past or scheduled), as returned by [GetEarningsAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEarningsAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_)
and delivered by [EarningsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EarningsReceived). Before the report the record carries the
estimate only; on the report date it is revised with the actual figures.
All dates are calendar dates (midnight) in UTC; their System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

Added in ATAS 8.0.15.

**[EarningsTrend](ATAS.Indicators.News.EarningsTrend.md)**

 Analyst estimates of a stock for one forecast horizon, as returned by [GetEarningsTrendsAsync(string, string, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEarningsTrendsAsync_System_String_System_String_System_Threading_CancellationToken_).
Values are passed through from the EODHD earnings trends feed without rescaling; any of them is
[null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the feed does not provide it.

Added in ATAS 8.0.15.

**[EconomicEvent](ATAS.Indicators.News.EconomicEvent.md)**

 A macroeconomic release (past or scheduled), as returned by [GetEconomicEventsAsync(string?, string?, EconomicEventComparison?, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEconomicEventsAsync_System_String_System_String_System_Nullable_ATAS_Indicators_News_EconomicEventComparison__System_DateTime_System_Threading_CancellationToken_)
and delivered by [EconomicEventsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EconomicEventsReceived). A scheduled release has no
[Actual](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Actual) value yet; when the figures are published the event is delivered again with the same [Id](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Id).
Numeric values are passed through from the EODHD economic events feed in the units the indicator is published in.

Added in ATAS 8.0.15.

**[EconomicEventComparisonExtensions](ATAS.Indicators.News.EconomicEventComparisonExtensions.md)**

 Conversions of [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md) to the text codes used by the news server
and in [Comparison](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Comparison).

Added in ATAS 8.0.15.

**[NewsArticle](ATAS.Indicators.News.NewsArticle.md)**

 A financial news article delivered by [NewsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_NewsReceived).
Articles come from the EODHD financial news feed through the ATAS news server.

Added in ATAS 8.0.15.

**[NewsSentiment](ATAS.Indicators.News.NewsSentiment.md)**

 Sentiment scores of a [NewsArticle](ATAS.Indicators.News.NewsArticle.md), passed through unchanged from the EODHD news feed.

Added in ATAS 8.0.15.

### Interfaces

**[INewsProvider](ATAS.Indicators.News.INewsProvider.md)**

 Access to financial news, economic events, earnings and dividend data of the ATAS news server
(data sourced from EODHD). Requires the news feature of the user's subscription.

Added in ATAS 8.0.15.

### Enums

**[EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)**

 Comparison basis of an economic indicator value, used to filter economic events in [INewsProvider](ATAS.Indicators.News.INewsProvider.md).
Corresponds to the text values of [Comparison](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Comparison).

Added in ATAS 8.0.15.

**[EconomicEventImportance](ATAS.Indicators.News.EconomicEventImportance.md)**

 Market impact of an economic event. EODHD does not expose importance, so the NewsAggregator
server derives it from the `(country, type)` pair and delivers it with each event.

Added in ATAS 8.0.15.
