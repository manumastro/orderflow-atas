<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.html, scaricata il 2026-11-12 -->

# Class CommissionRulesGroup

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Commissions](ATAS.DataFeedsCore.Commissions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 The commission rules of one account, created from its [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md) by the ATAS trading server,
which charges them on the trades of the account. Exposed as [CommissionRulesGroup](ATAS.DataFeedsCore.Portfolio.md#ATAS_DataFeedsCore_Portfolio_CommissionRulesGroup).

```
public class CommissionRulesGroup
```

**Inheritance**

 object

 CommissionRulesGroup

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

### CommissionRulesGroup(Portfolio)

 Creates an empty set of rules for an account; [Init(CommissionGroup)](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md#ATAS_DataFeedsCore_Commissions_CommissionRulesGroup_Init_ATAS_DataFeedsCore_Commissions_CommissionGroup_) fills it.

```
public CommissionRulesGroup(Portfolio portfolio)
```

#### Parameters

**`portfolio` [Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

 The account.

#### Exceptions

**ArgumentNullException**

 `portfolio` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

## Properties

### Commission

 The commission group the rules were created from by [Init(CommissionGroup)](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md#ATAS_DataFeedsCore_Commissions_CommissionRulesGroup_Init_ATAS_DataFeedsCore_Commissions_CommissionGroup_); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) before it.

```
public CommissionGroup Commission { get; }
```

#### Property Value

**[CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md)**

### Portfolio

 The account the rules apply to.

```
public Portfolio Portfolio { get; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

## Methods

### Init(CommissionGroup)

 Replaces the rules with the rules of a commission group: each [CommissionGroupItem](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md) is deserialized
and gets its saved state from [CommissionState](ATAS.DataFeedsCore.Portfolio.md#ATAS_DataFeedsCore_Portfolio_CommissionState). A rule whose type is not found or that
fails to load is logged and skipped.

```
public void Init(CommissionGroup group)
```

#### Parameters

**`group` [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md)**

 The commission group.

#### Exceptions

**ArgumentNullException**

 `group` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### Process(MyTrade)

 Returns the sum of the commissions of all rules on a trade of the account; 0 when there are no rules.

```
public decimal Process(MyTrade trade)
```

#### Parameters

**`trade` [MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 The trade of the account.

#### Returns

**decimal**

 The commission, in the account currency.

### Process(Order)

 Returns the sum of the commissions of all rules on an order; 0 when there are no rules.

```
public decimal Process(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order.

#### Returns

**decimal**

 The commission, in the account currency.

### SaveState()

 Writes the state of the rules with [NeedSave](ATAS.DataFeedsCore.Commissions.ICommissionRule.md#ATAS_DataFeedsCore_Commissions_ICommissionRule_NeedSave) to [CommissionState](ATAS.DataFeedsCore.Portfolio.md#ATAS_DataFeedsCore_Portfolio_CommissionState),
one `Name|state` line per rule. Does nothing when no rule needs saving.

```
public void SaveState()
```
