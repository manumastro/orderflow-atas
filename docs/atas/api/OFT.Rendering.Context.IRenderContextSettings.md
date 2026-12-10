<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Context.IRenderContextSettings.html, scaricata il 2026-11-12 -->

# Interface IRenderContextSettings

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Context](OFT.Rendering.Context.md)

**Assembly**
OFT.Rendering.dll

 Represents the settings of a render context.

```
public interface IRenderContextSettings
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

## Properties

### EngineName

 Gets the name of the rendering engine.

```
string EngineName { get; }
```

#### Property Value

**string**

### IsGPUAccelerated

 Gets a value indicating whether GPU acceleration is supported.

```
bool IsGPUAccelerated { get; }
```

#### Property Value

**bool**

### IsHardwareHeatmapSupported

 Gets a value indicating whether hardware-accelerated heatmap is supported.

```
bool IsHardwareHeatmapSupported { get; }
```

#### Property Value

**bool**
