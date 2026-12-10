<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboIcebergRecord.html, scaricata il 2026-11-12 -->

# Class MboIcebergRecord

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Current iceberg state for one exchange order.

Added in ATAS 8.0.15.

```
public sealed class MboIcebergRecord
```

**Inheritance**

 object

 MboIcebergRecord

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

### MboIcebergRecord()

```
public MboIcebergRecord()
```

## Properties

### AggressorFilled

 Gets or sets the total volume the order filled as the aggressor.

```
public decimal AggressorFilled { get; set; }
```

#### Property Value

**decimal**

### AggressorTrades

 Gets or sets the fills where the order was the aggressor, in arrival order; capped like [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events).

```
public List AggressorTrades { get; set; }
```

#### Property Value

**List**

### CachedSegments

 Gets the price segments of the order computed by [BuildSegments()](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_BuildSegments); filled by [Prepare()](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Prepare).

```
public (long StartMs, long EndMs, decimal Price)[] CachedSegments { get; }
```

#### Property Value

**(long StartMs, long EndMs, decimal Price)[]**

### DeleteConfirmed

 Gets or sets a value indicating whether the order was deleted within 1 ms after a hidden-volume detection at its
price.

```
public bool DeleteConfirmed { get; set; }
```

#### Property Value

**bool**

### DetectMs

 Gets the detection times of [Detects](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Detects); filled by [Prepare()](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Prepare).

```
public HashSet DetectMs { get; }
```

#### Property Value

**HashSet**

### Detects

 Gets or sets the hidden volume detected per detection time; the key is the time in milliseconds since the Unix
epoch (UTC).

```
public Dictionary Detects { get; set; }
```

#### Property Value

**Dictionary**

### Events

 Gets or sets the order updates in arrival order. Capped: when the list is full the oldest quarter is dropped, while
the running totals stay exact.

```
public List Events { get; set; }
```

#### Property Value

**List**

### Filled

 Gets or sets the total volume filled while the order was resting (passive fills).

```
public decimal Filled { get; set; }
```

#### Property Value

**decimal**

### FirstMs

 Gets or sets the time the order was first seen, in milliseconds since the Unix epoch (UTC).

```
public long FirstMs { get; set; }
```

#### Property Value

**long**

### Hidden

 Gets or sets the total hidden volume detected: fills that exceeded the visible volume consumed in the same
update window.

```
public decimal Hidden { get; set; }
```

#### Property Value

**decimal**

### HiddenEvidence

 Gets or sets the evidence of each hidden-volume detection; capped like [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events).

```
public List HiddenEvidence { get; set; }
```

#### Property Value

**List**

### IsMarketable

 Gets or sets a value indicating whether the order has also traded as the aggressor ([AggressorFilled](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_AggressorFilled) above 0).

```
public bool IsMarketable { get; set; }
```

#### Property Value

**bool**

### LastMs

 Gets or sets the time of the last update or fill of the order, in milliseconds since the Unix epoch (UTC).

```
public long LastMs { get; set; }
```

#### Property Value

**long**

### MaxVisible

 Gets or sets the largest visible volume the order has shown.

```
public decimal MaxVisible { get; set; }
```

#### Property Value

**decimal**

### MultiPrice

 Gets or sets a value indicating whether the order has been seen at more than one price.

```
public bool MultiPrice { get; set; }
```

#### Property Value

**bool**

### NativeRefreshConfirmed

 Gets or sets a value indicating whether a hidden-volume detection was followed within 50 ms by a same-price priority
refresh right after a passive fill, which confirms an exchange-native iceberg.

```
public bool NativeRefreshConfirmed { get; set; }
```

#### Property Value

**bool**

### OrderId

 Gets or sets the exchange order id of the iceberg order.

```
public long OrderId { get; set; }
```

#### Property Value

**long**

### Price

 Gets or sets the first price the order was seen at; see [MultiPrice](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_MultiPrice) and [CachedSegments](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_CachedSegments) for
later price changes.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### PriorityRefreshCount

 Gets or sets the number of queue priority changes without a price change (refreshes of the visible part).

```
public int PriorityRefreshCount { get; set; }
```

#### Property Value

**int**

### RefreshEvidence

 Gets or sets the evidence of each queue priority change of the order; capped like [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events).

```
public List RefreshEvidence { get; set; }
```

#### Property Value

**List**

### Side

 Gets or sets the book side of the order.

```
public MboOrderSide Side { get; set; }
```

#### Property Value

**[MboOrderSide](ATAS.DataFeedsCore.MboOrderSide.md)**

### Status

 Gets or sets the lifecycle state of the iceberg.

```
public MboIcebergStatus Status { get; set; }
```

#### Property Value

**[MboIcebergStatus](ATAS.DataFeedsCore.MboIcebergStatus.md)**

### TotalVolume

 Gets the total traded volume of the order: [Filled](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Filled) plus [AggressorFilled](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_AggressorFilled).

```
public decimal TotalVolume { get; }
```

#### Property Value

**decimal**

### Trades

 Gets or sets the passive fills of the order in arrival order; capped like [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events).

```
public List Trades { get; set; }
```

#### Property Value

**List**

## Methods

### BuildSegments()

 Splits the life of the order into periods of constant price, from [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events); the last period ends at
[LastMs](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_LastMs) or the last event, whichever is later.

```
public (long StartMs, long EndMs, decimal Price)[] BuildSegments()
```

#### Returns

**(long StartMs, long EndMs, decimal Price)[]**

 The segments in time order; a single segment from [FirstMs](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_FirstMs) to [LastMs](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_LastMs) at
[Price](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Price) when [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events) is empty.

### Prepare()

 Refreshes [DetectMs](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_DetectMs) and [CachedSegments](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_CachedSegments) from the current data. Call after changing
[Detects](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Detects), [Events](ATAS.DataFeedsCore.MboIcebergRecord.md#ATAS_DataFeedsCore_MboIcebergRecord_Events) or the time range; records returned by the analytics are already prepared.

```
public void Prepare()
```
