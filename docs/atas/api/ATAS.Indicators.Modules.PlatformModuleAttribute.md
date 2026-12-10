<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.PlatformModuleAttribute.html, scaricata il 2026-11-12 -->

# Class PlatformModuleAttribute

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Modules](ATAS.Indicators.Modules.md)

**Assembly**
ATAS.Indicators.dll

 Marks a class derived from [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) as a custom module and supplies its discovery metadata.
The platform lists only modules that carry this attribute.

Not in ATAS 8.0.15 yet: available from the next version.

```
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class PlatformModuleAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 PlatformModuleAttribute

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

### PlatformModuleAttribute(string)

 Marks the class as a custom module.

```
public PlatformModuleAttribute(string id)
```

#### Parameters

**`id` string**

 The stable identifier of the module ([Id](ATAS.Indicators.Modules.PlatformModuleAttribute.md#ATAS_Indicators_Modules_PlatformModuleAttribute_Id)).

## Properties

### DisplayName

 Name shown in the menu of custom modules and as the panel title. If omitted, the class name is used.

```
public string? DisplayName { get; init; }
```

#### Property Value

**string**

### Id

 Stable module identifier, e.g. `"mycompany.tape-speed"`: `.` in
lowercase letters, digits and dashes. The platform saves the module in workspaces under this identifier, so it
must never change once the module is released. The vendor `atas` is reserved.

```
public string Id { get; }
```

#### Property Value

**string**
