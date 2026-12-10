<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.ITradingStatistics.html, scaricata il 2026-11-12 -->

# Interface ITradingStatistics

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Statistics](ATAS.DataFeedsCore.Statistics.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Trading data of a statistics source: orders, own trades, matched round trips, daily notes,
the equity curve and the calculated statistics parameters.

```
public interface ITradingStatistics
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

### DailyNotes

 Daily journal notes of the source.

Added in ATAS 8.0.15.

```
IMutableEnumerable DailyNotes { get; }
```

#### Property Value

**[IMutableEnumerable](Utils.Common.Collections.IMutableEnumerable-1.md)**

### Equity

 Equity curve: one point per completed round trip, see [EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md).
Empty in sources that do not calculate metrics.

```
IMutableEnumerable Equity { get; }
```

#### Property Value

**[IMutableEnumerable](Utils.Common.Collections.IMutableEnumerable-1.md)**

### HistoryMyTrades

 Round trips matched from the own trades: an opening and a closing part with their prices, times, PnL and commission.

```
IMutableEnumerable HistoryMyTrades { get; }
```

#### Property Value

**[IMutableEnumerable](Utils.Common.Collections.IMutableEnumerable-1.md)**

### MyTrades

 Own trades (fills) of the source.

```
IMutableEnumerable MyTrades { get; }
```

#### Property Value

**[IMutableEnumerable](Utils.Common.Collections.IMutableEnumerable-1.md)**

### Orders

 Orders of the source.

```
IMutableEnumerable Orders { get; }
```

#### Property Value

**[IMutableEnumerable](Utils.Common.Collections.IMutableEnumerable-1.md)**

### Statistics

 Statistics parameter groups, each with the total, long and short values of one metric.
Empty in sources that do not calculate metrics.

```
IMutableEnumerable Statistics { get; }
```

#### Property Value

**[IMutableEnumerable](Utils.Common.Collections.IMutableEnumerable-1.md)**
