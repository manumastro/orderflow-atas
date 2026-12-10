<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.StorageEntryInfo.html, scaricata il 2026-11-12 -->

# Class StorageEntryInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Contains path-free metadata for an indicator storage entry.

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed class StorageEntryInfo
```

**Inheritance**

 object

 StorageEntryInfo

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

### StorageEntryInfo(string, StorageEntryKind, long, DateTimeOffset, string?)

 Initializes logical indicator-storage metadata.

```
public StorageEntryInfo(string name, StorageEntryKind kind, long length, DateTimeOffset lastWriteTimeUtc, string? version = null)
```

#### Parameters

**`name` string**

**`kind` [StorageEntryKind](ATAS.Indicators.StorageEntryKind.md)**

**`length` long**

**`lastWriteTimeUtc` DateTimeOffset**

**`version` string**

## Properties

### Kind

 Gets the logical entry kind.

```
public StorageEntryKind Kind { get; }
```

#### Property Value

**[StorageEntryKind](ATAS.Indicators.StorageEntryKind.md)**

### LastWriteTimeUtc

 Gets the last modification time in UTC.

```
public DateTimeOffset LastWriteTimeUtc { get; }
```

#### Property Value

**DateTimeOffset**

### Length

 Gets the file length, or zero for a group.

```
public long Length { get; }
```

#### Property Value

**long**

### Name

 Gets the original logical name.

```
public string Name { get; }
```

#### Property Value

**string**

### Version

 Gets an optional opaque version token.

```
public string? Version { get; }
```

#### Property Value

**string**
