<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.ReferralLinkAttribute.html, scaricata il 2026-11-12 -->

# Class ReferralLinkAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 A referral link to open an account with the broker or exchange of a connector, offered in the list of connection
types.

```
[AttributeUsage(AttributeTargets.Class)]
public class ReferralLinkAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 ReferralLinkAttribute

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

### ReferralLinkAttribute(string)

 Initializes the attribute.

Added in ATAS 8.0.15.

```
public ReferralLinkAttribute(string url)
```

#### Parameters

**`url` string**

 The absolute address of the link.

#### Exceptions

**ArgumentException**

 `url` is not an absolute address.

## Properties

### Url

 Gets the absolute address of the link.

Added in ATAS 8.0.15.

```
public string Url { get; }
```

#### Property Value

**string**
