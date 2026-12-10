<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.DividendEvent.html, scaricata il 2026-11-12 -->

# Class DividendEvent

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 A dividend calendar entry of a stock, as returned by [GetDividendsCalendarAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetDividendsCalendarAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_).
The calendar feed provides only the symbol and the date; use [Dividend](ATAS.Indicators.News.Dividend.md) for the amounts.

Added in ATAS 8.0.15.

```
public sealed class DividendEvent
```

**Inheritance**

 object

 DividendEvent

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

### DividendEvent()

```
public DividendEvent()
```

## Properties

### Date

 Gets the dividend date of the calendar entry: a calendar date (midnight) in UTC.
Its System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

```
public DateTime Date { get; init; }
```

#### Property Value

**DateTime**

### Id

 Gets the stable identifier of the entry, derived from [Symbol](ATAS.Indicators.News.DividendEvent.md#ATAS_Indicators_News_DividendEvent_Symbol) and [Date](ATAS.Indicators.News.DividendEvent.md#ATAS_Indicators_News_DividendEvent_Date).
Use it to deduplicate entries received more than once.

```
public string Id { get; init; }
```

#### Property Value

**string**

### Symbol

 Gets the ticker in the EODHD data-feed format (for example, `AAPL.US`), not the ATAS code/exchange pair.

```
public string Symbol { get; init; }
```

#### Property Value

**string**
