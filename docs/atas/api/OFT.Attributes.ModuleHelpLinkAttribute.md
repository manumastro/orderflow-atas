<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.ModuleHelpLinkAttribute.html, scaricata il 2026-11-12 -->

# Class ModuleHelpLinkAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 A help link of a platform module, opened by the help button of its panel.

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Class)]
public class ModuleHelpLinkAttribute : HelpLinkAttribute
```

**Inheritance**

 object

 Attribute

 HelpLinkAttribute

 [HelpLinkAttribute](OFT.Attributes.HelpLinkAttribute.md)

 ModuleHelpLinkAttribute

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

### ModuleHelpLinkAttribute(string, string)

 Initializes a link with a fixed address.

```
public ModuleHelpLinkAttribute(string url, string moduleName)
```

#### Parameters

**`url` string**

 The absolute address of the page.

**`moduleName` string**

 The name of the module.

### ModuleHelpLinkAttribute(Type, string, string)

 Resolves the URL from a localized string resource at access time, so the link is
culture-aware and manageable from the admin panel without code changes.

```
public ModuleHelpLinkAttribute(Type resourceType, string resourceName, string moduleName)
```

#### Parameters

**`resourceType` Type**

**`resourceName` string**

**`moduleName` string**

## Properties

### ModuleName

 Gets the name of the module the link belongs to.

```
public string ModuleName { get; }
```

#### Property Value

**string**
