<!-- Fonte: https://docs.atas.net/api/Utils.Common.Collections.IMutableEnumerable-1.html, scaricata il 2026-11-12 -->

# Interface IMutableEnumerable

**Namespace**
Utils.[Common](Utils.Common.md).[Collections](Utils.Common.Collections.md)

**Assembly**
Utils.Common.dll

 A read-only view of a collection that reports its changes. The events are raised on the thread that made the change,
after the collection has been updated.

```
public interface IMutableEnumerable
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

## Events

### Added

 Raised after an item has been added.

```
event Action? Added
```

#### Event Type

**Action**

### Changed

 Raised after an item already in the collection has been updated in place.

```
event Action? Changed
```

#### Event Type

**Action**

### Cleared

 Raised after the collection has been cleared or several items have been removed in one operation; [Removed](Utils.Common.Collections.IMutableEnumerable-1.md#Utils_Common_Collections_IMutableEnumerable_1_Removed)
is not raised for them, so re-read the collection.

```
event Action? Cleared
```

#### Event Type

**Action**

### Removed

 Raised after an item has been removed.

```
event Action? Removed
```

#### Event Type

**Action**
