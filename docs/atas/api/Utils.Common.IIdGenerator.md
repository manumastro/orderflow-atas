<!-- Fonte: https://docs.atas.net/api/Utils.Common.IIdGenerator.html, scaricata il 2026-11-12 -->

# Interface IIdGenerator

**Namespace**
Utils.[Common](Utils.Common.md)

**Assembly**
Utils.Common.dll

 Issues increasing numeric ids, for example the client ids of orders and requests of a connector.
All the Get methods advance the same sequence.

```
public interface IIdGenerator
```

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

### Current

 The last issued id (or the start id when nothing has been issued yet since the last reset).

Added in ATAS 8.0.15.

```
long Current { get; }
```

#### Property Value

**long**

## Methods

### GetInt()

 Issues the next id like [GetLong()](Utils.Common.IIdGenerator.md#Utils_Common_IIdGenerator_GetLong) and casts it to int without an overflow check,
so ids above int.MaxValue wrap around.

```
int GetInt()
```

#### Returns

**int**

 The new id.

### GetLong()

 Issues the next id: the previous one plus one. `IdGenerator` is safe to call from several threads.

```
long GetLong()
```

#### Returns

**long**

 The new id.

### GetString()

 Issues the next id like [GetLong()](Utils.Common.IIdGenerator.md#Utils_Common_IIdGenerator_GetLong) and formats it with the invariant culture.

```
string GetString()
```

#### Returns

**string**

 The new id as a decimal string.

### GetUint()

 Issues the next id like [GetLong()](Utils.Common.IIdGenerator.md#Utils_Common_IIdGenerator_GetLong) and casts it to uint without an overflow check.

```
uint GetUint()
```

#### Returns

**uint**

 The new id.

### Reset(long)

 Restarts the sequence: the next issued id is `startId` plus one. Unlike the constructor of
`IdGenerator`, it accepts a negative value. Not atomic with respect to concurrent Get calls.

```
void Reset(long startId)
```

#### Parameters

**`startId` long**

 The new value of [Current](Utils.Common.IIdGenerator.md#Utils_Common_IIdGenerator_Current).
