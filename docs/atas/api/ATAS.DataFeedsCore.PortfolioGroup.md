<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PortfolioGroup.html, scaricata il 2026-11-12 -->

# Class PortfolioGroup

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a portfolio group used in the application.

```
public class PortfolioGroup
```

**Inheritance**

 object

 PortfolioGroup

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

### PortfolioGroup()

```
public PortfolioGroup()
```

## Properties

### AccountId

 Gets or sets the account ID associated with the portfolio group.

```
[Browsable(false)]
public string AccountId { get; set; }
```

#### Property Value

**string**

### ParentAccountId

 Gets or sets the parent account ID associated with the portfolio group.

```
[Browsable(false)]
public string ParentAccountId { get; set; }
```

#### Property Value

**string**

### Ratio

 Gets or sets the ratio value for the portfolio group.

```
[Browsable(false)]
public int Ratio { get; set; }
```

#### Property Value

**int**

## Methods

### Clone()

 Creates a new instance of the [PortfolioGroup](ATAS.DataFeedsCore.PortfolioGroup.md) class that is a shallow copy of the current instance.

```
public PortfolioGroup Clone()
```

#### Returns

**[PortfolioGroup](ATAS.DataFeedsCore.PortfolioGroup.md)**

 A shallow copy of the current instance.
