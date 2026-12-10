<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.Dividend.html, scaricata il 2026-11-12 -->

# Class Dividend

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 A historical dividend payment of a stock, as returned by [GetDividendsAsync(string, string, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetDividendsAsync_System_String_System_String_System_DateTime_System_Threading_CancellationToken_).
Unlike [DividendEvent](ATAS.Indicators.News.DividendEvent.md) (the dividend calendar), it carries the paid amount and the related dates.
All dates are calendar dates (midnight) in UTC; their System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

Added in ATAS 8.0.15.

```
public sealed class Dividend
```

**Inheritance**

 object

 Dividend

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

### Dividend()

```
public Dividend()
```

## Properties

### Currency

 Gets the currency code of the dividend amounts (for example, `USD`), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not provided.

```
public string? Currency { get; init; }
```

#### Property Value

**string**

### Date

 Gets the ex-dividend date (UTC, date only).

```
public DateTime Date { get; init; }
```

#### Property Value

**DateTime**

### DeclarationDate

 Gets the date the dividend was declared (UTC, date only), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the data feed does not provide it.
The extended dates are usually available for major US stocks only.

```
public DateTime? DeclarationDate { get; init; }
```

#### Property Value

**DateTime?**

### Id

 Gets the stable identifier of the record, derived from [Symbol](ATAS.Indicators.News.Dividend.md#ATAS_Indicators_News_Dividend_Symbol) and [Date](ATAS.Indicators.News.Dividend.md#ATAS_Indicators_News_Dividend_Date).
Use it to deduplicate records received more than once.

```
public string Id { get; init; }
```

#### Property Value

**string**

### PaymentDate

 Gets the payment date (UTC, date only), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the data feed does not provide it.

```
public DateTime? PaymentDate { get; init; }
```

#### Property Value

**DateTime?**

### Period

 Gets the payment frequency as text supplied by the data feed (for example, `Quarterly`), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when unknown.

```
public string? Period { get; init; }
```

#### Property Value

**string**

### RecordDate

 Gets the record date (UTC, date only), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the data feed does not provide it.

```
public DateTime? RecordDate { get; init; }
```

#### Property Value

**DateTime?**

### Symbol

 Gets the ticker in the EODHD data-feed format (for example, `AAPL.US`), not the ATAS code/exchange pair.

```
public string Symbol { get; init; }
```

#### Property Value

**string**

### UnadjustedValue

 Gets the dividend amount per share before the data feed's adjustment, in [Currency](ATAS.Indicators.News.Dividend.md#ATAS_Indicators_News_Dividend_Currency), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not provided.

```
public double? UnadjustedValue { get; init; }
```

#### Property Value

**double?**

### Value

 Gets the dividend amount per share as adjusted by the data feed, in [Currency](ATAS.Indicators.News.Dividend.md#ATAS_Indicators_News_Dividend_Currency), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not provided.

```
public double? Value { get; init; }
```

#### Property Value

**double?**
