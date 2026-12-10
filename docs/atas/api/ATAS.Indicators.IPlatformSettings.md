<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IPlatformSettings.html, scaricata il 2026-11-12 -->

# Interface IPlatformSettings

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for accessing platform settings.

```
public interface IPlatformSettings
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

### DataPath

 Gets the data path to the folder where the platform stores all the settings. It could be used for saving some service information by the indicator.

```
[Obsolete("Direct access to the platform data path is deprecated. Use IIndicatorStorage instead.", false)]
string DataPath { get; }
```

#### Property Value

**string**

### ValueAreaPercent

 Gets the value representing the percentage of the value area, which is specified in the global settings of the platform.

```
int ValueAreaPercent { get; }
```

#### Property Value

**int**

### ValueAreaStep

 Gets the value area step size at each iteration

```
int ValueAreaStep { get; }
```

#### Property Value

**int**

### ValueAreaUpdateDelayMs

 Gets value area update frequency to reduce CPU usage on frequent candle update. In milliseconds. 0 means no cache and each update will force ValueArea recalculation.

```
int ValueAreaUpdateDelayMs { get; }
```

#### Property Value

**int**

### Version

 Gets the current version of platform.

```
Version Version { get; }
```

#### Property Value

**Version**
