<!-- Fonte: https://docs.atas.net/api/Utils.Common.UniversalFontFamily.html, scaricata il 2026-11-12 -->

# Class UniversalFontFamily

**Namespace**
Utils.[Common](Utils.Common.md)

**Assembly**
Utils.Common.dll

 The cross-platform replacement of `System.Drawing.FontFamily` used by [UniversalFont](Utils.Common.UniversalFont.md): only the family name,
which is not checked against the installed fonts.

Added in ATAS 8.0.15.

```
public sealed class UniversalFontFamily
```

**Inheritance**

 object

 UniversalFontFamily

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### UniversalFontFamily(string)

 Creates a font family with the given name.

```
public UniversalFontFamily(string name)
```

#### Parameters

**`name` string**

 The name of the font family.

## Properties

### Name

 The name of the font family, for example `Arial`.

```
public string Name { get; }
```

#### Property Value

**string**
