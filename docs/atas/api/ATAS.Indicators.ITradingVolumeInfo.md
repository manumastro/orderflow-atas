<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ITradingVolumeInfo.html, scaricata il 2026-11-12 -->

# Interface ITradingVolumeInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for providing information about the volume selector.

```
public interface ITradingVolumeInfo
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

### ActualVolume

 Actual selected volume

```
decimal ActualVolume { get; }
```

#### Property Value

**decimal**

### Currency

 Selected currency (mode) of trading volume

```
string Currency { get; }
```

#### Property Value

**string**

### CurrentVolumeItem

 Selected volume template

```
IVolumeSelectorItem? CurrentVolumeItem { get; }
```

#### Property Value

**[IVolumeSelectorItem](ATAS.Indicators.IVolumeSelectorItem.md)**

### IsCustomVolumeSelected

 Shows whether custom volume is entered or volume template is selected

```
bool IsCustomVolumeSelected { get; }
```

#### Property Value

**bool**

### VolumeFormat

 Get format volume for display

```
string VolumeFormat { get; }
```

#### Property Value

**string**

### VolumeItems

 Collection of volume templates

```
IVolumeSelectorItem[]? VolumeItems { get; }
```

#### Property Value

**[IVolumeSelectorItem](ATAS.Indicators.IVolumeSelectorItem.md)[]**

## Methods

### SetCurrentVolumeItem(IVolumeSelectorItem?)

 Method that allows to set particular volume template as selected

```
void SetCurrentVolumeItem(IVolumeSelectorItem? settings)
```

#### Parameters

**`settings` [IVolumeSelectorItem](ATAS.Indicators.IVolumeSelectorItem.md)**

## Events

### TradingVolumeInfoChanged

 Event is raised when volume settings changed.

```
event Action TradingVolumeInfoChanged
```

#### Event Type

**Action**
