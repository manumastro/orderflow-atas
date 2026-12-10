<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IIndicatorContainer.html, scaricata il 2026-11-12 -->

# Interface IIndicatorContainer

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for an indicator container that holds indicator-related information and methods.

```
public interface IIndicatorContainer : IContainer
```

**Inherited Members**

 [IContainer.Region](ATAS.Indicators.IContainer.md#ATAS_Indicators_IContainer_Region)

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

### Maximum

 Gets the maximum value within the indicator container.

```
decimal Maximum { get; }
```

#### Property Value

**decimal**

### Minimum

 Gets the minimum value within the indicator container.

```
decimal Minimum { get; }
```

#### Property Value

**decimal**

### RelativeRegion

 Gets or sets the relative region of the indicator container.

```
Rectangle RelativeRegion { get; set; }
```

#### Property Value

**Rectangle**

## Methods

### GetYByValue(decimal)

 Gets the Y-coordinate value corresponding to the specified decimal value within the indicator container.

```
int GetYByValue(decimal value)
```

#### Parameters

**`value` decimal**

 The decimal value to get the Y-coordinate for.

#### Returns

**int**

 The Y-coordinate value corresponding to the specified decimal value.

## Events

### OnChange

 Event triggered when the indicator container's region changes.

```
event Action OnChange
```

#### Event Type

**Action**
