<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboHiddenDetectEvidence.html, scaricata il 2026-11-12 -->

# Class MboHiddenDetectEvidence

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Data behind one hidden-volume detection of an iceberg order.

Added in ATAS 8.0.15.

```
public sealed class MboHiddenDetectEvidence
```

**Inheritance**

 object

 MboHiddenDetectEvidence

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

### MboHiddenDetectEvidence()

```
public MboHiddenDetectEvidence()
```

## Properties

### Hidden

 Gets or sets the detected hidden volume: [SumTrades](ATAS.DataFeedsCore.MboHiddenDetectEvidence.md#ATAS_DataFeedsCore_MboHiddenDetectEvidence_SumTrades) minus the consumed visible volume
([VisibleBefore](ATAS.DataFeedsCore.MboHiddenDetectEvidence.md#ATAS_DataFeedsCore_MboHiddenDetectEvidence_VisibleBefore) + [PositiveDelta](ATAS.DataFeedsCore.MboHiddenDetectEvidence.md#ATAS_DataFeedsCore_MboHiddenDetectEvidence_PositiveDelta) - [VisibleAfter](ATAS.DataFeedsCore.MboHiddenDetectEvidence.md#ATAS_DataFeedsCore_MboHiddenDetectEvidence_VisibleAfter)).

```
public decimal Hidden { get; set; }
```

#### Property Value

**decimal**

### Ms

 Gets or sets the time of the update window the hidden volume was detected in, in milliseconds since the Unix epoch
(UTC).

```
public long Ms { get; set; }
```

#### Property Value

**long**

### OrderKey

 Gets or sets the UTC System.DateTime.Ticks of the window time.

```
public long OrderKey { get; set; }
```

#### Property Value

**long**

### PositiveDelta

 Gets or sets the sum of the visible volume increases within the window.

```
public decimal PositiveDelta { get; set; }
```

#### Property Value

**decimal**

### Price

 Gets or sets the order price at the detection.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### SumTrades

 Gets or sets the passive fill volume within the window.

```
public decimal SumTrades { get; set; }
```

#### Property Value

**decimal**

### VisibleAfter

 Gets or sets the visible order volume after the window.

```
public decimal VisibleAfter { get; set; }
```

#### Property Value

**decimal**

### VisibleBefore

 Gets or sets the visible order volume at the start of the window.

```
public decimal VisibleBefore { get; set; }
```

#### Property Value

**decimal**
