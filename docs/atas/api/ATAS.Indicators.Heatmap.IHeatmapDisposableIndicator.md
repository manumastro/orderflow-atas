<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapDisposableIndicator.html, scaricata il 2026-11-12 -->

# Interface IHeatmapDisposableIndicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability: receive a deterministic disposal signal. The
supervisor invokes [DisposeAsync(CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapDisposableIndicator.md#ATAS_Indicators_Heatmap_IHeatmapDisposableIndicator_DisposeAsync_System_Threading_CancellationToken_) on the instance's own
consumer task — serialised against any other in-flight call, observing
the per-call timeout — when the instance is removed via
`HeatmapIndicatorsController.RemoveInstanceAsync` or when the
controller itself is disposed.

Added in ATAS 8.0.15.

```
public interface IHeatmapDisposableIndicator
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

### DisposeAsync(CancellationToken)

 Releases the resources held by the indicator. Called on the instance's own task after the calls already
queued, as the last call the instance receives, when the instance is removed from the heatmap or the heatmap's
indicator host is disposed. It is not called for an instance that has already failed.

```
ValueTask DisposeAsync(CancellationToken cancellationToken)
```

#### Parameters

**`cancellationToken` CancellationToken**

 Cancelled when the per-call timeout expires.

#### Returns

**ValueTask**

 A task that completes when the resources have been released.
