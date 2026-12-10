<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PortfolioChange.html, scaricata il 2026-11-12 -->

# Class PortfolioChange

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Balance or leverage change of a portfolio on the ATAS trading server, stored in the portfolio change history.

```
public class PortfolioChange : IEntity
```

**Inheritance**

 object

 PortfolioChange

**Implements**

 [IEntity](ATAS.DataFeedsCore.IEntity.md)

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

### PortfolioChange()

```
public PortfolioChange()
```

## Properties

### AccountId

 Account identifier of the changed portfolio.

```
public string AccountId { get; set; }
```

#### Property Value

**string**

### ChangeType

 Kind of the change.

```
public PortfolioChangeType ChangeType { get; set; }
```

#### Property Value

**[PortfolioChangeType](ATAS.DataFeedsCore.PortfolioChangeType.md)**

### Comment

 Comment of the change; for [OvernightSwap](ATAS.DataFeedsCore.PortfolioChangeType.md#ATAS_DataFeedsCore_PortfolioChangeType_OvernightSwap) it holds the security code.

```
public string Comment { get; set; }
```

#### Property Value

**string**

### Date

 Time of the change; UTC for changes made by an administrator.

```
[Browsable(false)]
public DateTime Date { get; set; }
```

#### Property Value

**DateTime**

### EntityType

 Always [PortfolioChange](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_PortfolioChange).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### Value

 Amount in the portfolio currency, or the new leverage for [ChangeLeverage](ATAS.DataFeedsCore.PortfolioChangeType.md#ATAS_DataFeedsCore_PortfolioChangeType_ChangeLeverage).

```
public decimal Value { get; set; }
```

#### Property Value

**decimal**

## Methods

### ToString()

 Returns a string that represents the current object.

```
public override string ToString()
```

#### Returns

**string**

 A string that represents the current object.
