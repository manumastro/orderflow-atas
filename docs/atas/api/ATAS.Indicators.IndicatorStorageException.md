<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IndicatorStorageException.html, scaricata il 2026-11-12 -->

# Class IndicatorStorageException

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base exception for indicator storage failures.

Not in ATAS 8.0.15 yet: available from the next version.

```
public class IndicatorStorageException : IOException
```

**Inheritance**

 object

 Exception

 SystemException

 IOException

 IndicatorStorageException

**Derived**

 [StorageConflictException](ATAS.Indicators.StorageConflictException.md)

 [StorageInvalidNameException](ATAS.Indicators.StorageInvalidNameException.md)

 [StorageNotFoundException](ATAS.Indicators.StorageNotFoundException.md)

 [StorageQuotaExceededException](ATAS.Indicators.StorageQuotaExceededException.md)

 [StorageUnavailableException](ATAS.Indicators.StorageUnavailableException.md)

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

### IndicatorStorageException(string)

 Initializes a new instance of the [IndicatorStorageException](ATAS.Indicators.IndicatorStorageException.md) class.

```
public IndicatorStorageException(string message)
```

#### Parameters

**`message` string**

### IndicatorStorageException(string, Exception)

 Initializes a new instance of the [IndicatorStorageException](ATAS.Indicators.IndicatorStorageException.md) class.

```
public IndicatorStorageException(string message, Exception innerException)
```

#### Parameters

**`message` string**

**`innerException` Exception**
