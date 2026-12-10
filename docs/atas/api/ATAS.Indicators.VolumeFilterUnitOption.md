<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.VolumeFilterUnitOption.html, scaricata il 2026-11-12 -->

# Class VolumeFilterUnitOption

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 An item of the unit list shown by [VolumeFilter](ATAS.Indicators.VolumeFilter.md) editors.

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed class VolumeFilterUnitOption
```

**Inheritance**

 object

 VolumeFilterUnitOption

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

### VolumeFilterUnitOption(string, string)

 Creates an option.

```
public VolumeFilterUnitOption(string key, string displayName)
```

#### Parameters

**`key` string**

**`displayName` string**

## Properties

### DisplayName

 Text shown to the user.

```
public string DisplayName { get; }
```

#### Property Value

**string**

### Key

 Value for [UnitKey](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_UnitKey).

```
public string Key { get; }
```

#### Property Value

**string**

## Methods

### ToString()

 Returns the name of the unit shown in the editor.

```
public override string ToString()
```

#### Returns

**string**

 The display name.
