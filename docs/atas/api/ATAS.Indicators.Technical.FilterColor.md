<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.FilterColor.html, scaricata il 2026-11-12 -->

# Class FilterColor

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
public class FilterColor
```

**Inheritance**

 object

 FilterColor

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

### FilterColor()

```
public FilterColor()
```

## Properties

### Color

```
public Color Color { get; set; }
```

#### Property Value

**Color**

### Value

```
[Browsable(false)]
public decimal Value { get; set; }
```

#### Property Value

**decimal**

### ValueMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? ValueMoney { get; set; }
```

#### Property Value

**string**

### Volume

```
[Display(ResourceType = typeof(Strings), Name = "Value")]
public VolumeFilter Volume { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

## Methods

### OnPropertyChanged(string)

 Added in ATAS 8.0.15.

```
protected virtual void OnPropertyChanged(string propertyName = null)
```

#### Parameters

**`propertyName` string**

## Events

### PropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
