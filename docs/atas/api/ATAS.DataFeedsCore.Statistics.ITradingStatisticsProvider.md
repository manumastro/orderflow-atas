<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.html, scaricata il 2026-11-12 -->

# Interface ITradingStatisticsProvider

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Statistics](ATAS.DataFeedsCore.Statistics.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Source of the trading statistics shown by the Statistics module: the round trips, trades, orders and metrics
of the user's accounts, filtered by period, accounts, securities and playbooks.

```
public interface ITradingStatisticsProvider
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

## Fields

### NoPlaybookId

 Special ID to filter trades without any playbook assigned.
Include this ID in the Playbooks filter to show trades with no playbooks.

Added in ATAS 8.0.15.

```
public const long NoPlaybookId = -1
```

#### Field Value

**long**

## Properties

### Accounts

 Account ids to include; `null` includes all accounts. Changing it reloads [FilteredStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatistics).

Added in ATAS 8.0.15.

```
IReadOnlySet? Accounts { get; set; }
```

#### Property Value

**IReadOnlySet**

### FilteredStatistics

 Statistics restricted by the filters ([From](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_From), [To](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_To), [Accounts](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_Accounts),
[Securities](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_Securities), [Playbooks](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_Playbooks)), with calculated metrics and equity.
The instance is replaced when a replay connection starts or ends; see [FilteredStatisticsSourceChanged](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatisticsSourceChanged).

Added in ATAS 8.0.15.

```
ITradingStatistics FilteredStatistics { get; }
```

#### Property Value

**[ITradingStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md)**

### From

 Start of the filter period. Changing it reloads [FilteredStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatistics).

Added in ATAS 8.0.15.

```
DateTime From { get; set; }
```

#### Property Value

**DateTime**

### Playbooks

 Playbook ids to include: a round trip is included when it has any of them, and a round trip without playbooks
only when the set contains [NoPlaybookId](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_NoPlaybookId). `null` disables the filter; an empty set excludes every round trip.
Changing it reloads [FilteredStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatistics).

Added in ATAS 8.0.15.

```
IReadOnlySet? Playbooks { get; set; }
```

#### Property Value

**IReadOnlySet**

### RawStatistics

 Statistics of the stored data not restricted by the filters. It is a view of the stored orders, trades, round trips
and notes and may not calculate metrics ([Statistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md#ATAS_DataFeedsCore_Statistics_ITradingStatistics_Statistics) and
[Equity](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md#ATAS_DataFeedsCore_Statistics_ITradingStatistics_Equity) can stay empty). The instance is replaced when a replay connection starts or ends;
see [RawStatisticsSourceChanged](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_RawStatisticsSourceChanged).

Added in ATAS 8.0.15.

```
ITradingStatistics RawStatistics { get; }
```

#### Property Value

**[ITradingStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md)**

### Realtime

 Statistics of the real (non-replay) data.

```
[Obsolete("Use FilteredStatistics instead")]
ITradingStatistics Realtime { get; }
```

#### Property Value

**[ITradingStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md)**

### Replay

 Statistics of the replay data.

```
[Obsolete("Use FilteredStatistics instead")]
ITradingStatistics Replay { get; }
```

#### Property Value

**[ITradingStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md)**

### Securities

 Security ids to include; `null` includes all securities. Changing it reloads [FilteredStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatistics).

Added in ATAS 8.0.15.

```
IReadOnlySet? Securities { get; set; }
```

#### Property Value

**IReadOnlySet**

### To

 End of the filter period. Changing it reloads [FilteredStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatistics).

Added in ATAS 8.0.15.

```
DateTime To { get; set; }
```

#### Property Value

**DateTime**

## Methods

### LoadHistoryAsync(DateTime, DateTime, ICollection?, ICollection?)

 Loads the stored round trips and own trades of a period that do not come from replay, and the orders of the period, into a new statistics object.

```
[Obsolete]
Task LoadHistoryAsync(DateTime from, DateTime to, ICollection? accounts = null, ICollection? securities = null)
```

#### Parameters

**`from` DateTime**

 Start of the period.

**`to` DateTime**

 End of the period.

**`accounts` ICollection**

 Account ids to include, `null` for all.

**`securities` ICollection**

 Security ids to include, `null` for all.

#### Returns

**Task**

 The loaded statistics.

## Events

### FilteredStatisticsSourceChanged

 Raised with the new instance when [FilteredStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_FilteredStatistics) is replaced.

Added in ATAS 8.0.15.

```
event Action? FilteredStatisticsSourceChanged
```

#### Event Type

**Action**

### RawStatisticsSourceChanged

 Raised with the new instance when [RawStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md#ATAS_DataFeedsCore_Statistics_ITradingStatisticsProvider_RawStatistics) is replaced.

Added in ATAS 8.0.15.

```
event Action? RawStatisticsSourceChanged
```

#### Event Type

**Action**

### StatisticsRebuilt

 Raised after the statistics were rebuilt from the trade history or the statistics database was cleared.

Added in ATAS 8.0.15.

```
event Action? StatisticsRebuilt
```

#### Event Type

**Action**
