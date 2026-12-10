<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IMarketDepthHistoryProvider.html, scaricata il 2026-11-12 -->

# Interface IMarketDepthHistoryProvider

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Optional connector capability: historical order book (market depth) data, e.g. the dxFeed
ORCS service. Consumers (the heatmap) probe for this interface on the instrument's
connectors and backfill the book history when supported.

Added in ATAS 8.0.15.

```
public interface IMarketDepthHistoryProvider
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

## Properties

### MarketDepthHistoryRetention

 How far back the service serves history; requests older than this return nothing.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
TimeSpan MarketDepthHistoryRetention { get; }
```

#### Property Value

**TimeSpan**

## Methods

### GetMarketDepthHistoryAsync(Security, DateTime, DateTime, int, CancellationToken)

 Chronologically ordered historical book level updates for [`fromUtc`,
`toUtc`); empty when the service has no data for the range.

Not in ATAS 8.0.15 yet: available from the next version.

```
Task> GetMarketDepthHistoryAsync(Security security, DateTime fromUtc, DateTime toUtc, int granularitySeconds = 1, CancellationToken cancellation = default)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security whose book history is requested.

**`fromUtc` DateTime**

 Start of the range (UTC, inclusive).

**`toUtc` DateTime**

 End of the range (UTC, exclusive).

**`granularitySeconds` int**

 Aggregation step of the returned levels. 1 second is the finest dxFeed ORCS serves; unsupported
values make the service return an empty list rather than an error, so callers must only pass
steps the provider documents.

**`cancellation` CancellationToken**

 Cancels the request.

#### Returns

**Task>**

### GetMarketDepthHistoryQuotesAsync(Security, DateTime, DateTime, int, CancellationToken)

 Chronologically ordered historical best bid/ask for the same range and step as
[GetMarketDepthHistoryAsync(Security, DateTime, DateTime, int, CancellationToken)](ATAS.DataFeedsCore.IMarketDepthHistoryProvider.md#ATAS_DataFeedsCore_IMarketDepthHistoryProvider_GetMarketDepthHistoryAsync_ATAS_DataFeedsCore_Security_System_DateTime_System_DateTime_System_Int32_System_Threading_CancellationToken_); empty when the provider serves no quote history.
Consumers use it to keep a replayed book consistent with the real top of book.

Not in ATAS 8.0.15 yet: available from the next version.

```
Task> GetMarketDepthHistoryQuotesAsync(Security security, DateTime fromUtc, DateTime toUtc, int granularitySeconds = 1, CancellationToken cancellation = default)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

**`fromUtc` DateTime**

**`toUtc` DateTime**

**`granularitySeconds` int**

**`cancellation` CancellationToken**

#### Returns

**Task>**

### IsMarketDepthHistorySupported(Security)

 Whether historical order book data may be available for the security.

```
bool IsMarketDepthHistorySupported(Security security)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

#### Returns

**bool**
