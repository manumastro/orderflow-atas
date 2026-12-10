<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.MarketDepthSnapshotRequest.html, scaricata il 2026-11-12 -->

# Class MarketDepthSnapshotRequest

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a request to retrieve a snapshot of the market depth for a specified time range

```
public class MarketDepthSnapshotRequest
```

**Inheritance**

 object

 MarketDepthSnapshotRequest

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

### MarketDepthSnapshotRequest()

```
public MarketDepthSnapshotRequest()
```

## Properties

### From

 Time for data to start from

```
public required DateTime From { get; init; }
```

#### Property Value

**DateTime**

### Period

 Period for which the data is to be retrieved

```
public required TimeSpan Period { get; init; }
```

#### Property Value

**TimeSpan**

### RequestId

 Unique identifier of the request

```
public int RequestId { get; }
```

#### Property Value

**int**

### To

 End time of the requested data

```
public required DateTime To { get; init; }
```

#### Property Value

**DateTime**
