<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IIndicatorStorage.html, scaricata il 2026-11-12 -->

# Interface IIndicatorStorage

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Provides path-free access to storage owned by the current indicator.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface IIndicatorStorage
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### CreateOrReplaceAsync(string, CancellationToken)

 Creates a transactional session that atomically creates or replaces a file on commit.

```
ValueTask CreateOrReplaceAsync(string name, CancellationToken cancellationToken = default)
```

#### Parameters

**`name` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### DeleteAsync(string, CancellationToken)

 Deletes a file. Recursive group deletion is not supported.

```
ValueTask DeleteAsync(string name, CancellationToken cancellationToken = default)
```

#### Parameters

**`name` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### EnumerateAsync(CancellationToken)

 Enumerates direct children of the current logical group.

```
IAsyncEnumerable EnumerateAsync(CancellationToken cancellationToken = default)
```

#### Parameters

**`cancellationToken` CancellationToken**

#### Returns

**IAsyncEnumerable**

### ExistsAsync(string, CancellationToken)

 Determines whether a file or group with the specified logical name exists.

```
ValueTask ExistsAsync(string name, CancellationToken cancellationToken = default)
```

#### Parameters

**`name` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### GetInfoAsync(string, CancellationToken)

 Gets logical metadata for a file or group.

```
ValueTask GetInfoAsync(string name, CancellationToken cancellationToken = default)
```

#### Parameters

**`name` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### GetSubGroup(string)

 Narrows this capability to a logical child group.

```
IIndicatorStorage GetSubGroup(string name)
```

#### Parameters

**`name` string**

 A single logical name, not a relative path.

#### Returns

**[IIndicatorStorage](ATAS.Indicators.IIndicatorStorage.md)**

 A capability scoped to the requested child group.

### OpenAppendAsync(string, CancellationToken)

 Opens an append session. Only one writer can own a logical file at a time.

```
ValueTask OpenAppendAsync(string name, CancellationToken cancellationToken = default)
```

#### Parameters

**`name` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**

### OpenReadAsync(string, CancellationToken)

 Opens a seekable, read-only snapshot of a file.

```
ValueTask OpenReadAsync(string name, CancellationToken cancellationToken = default)
```

#### Parameters

**`name` string**

**`cancellationToken` CancellationToken**

#### Returns

**ValueTask**
