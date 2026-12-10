<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.HelpLinkAttribute.html, scaricata il 2026-11-12 -->

# Class HelpLinkAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 A link to a page about the class (an indicator, a strategy, a connector), shown in its settings window.

```
[AttributeUsage(AttributeTargets.Class)]
public class HelpLinkAttribute : HelpLinkAttribute
```

**Inheritance**

 object

 Attribute

 HelpLinkAttribute

 HelpLinkAttribute

**Derived**

 [ModuleHelpLinkAttribute](OFT.Attributes.ModuleHelpLinkAttribute.md)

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

### HelpLinkAttribute(string)

 Initializes a link with a fixed address.

Added in ATAS 8.0.15.

```
public HelpLinkAttribute(string url)
```

#### Parameters

**`url` string**

 The absolute address of the page.

### HelpLinkAttribute(string, string)

 Initializes a link with a fixed address and text.

Added in ATAS 8.0.15.

```
public HelpLinkAttribute(string url, string text)
```

#### Parameters

**`url` string**

 The absolute address of the page.

**`text` string**

 The text of the link.

### HelpLinkAttribute(Type, string)

 Initializes a link whose address is read from a string resource, so it can differ by language.

Added in ATAS 8.0.15.

```
public HelpLinkAttribute(Type type, string resourceName)
```

#### Parameters

**`type` Type**

 The resource class with the address.

**`resourceName` string**

 The name of the string resource with the address.
