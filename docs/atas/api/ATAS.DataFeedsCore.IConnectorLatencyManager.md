<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IConnectorLatencyManager.html, scaricata il 2026-11-12 -->

# Interface IConnectorLatencyManager

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Read-only view of the latency statistics of a connector: order round-trip latency, market data delay and the time of the last market data update.

```
public interface IConnectorLatencyManager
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

### LastMarketDataReceptionTimeUtc

 Last market data update time in UTC.

Added in ATAS 8.0.15.

```
DateTime? LastMarketDataReceptionTimeUtc { get; }
```

#### Property Value

**DateTime?**

### MarketDataLatency

 Market data processing delay time.

```
TimeSpan? MarketDataLatency { get; }
```

#### Property Value

**TimeSpan?**

### OrdersLatency

 Orders processing delay time.

```
TimeSpan? OrdersLatency { get; }
```

#### Property Value

**TimeSpan?**

### TimeSinceLastMarketDataReceived

 Time elapsed since the last market data update.

```
[Obsolete("Use LastMarketDataReceptionTimeUtc instead")]
TimeSpan? TimeSinceLastMarketDataReceived { get; }
```

#### Property Value

**TimeSpan?**

## Events

### LastMarketDataReceptionTimeChanged

 Event raised when TimeSinceLastMarketDataReceived value changes.

Added in ATAS 8.0.15.

```
event Action? LastMarketDataReceptionTimeChanged
```

#### Event Type

**Action**

### MarketDataLatencyChanged

 Event raised when MarketDataLatency value changes.

Added in ATAS 8.0.15.

```
event Action? MarketDataLatencyChanged
```

#### Event Type

**Action**

### OrdersLatencyChanged

 Event raised when OrdersLatency value changes.

Added in ATAS 8.0.15.

```
event Action? OrdersLatencyChanged
```

#### Event Type

**Action**
