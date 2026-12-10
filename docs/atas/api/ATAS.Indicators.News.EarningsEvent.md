<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.EarningsEvent.html, scaricata il 2026-11-12 -->

# Class EarningsEvent

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 An earnings report of a stock (past or scheduled), as returned by [GetEarningsAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEarningsAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_)
and delivered by [EarningsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EarningsReceived). Before the report the record carries the
estimate only; on the report date it is revised with the actual figures.
All dates are calendar dates (midnight) in UTC; their System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

Added in ATAS 8.0.15.

```
public sealed class EarningsEvent
```

**Inheritance**

 object

 EarningsEvent

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### EarningsEvent()

```
public EarningsEvent()
```

## Properties

### Actual

 Gets the reported earnings per share, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) while the results are not yet published.

```
public double? Actual { get; init; }
```

#### Property Value

**double?**

### BeforeAfterMarket

 Gets the report timing relative to the trading session as text supplied by the data feed
(for example, `BeforeMarket`), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when unknown.

```
public string? BeforeAfterMarket { get; init; }
```

#### Property Value

**string**

### Code

 Gets the ticker in the EODHD data-feed format (for example, `AAPL.US`), not the ATAS code/exchange pair.

```
public string Code { get; init; }
```

#### Property Value

**string**

### Currency

 Gets the currency code of the EPS values, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not provided.

```
public string? Currency { get; init; }
```

#### Property Value

**string**

### Date

 Gets the end date of the fiscal period the results refer to (UTC, date only).

```
public DateTime Date { get; init; }
```

#### Property Value

**DateTime**

### Difference

 Gets the earnings surprise, the difference between [Actual](ATAS.Indicators.News.EarningsEvent.md#ATAS_Indicators_News_EarningsEvent_Actual) and [Estimate](ATAS.Indicators.News.EarningsEvent.md#ATAS_Indicators_News_EarningsEvent_Estimate) as supplied
by the data feed, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? Difference { get; init; }
```

#### Property Value

**double?**

### Estimate

 Gets the consensus estimate of earnings per share, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? Estimate { get; init; }
```

#### Property Value

**double?**

### Id

 Gets the stable identifier of the record, derived from [Code](ATAS.Indicators.News.EarningsEvent.md#ATAS_Indicators_News_EarningsEvent_Code) and [ReportDate](ATAS.Indicators.News.EarningsEvent.md#ATAS_Indicators_News_EarningsEvent_ReportDate).
A later revision of the same report has the same identifier.

```
public string Id { get; init; }
```

#### Property Value

**string**

### Percent

 Gets the earnings surprise in percent as supplied by the data feed, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? Percent { get; init; }
```

#### Property Value

**double?**

### ReportDate

 Gets the date the company reports (or reported) the results (UTC, date only).

```
public DateTime ReportDate { get; init; }
```

#### Property Value

**DateTime**
