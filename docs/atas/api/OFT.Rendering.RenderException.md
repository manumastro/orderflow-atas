<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.RenderException.html, scaricata il 2026-11-12 -->

# Class RenderException

**Namespace**
OFT.[Rendering](OFT.Rendering.md)

**Assembly**
OFT.Rendering.dll

 Custom exception class for rendering-related errors.

```
public class RenderException : Exception
```

**Inheritance**

 object

 Exception

 RenderException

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

### RenderException(string)

 Initializes a new instance of the [RenderException](OFT.Rendering.RenderException.md) class with a specified error message.

```
public RenderException(string message)
```

#### Parameters

**`message` string**

 The error message that explains the reason for the exception.

### RenderException(string, Exception)

 Initializes a new instance of the [RenderException](OFT.Rendering.RenderException.md) class with a specified error message and a reference
to the inner exception that is the cause of this exception.

```
public RenderException(string message, Exception innerException)
```

#### Parameters

**`message` string**

 The error message that explains the reason for the exception.

**`innerException` Exception**

 The exception that is the cause of the current exception.
