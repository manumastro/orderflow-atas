<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.html, scaricata il 2026-11-12 -->

# Interface IHeatmapTradeTickConsumer

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability: receive live trades in batches through [ProcessTicksAsync(HeatmapTickBatch, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md#ATAS_Indicators_Heatmap_IHeatmapTradeTickConsumer_ProcessTicksAsync_OFT_Rendering_Heatmap_HeatmapTickBatch_System_Threading_CancellationToken_).
Most heatmap indicators implement it.

Added in ATAS 8.0.15.

```
public interface IHeatmapTradeTickConsumer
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

### ProcessTicksAsync(HeatmapTickBatch, CancellationToken)

 Process a batch of live trade ticks. The platform batches incoming
ticks into chunks (size and cadence are platform-controlled) so this
method is invoked at low frequency rather than per tick.

Implementers must complete promptly (target: a few milliseconds for
typical batches). A hung call leaves the indicator unhealthy until
the platform's per-instance timeout elapses.

The supplied [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md) is a zero-allocation
view over a pooled buffer; see the type's documentation for the
lifetime contract — do not capture it or any span / sample reference
derived from it beyond the awaited completion of this call.

Await semantics. If the implementation awaits inside this
method, no other lifecycle call on the same instance can have
executed in the meantime — the supervisor serialises every call on a
single per-instance task. Fields the indicator wrote before the
await are still valid on resume; there is no need to re-validate
state or re-acquire locks against other lifecycle methods. The
pooled [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md) stays valid across the await
for the duration of THIS call, but only this call.

```
ValueTask ProcessTicksAsync(HeatmapTickBatch ticks, CancellationToken cancellationToken)
```

#### Parameters

**`ticks` [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md)**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**
