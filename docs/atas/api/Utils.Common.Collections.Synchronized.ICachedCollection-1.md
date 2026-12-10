<!-- Fonte: https://docs.atas.net/api/Utils.Common.Collections.Synchronized.ICachedCollection-1.html, scaricata il 2026-11-12 -->

# Interface ICachedCollection

**Namespace**
Utils.[Common](Utils.Common.md).[Collections](Utils.Common.Collections.md).[Synchronized](Utils.Common.Collections.Synchronized.md)

**Assembly**
Utils.Common.dll

 A synchronized collection that also exposes an array snapshot of its items, for reading or enumerating
while other threads may modify the collection.

```
public interface ICachedCollection
```

#### Type Parameters

**`T`**

 The type of the items.

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Properties

### Cache

 A snapshot of the items. The same array is returned until the collection is modified, then a new one is built
on the next access; do not modify the array.

```
T[] Cache { get; }
```

#### Property Value

**T[]**
