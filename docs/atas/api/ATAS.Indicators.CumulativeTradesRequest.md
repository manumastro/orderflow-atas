<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CumulativeTradesRequest.html, scaricata il 2026-11-12 -->

# Class CumulativeTradesRequest

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a request to retrieve cumulative trade data within a specified time range or for a particular date.

```
public class CumulativeTradesRequest
```

**Inheritance**

 object

 CumulativeTradesRequest

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Remarks

 It mustn't be more than 7 days.

## Constructors

### CumulativeTradesRequest(DateTime)

 Initializes a new instance of the [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md) class for retrieving data for a particular date.

```
public CumulativeTradesRequest(DateTime date)
```

#### Parameters

**`date` DateTime**

 The date for which to retrieve the data.

### CumulativeTradesRequest(DateTime, DateTime, CumulativeTradesMode)

 Initializes a new instance of the [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md) class with the specified time range and filtering mode.

Added in ATAS 8.0.15.

```
public CumulativeTradesRequest(DateTime beginTime, DateTime endTime, CumulativeTradesMode mode)
```

#### Parameters

**`beginTime` DateTime**

 The start time of the requested data.

**`endTime` DateTime**

 The end time of the requested data.

**`mode` [CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)**

 The mode used to filter cumulative trades by their aggregated volume.

#### Exceptions

**ArgumentException**

 Thrown when `mode` is [FilterLimited](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_FilterLimited),
because that mode requires explicit min and max volume values.

### CumulativeTradesRequest(DateTime, DateTime, CumulativeTradesMode, int, int)

 Initializes a new instance of the [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md) class with an explicit mode and volume filter.

Added in ATAS 8.0.15.

```
public CumulativeTradesRequest(DateTime beginTime, DateTime endTime, CumulativeTradesMode mode, int minVolume, int maxVolume)
```

#### Parameters

**`beginTime` DateTime**

 The start time of the requested data.

**`endTime` DateTime**

 The end time of the requested data.

**`mode` [CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)**

 The mode used to filter cumulative trades by their aggregated volume.

**`minVolume` int**

 The minimum cumulative volume filter (used by [Filter](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_Filter) and [FilterLimited](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_FilterLimited)).

**`maxVolume` int**

 The maximum cumulative volume filter (used by [Filter](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_Filter) and [FilterLimited](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_FilterLimited)).

#### Remarks

 Use [Filter](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_Filter) to retrieve all trades in the range that match the volume filter without a server-side per-session count cap.
Use [FilterLimited](ATAS.Indicators.CumulativeTradesMode.md#ATAS_Indicators_CumulativeTradesMode_FilterLimited) when a count cap is acceptable (or desired) to bound payload size.

### CumulativeTradesRequest(DateTime, DateTime, int, int)

 Initializes a new instance of the [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md) class with the specified time range and volume filters.

```
public CumulativeTradesRequest(DateTime beginTime, DateTime endTime, int minVolume, int maxVolume)
```

#### Parameters

**`beginTime` DateTime**

 The start time of the requested data.

**`endTime` DateTime**

 The end time of the requested data.

**`minVolume` int**

 The minimum cumulative volume filter for the requested data.

**`maxVolume` int**

 The maximum cumulative volume filter for the requested data.

## Properties

### BeginTime

 Gets the start time of the requested data.

```
public DateTime BeginTime { get; }
```

#### Property Value

**DateTime**

### EndTime

 Gets the end time of the requested data.

```
public DateTime EndTime { get; }
```

#### Property Value

**DateTime**

### GetDataForParticularDate

 Gets or sets a flag indicating whether to get data for a particular date only.

```
public bool GetDataForParticularDate { get; }
```

#### Property Value

**bool**

### MaxVolume

 Gets the maximum cumulative volume filter for the requested data.

```
public decimal MaxVolume { get; }
```

#### Property Value

**decimal**

### MinVolume

 Gets the minimum cumulative volume filter for the requested data.

```
public decimal MinVolume { get; }
```

#### Property Value

**decimal**

### Mode

 Gets the mode used to filter cumulative trades by their aggregated volume.

Added in ATAS 8.0.15.

```
public CumulativeTradesMode Mode { get; }
```

#### Property Value

**[CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)**

### RequestId

 Gets the unique identifier for the request.

```
public int RequestId { get; }
```

#### Property Value

**int**
