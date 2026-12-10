<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.html, scaricata il 2026-11-12 -->

# Class SubscriptionStatisticsSnapshot

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Immutable set of [SubscriptionStatistics](ATAS.DataFeedsCore.SubscriptionStatistics.md) values taken at a single moment.
Current values describe the state right now, maximum values and request counters describe
the period since the last [Reset()](ATAS.DataFeedsCore.SubscriptionStatistics.md#ATAS_DataFeedsCore_SubscriptionStatistics_Reset). The state is kept per
[SecType](ATAS.DataFeedsCore.SecType.md): [CurrentOf(SecType)](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md#ATAS_DataFeedsCore_SubscriptionStatisticsSnapshot_CurrentOf_ATAS_DataFeedsCore_SecType_) and [MaxOf(SecType)](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md#ATAS_DataFeedsCore_SubscriptionStatisticsSnapshot_MaxOf_ATAS_DataFeedsCore_SecType_).

Added in ATAS 8.0.15.

```
public sealed class SubscriptionStatisticsSnapshot
```

**Inheritance**

 object

 SubscriptionStatisticsSnapshot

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

### OptionSubscribeRequests

 The part of [SubscribeRequests](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md#ATAS_DataFeedsCore_SubscriptionStatisticsSnapshot_SubscribeRequests) for securities of type [Option](ATAS.DataFeedsCore.SecType.md#ATAS_DataFeedsCore_SecType_Option).

```
public long OptionSubscribeRequests { get; }
```

#### Property Value

**long**

### OptionUnsubscribeRequests

 The part of [UnsubscribeRequests](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md#ATAS_DataFeedsCore_SubscriptionStatisticsSnapshot_UnsubscribeRequests) for securities of type [Option](ATAS.DataFeedsCore.SecType.md#ATAS_DataFeedsCore_SecType_Option).

```
public long OptionUnsubscribeRequests { get; }
```

#### Property Value

**long**

### RejectedOptionLookups

 Option series and chain lookups refused the same way.

```
public long RejectedOptionLookups { get; }
```

#### Property Value

**long**

### RejectedOptionSubscribeRequests

 Option subscribe requests the connector refused because they came past the budgeted options
API and its own allowance for them was spent ([OptionRequestGuard](ATAS.DataFeedsCore.OptionRequestGuard.md)). Nothing
reached the broker for them.

```
public long RejectedOptionSubscribeRequests { get; }
```

#### Property Value

**long**

### SubscribeRequests

 Subscribe requests sent to the broker since the last reset, one per security (a batch request counts each security); option requests included.

```
public long SubscribeRequests { get; }
```

#### Property Value

**long**

### UnsubscribeRequests

 Unsubscribe requests sent to the broker since the last reset, one per security (a batch request counts each security); option requests included.

```
public long UnsubscribeRequests { get; }
```

#### Property Value

**long**

## Methods

### CurrentOf(SecType)

 Instruments of the type subscribed at the moment of the snapshot.

```
public int CurrentOf(SecType type)
```

#### Parameters

**`type` [SecType](ATAS.DataFeedsCore.SecType.md)**

#### Returns

**int**

### MaxOf(SecType)

 Most instruments of the type subscribed at once since the last reset.

```
public int MaxOf(SecType type)
```

#### Parameters

**`type` [SecType](ATAS.DataFeedsCore.SecType.md)**

#### Returns

**int**
