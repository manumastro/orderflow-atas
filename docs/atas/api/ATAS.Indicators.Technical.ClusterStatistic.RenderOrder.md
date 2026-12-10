<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.ClusterStatistic.RenderOrder.html, scaricata il 2026-11-12 -->

# Class ClusterStatistic.RenderOrder

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
public class ClusterStatistic.RenderOrder : Dictionary
```

**Inheritance**

 object

 Dictionary<[ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[DataType](ATAS.Indicators.Technical.ClusterStatistic.DataType.md), [ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[RenderInfo](ATAS.Indicators.Technical.ClusterStatistic.RenderInfo.md)>

 ClusterStatistic.RenderOrder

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

### RenderOrder()

```
public RenderOrder()
```

## Fields

### AvailableStrings

```
public readonly ClusterStatistic.SortedRows AvailableStrings
```

#### Field Value

**[ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[SortedRows](ATAS.Indicators.Technical.ClusterStatistic.SortedRows.md)**

### OnChanged

 Added in ATAS 8.0.15.

```
public Action OnChanged
```

#### Field Value

**Action**

## Methods

### SetEnabled(DataType, bool)

```
public void SetEnabled(ClusterStatistic.DataType type, bool enabled)
```

#### Parameters

**`type` [ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[DataType](ATAS.Indicators.Technical.ClusterStatistic.DataType.md)**

**`enabled` bool**

### UpdateOrder(DataType, DataType)

```
public void UpdateOrder(ClusterStatistic.DataType from, ClusterStatistic.DataType to)
```

#### Parameters

**`from` [ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[DataType](ATAS.Indicators.Technical.ClusterStatistic.DataType.md)**

**`to` [ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[DataType](ATAS.Indicators.Technical.ClusterStatistic.DataType.md)**
