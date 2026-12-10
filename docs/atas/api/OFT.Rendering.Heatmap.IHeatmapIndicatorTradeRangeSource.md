<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.IHeatmapIndicatorTradeRangeSource.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicatorTradeRangeSource

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 A source of historical trades for indicator warm-up. The source of the platform heatmap returns, ordered by time,
the trades already loaded locally for the instrument within the requested range; it does not load history from the
server.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicatorTradeRangeSource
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

### GetTradeTicksAsync(HeatmapIndicatorWarmupRequest, CancellationToken)

 Return the warm-up tick range for `request`. The
returned [HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md) backs onto a buffer the source
owns: indicators may iterate it during the warm-up call but MUST NOT
capture the batch beyond the call's completion. Implementations that
build a fresh array per call may simply wrap it
(`new HeatmapTickBatch(arr.AsMemory())`); pooled implementations
must return their buffers after the consuming call drains.

```
ValueTask GetTradeTicksAsync(HeatmapIndicatorWarmupRequest request, CancellationToken cancellationToken)
```

#### Parameters

**`request` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**
