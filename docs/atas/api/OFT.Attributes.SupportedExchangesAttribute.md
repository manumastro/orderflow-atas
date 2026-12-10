<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.SupportedExchangesAttribute.html, scaricata il 2026-11-12 -->

# Class SupportedExchangesAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 Specifies the exchange codes supported by a connector.
The attribute accepts a type containing public const string fields,
each representing a supported exchange code.

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class SupportedExchangesAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 SupportedExchangesAttribute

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

### SupportedExchangesAttribute(Type)

 Initializes the attribute.

```
public SupportedExchangesAttribute(Type exchangeCodesType)
```

#### Parameters

**`exchangeCodesType` Type**

 A type whose public string constants are the supported exchange codes.

## Properties

### ExchangeCodes

 Gets the supported exchange codes: the values of the public string constants of the type passed to the constructor.

```
public IReadOnlyCollection ExchangeCodes { get; }
```

#### Property Value

**IReadOnlyCollection**
