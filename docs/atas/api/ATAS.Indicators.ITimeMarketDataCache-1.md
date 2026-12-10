<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ITimeMarketDataCache-1.html, scaricata il 2026-11-12 -->

# Interface ITimeMarketDataCache

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Cache that holds recent items based on a specified amount of time.

```
public interface ITimeMarketDataCache
```

#### Type Parameters

**`T`**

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

### CachePeriod

 Returns the time period for which items are returned by [CachedItems](ATAS.Indicators.ITimeMarketDataCache-1.md#ATAS_Indicators_ITimeMarketDataCache_1_CachedItems).

```
TimeSpan CachePeriod { get; }
```

#### Property Value

**TimeSpan**

### CachedItems

 Returns a last items for a period of time specified by [CachePeriod](ATAS.Indicators.ITimeMarketDataCache-1.md#ATAS_Indicators_ITimeMarketDataCache_1_CachePeriod).

```
IEnumerable CachedItems { get; }
```

#### Property Value

**IEnumerable**
