<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.CustomClass.html, scaricata il 2026-11-12 -->

# Class CustomClass

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
public class CustomClass
```

**Inheritance**

 object

 CustomClass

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

### CustomClass()

```
public CustomClass()
```

## Properties

### ColorProperty

```
[Display(Name = "Color property")]
public Color ColorProperty { get; set; }
```

#### Property Value

**Color**

### EnumProperty

```
[Display(Name = "Enum property")]
public PictureChoiceSample EnumProperty { get; set; }
```

#### Property Value

**[PictureChoiceSample](ATAS.Indicators.Technical.PictureChoiceSample.md)**

### Font

```
[Display(Name = "Font property")]
public FontSetting Font { get; set; }
```

#### Property Value

**[FontSetting](OFT.Rendering.Settings.FontSetting.md)**

### Keys

```
[Display(Name = "Hotkey property")]
public Key[] Keys { get; set; }
```

#### Property Value

**Key[]**

### Number

```
[Display(Name = "Number property")]
public decimal Number { get; set; }
```

#### Property Value

**decimal**

### Str

```
[Display(Name = "String property")]
public string Str { get; set; }
```

#### Property Value

**string**
