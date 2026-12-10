<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IMboAnalyticsDataProvider.html, scaricata il 2026-11-12 -->

# Interface IMboAnalyticsDataProvider

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Optional online-provider capability for MBO-derived analytics.

Added in ATAS 8.0.15.

```
public interface IMboAnalyticsDataProvider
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

### MboAnalyticsDataStatus

 Gets a snapshot of the state of the Market-By-Order data reaching the analytics;
[NotStarted](ATAS.DataFeedsCore.MboAnalyticsDataStatus.md#ATAS_DataFeedsCore_MboAnalyticsDataStatus_NotStarted) when nothing has been started.

```
MboAnalyticsDataStatus MboAnalyticsDataStatus { get; }
```

#### Property Value

**[MboAnalyticsDataStatus](ATAS.DataFeedsCore.MboAnalyticsDataStatus.md)**

### MboAnalyticsDiagnostics

 Gets a human-readable description of the analytics state (local history settings, counters) for logs and
troubleshooting. The format is not stable and must not be parsed.

```
string MboAnalyticsDiagnostics { get; }
```

#### Property Value

**string**

## Methods

### GetMboAnnotatedTrades(DateTime, DateTime)

 Returns the annotated fills whose [Time](ATAS.DataFeedsCore.MboAnnotatedTrade.md#ATAS_DataFeedsCore_MboAnnotatedTrade_Time) lies within the inclusive range, from
memory and the local history, ordered by [EventTicks](ATAS.DataFeedsCore.MboAnnotatedTrade.md#ATAS_DataFeedsCore_MboAnnotatedTrade_EventTicks) and
[Sequence](ATAS.DataFeedsCore.MboAnnotatedTrade.md#ATAS_DataFeedsCore_MboAnnotatedTrade_Sequence).

```
IReadOnlyList GetMboAnnotatedTrades(DateTime from, DateTime to)
```

#### Parameters

**`from` DateTime**

 Start of the range (UTC), inclusive.

**`to` DateTime**

 End of the range (UTC), inclusive.

#### Returns

**IReadOnlyList**

 The matching fills; an empty list when there are none or MBO data is not available.

### GetMboIcebergs(DateTime, DateTime)

 Returns the icebergs whose lifetime ([FirstMs](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_FirstMs) to
[LastMs](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_LastMs)) overlaps the range, one record per order, from memory and the local history.

```
IReadOnlyList GetMboIcebergs(DateTime from, DateTime to)
```

#### Parameters

**`from` DateTime**

 Start of the range (UTC), inclusive.

**`to` DateTime**

 End of the range (UTC), inclusive.

#### Returns

**IReadOnlyList**

 The matching icebergs; an empty list when there are none or MBO data is not available.

### GetMboOrderEvents(DateTime, DateTime)

 Returns the normalized order book updates whose [Time](ATAS.DataFeedsCore.MboOrderEvent.md#ATAS_DataFeedsCore_MboOrderEvent_Time) lies within the inclusive range,
from memory and the local history.

```
IReadOnlyList GetMboOrderEvents(DateTime from, DateTime to)
```

#### Parameters

**`from` DateTime**

 Start of the range (UTC), inclusive.

**`to` DateTime**

 End of the range (UTC), inclusive.

#### Returns

**IReadOnlyList**

 The matching updates; an empty list when there are none or MBO data is not available.

### GetMboStopTrades(DateTime, DateTime)

 Returns the annotated fills classified as [Stop](ATAS.DataFeedsCore.MboTradeKind.md#ATAS_DataFeedsCore_MboTradeKind_Stop) within the inclusive range; ordered as
[GetMboAnnotatedTrades(DateTime, DateTime)](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md#ATAS_DataFeedsCore_IMboAnalyticsDataProvider_GetMboAnnotatedTrades_System_DateTime_System_DateTime_).

```
IReadOnlyList GetMboStopTrades(DateTime from, DateTime to)
```

#### Parameters

**`from` DateTime**

 Start of the range (UTC), inclusive.

**`to` DateTime**

 End of the range (UTC), inclusive.

#### Returns

**IReadOnlyList**

 The matching fills; an empty list when there are none or MBO data is not available.

### GetMboSweepTrades(DateTime, DateTime)

 Returns the annotated fills with [IsSweep](ATAS.DataFeedsCore.MboAnnotatedTrade.md#ATAS_DataFeedsCore_MboAnnotatedTrade_IsSweep) set within the inclusive range; ordered as
[GetMboAnnotatedTrades(DateTime, DateTime)](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md#ATAS_DataFeedsCore_IMboAnalyticsDataProvider_GetMboAnnotatedTrades_System_DateTime_System_DateTime_).

```
IReadOnlyList GetMboSweepTrades(DateTime from, DateTime to)
```

#### Parameters

**`from` DateTime**

 Start of the range (UTC), inclusive.

**`to` DateTime**

 End of the range (UTC), inclusive.

#### Returns

**IReadOnlyList**

 The matching fills; an empty list when there are none or MBO data is not available.

### SubscribeMboAnalyticsData()

 Starts the MBO analytics of the instrument for this consumer. Subscriptions are reference-counted: call
[UnsubscribeMboAnalyticsData()](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md#ATAS_DataFeedsCore_IMboAnalyticsDataProvider_UnsubscribeMboAnalyticsData) once for every call of this method.

```
Task SubscribeMboAnalyticsData()
```

#### Returns

**Task**

 A task that completes when the analytics have been started.

### UnsubscribeMboAnalyticsData()

 Releases a subscription taken by [SubscribeMboAnalyticsData()](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md#ATAS_DataFeedsCore_IMboAnalyticsDataProvider_SubscribeMboAnalyticsData); the MBO stream stops when the last
subscription is released. Extra calls are ignored.

```
void UnsubscribeMboAnalyticsData()
```

## Events

### MboAnnotatedTradesEmitted

 Occurs when a matching event is complete; the argument holds the annotated fills of that event in arrival order.
Raised on a background thread while the analytics are subscribed (see [SubscribeMboAnalyticsData()](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md#ATAS_DataFeedsCore_IMboAnalyticsDataProvider_SubscribeMboAnalyticsData)).

```
event Action>? MboAnnotatedTradesEmitted
```

#### Event Type

**Action>**

### MboIcebergsChanged

 Occurs when icebergs are detected, updated or finalized; the argument holds the latest state of each changed
iceberg (one record per order). Raised on a background thread while the analytics are subscribed.

```
event Action>? MboIcebergsChanged
```

#### Event Type

**Action>**
