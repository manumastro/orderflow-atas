<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapMboConsumer.html, scaricata il 2026-11-12 -->

# Interface IHeatmapMboConsumer

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability for indicators that aggregate Market-By-Order
analytics. The platform supplies one shared raw snapshot to every active
consumer; each instance applies its own settings and publishes its own
visual payload.

Added in ATAS 8.0.15.

```
public interface IHeatmapMboConsumer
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

## Methods

### ProcessMboAsync(HeatmapMboDataSnapshot, CancellationToken)

 Processes the latest MBO snapshot. The platform publishes a new snapshot when the annotated trades,
the icebergs or the data status change, and calls this method on the instance's own task, serialised with the
other callbacks. Delivery is latest-wins: if several snapshots arrive while the instance is busy, only the most
recent one is delivered, so use the version properties of the snapshot to detect what changed.

Not called when MBO data is restricted for the indicator by the tariff. Check
[Status](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Status) before using the data, and do not modify the snapshot: it is
shared by all consumers.

```
ValueTask ProcessMboAsync(HeatmapMboDataSnapshot snapshot, CancellationToken cancellationToken)
```

#### Parameters

**`snapshot` [HeatmapMboDataSnapshot](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md)**

 The immutable snapshot shared by all MBO consumers.

**`cancellationToken` CancellationToken**

 Cancelled when the per-call timeout expires or the instance is shut down.

#### Returns

**ValueTask**

 A task that completes when the snapshot has been processed.
