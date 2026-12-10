<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.EconomicEvent.html, scaricata il 2026-11-12 -->

# Class EconomicEvent

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 A macroeconomic release (past or scheduled), as returned by [GetEconomicEventsAsync(string?, string?, EconomicEventComparison?, DateTime, CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetEconomicEventsAsync_System_String_System_String_System_Nullable_ATAS_Indicators_News_EconomicEventComparison__System_DateTime_System_Threading_CancellationToken_)
and delivered by [EconomicEventsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_EconomicEventsReceived). A scheduled release has no
[Actual](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Actual) value yet; when the figures are published the event is delivered again with the same [Id](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Id).
Numeric values are passed through from the EODHD economic events feed in the units the indicator is published in.

Added in ATAS 8.0.15.

```
public sealed class EconomicEvent
```

**Inheritance**

 object

 EconomicEvent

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

### EconomicEvent()

```
public EconomicEvent()
```

## Properties

### Actual

 Gets the published value, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) while the release has not happened yet.

```
public double? Actual { get; init; }
```

#### Property Value

**double?**

### Change

 Gets the change of the value as supplied by the data feed, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? Change { get; init; }
```

#### Property Value

**double?**

### ChangePercentage

 Gets the change of the value in percent as supplied by the data feed, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? ChangePercentage { get; init; }
```

#### Property Value

**double?**

### Comparison

 Gets the comparison basis of the value: `mom` (month over month), `qoq` (quarter over quarter)
or `yoy` (year over year); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not applicable.
The values correspond to [ToWire(EconomicEventComparison)](ATAS.Indicators.News.EconomicEventComparisonExtensions.md#ATAS_Indicators_News_EconomicEventComparisonExtensions_ToWire_ATAS_Indicators_News_EconomicEventComparison_).

```
public string? Comparison { get; init; }
```

#### Property Value

**string**

### Country

 Gets the ISO 3166-1 alpha-2 code of the country the release refers to (for example, `US`).

```
public string Country { get; init; }
```

#### Property Value

**string**

### Date

 Gets the scheduled release date and time in UTC. Its System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

```
public DateTime Date { get; init; }
```

#### Property Value

**DateTime**

### Estimate

 Gets the forecast value, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? Estimate { get; init; }
```

#### Property Value

**double?**

### Id

 Gets the stable identifier of the event, derived from the release day, [Country](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Country), [Type](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Type),
[Period](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Period) and [Comparison](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Comparison). Updates of the figures and rescheduling within the same day keep the identifier.

```
public string Id { get; init; }
```

#### Property Value

**string**

### Importance

 Gets the expected market impact of the event, assigned by the ATAS news server from the country and indicator type.
Delivered events never carry [Skip](ATAS.Indicators.News.EconomicEventImportance.md#ATAS_Indicators_News_EconomicEventImportance_Skip).

```
public EconomicEventImportance Importance { get; init; }
```

#### Property Value

**[EconomicEventImportance](ATAS.Indicators.News.EconomicEventImportance.md)**

### Period

 Gets the reference period of the release as text (for example, `Q4` or `Jan`), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not applicable.

```
public string? Period { get; init; }
```

#### Property Value

**string**

### Previous

 Gets the value of the previous release, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not available.

```
public double? Previous { get; init; }
```

#### Property Value

**double?**

### Type

 Gets the name of the economic indicator as supplied by the data feed (for example, `GDP Growth Rate`).

```
public string Type { get; init; }
```

#### Property Value

**string**
