<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Playbook.html, scaricata il 2026-11-12 -->

# Class Playbook

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Playbook of the trading journal: a named trading setup that own trades can be tagged with.

```
 Added in ATAS 8.0.15.

```

```
public class Playbook
```

**Inheritance**

 object

 Playbook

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

### Playbook()

```
public Playbook()
```

## Properties

### Color

 Color of the playbook card as a packed color value; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public long? Color { get; set; }
```

#### Property Value

**long?**

### Description

 Description of the playbook; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Description { get; set; }
```

#### Property Value

**string**

### Emoji

 Emoji shown with the playbook; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Emoji { get; set; }
```

#### Property Value

**string**

### Id

 Database identifier of the playbook.

```
public long Id { get; set; }
```

#### Property Value

**long**

### Name

 Name of the playbook.

```
public string Name { get; set; }
```

#### Property Value

**string**
