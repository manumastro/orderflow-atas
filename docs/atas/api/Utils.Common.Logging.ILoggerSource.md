<!-- Fonte: https://docs.atas.net/api/Utils.Common.Logging.ILoggerSource.html, scaricata il 2026-11-12 -->

# Interface ILoggerSource

**Namespace**
Utils.[Common](Utils.Common.md).[Logging](Utils.Common.Logging.md)

**Assembly**
Utils.Common.dll

 An object that writes its own log records under its own name and level. Sources form a tree through
[ParentLoggerSource](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_ParentLoggerSource): a source with [Inherit](Utils.Common.Logging.LoggingLevel.md#Utils_Common_Logging_LoggingLevel_Inherit) uses the level of the nearest ancestor
that sets one. Write records with the [LoggerHelper](Utils.Common.Logging.LoggerHelper.md) extension methods such as `this.LogInfo(...)`.

```
public interface ILoggerSource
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

 [LoggerHelper.DisposeLogger(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_Utils_Common_Logging_ILoggerSource_)

 [LoggerHelper.GetLoggingLevel(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_GetLoggingLevel_Utils_Common_Logging_ILoggerSource_)

 [LoggerHelper.IsDebug(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_IsDebug_Utils_Common_Logging_ILoggerSource_)

 [LoggerHelper.LogDebug(ILoggerSource, string, Func)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Func_System_Object__)

 [LoggerHelper.LogDebug(ILoggerSource, string, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogDebug(ILoggerSource, string, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogDebug(ILoggerSource, string, object, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogDebug(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogDebugCensored(ILoggerSource, string?, string, params object[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebugCensored_Utils_Common_Logging_ILoggerSource_System_String_System_String_System_Object___)

 [LoggerHelper.LogDebugMultiCensored(ILoggerSource, string?, string?, string, params object[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebugMultiCensored_Utils_Common_Logging_ILoggerSource_System_String_System_String_System_String_System_Object___)

 [LoggerHelper.LogError(ILoggerSource, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(ILoggerSource, string, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogError(ILoggerSource, string, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogError(ILoggerSource, string, object, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogError(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogFatal(ILoggerSource, string, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_Utils_Common_Logging_ILoggerSource_System_String_System_Boolean_)

 [LoggerHelper.LogFatal(ILoggerSource, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_Utils_Common_Logging_ILoggerSource_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object?, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, object, object, object, object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogInfo(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogWarn(ILoggerSource, string, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Boolean_)

 [LoggerHelper.LogWarn(ILoggerSource, string, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

 [LoggerHelper.LogWarn(ILoggerSource, string, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_)

 [LoggerHelper.LogWarn(ILoggerSource, string, object?, object?, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object_System_Object_System_Object_)

 [LoggerHelper.LogWarn(ILoggerSource, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_Utils_Common_Logging_ILoggerSource_System_String_System_Object___)

 [LoggerHelper.LogWarnWithFloodProtection(ILoggerSource, string, object?)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarnWithFloodProtection_Utils_Common_Logging_ILoggerSource_System_String_System_Object_)

## Properties

### ChildLoggerSources

 The child sources. Use it to add or remove a child only: Utils.Common.Logging.BaseLoggerSource creates the collection
on the first access to this property, so reading it allocates a collection for every source that has no children.
To read or walk the children use [GetChildLoggerSourcesCache(ILoggerSource)](Utils.Common.Logging.ILoggerSource.md), which returns
a snapshot without creating anything and tolerates the implementations that return null here.

```
ICachedCollection ChildLoggerSources { get; }
```

#### Property Value

**[ICachedCollection](Utils.Common.Collections.Synchronized.ICachedCollection-1.md)**

### LoggerId

 The identifier that matches the source with its saved Utils.Common.Logging.LoggerSourceSettings.

```
Guid LoggerId { get; set; }
```

#### Property Value

**Guid**

### LoggerName

 The name shown as the source of the log records.

```
string LoggerName { get; set; }
```

#### Property Value

**string**

### LoggingLevel

 The minimum level of the records the source writes; [Inherit](Utils.Common.Logging.LoggingLevel.md#Utils_Common_Logging_LoggingLevel_Inherit) takes the level of the parent.

```
LoggingLevel LoggingLevel { get; set; }
```

#### Property Value

**[LoggingLevel](Utils.Common.Logging.LoggingLevel.md)**

### ParentLoggerSource

 The parent source in the logger tree, or null for a root source.

```
ILoggerSource? ParentLoggerSource { get; set; }
```

#### Property Value

**[ILoggerSource](Utils.Common.Logging.ILoggerSource.md)**

## Events

### LoggerSettingsChanged

 Raised when the name or the level of the source changes; the cached log4net logger of the source is rebuilt on it.

Added in ATAS 8.0.15.

```
event Action? LoggerSettingsChanged
```

#### Event Type

**Action**
