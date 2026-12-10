<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Commissions.ICommissionRule.html, scaricata il 2026-11-12 -->

# Interface ICommissionRule

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Commissions](ATAS.DataFeedsCore.Commissions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A commission rule of a [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md): computes the commission charged on an order or a trade of
an account. [CommissionRulesGroup](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md) sums the results of its rules.

```
public interface ICommissionRule
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### Name

 Name of the rule; it also keys the saved state of the rule in [CommissionState](ATAS.DataFeedsCore.Portfolio.md#ATAS_DataFeedsCore_Portfolio_CommissionState), so it must
be unique within the group and must not contain `|`.

```
string Name { get; set; }
```

#### Property Value

**string**

### NeedSave

 Whether the rule keeps a state between trades that must be saved with the account ([Save()](ATAS.DataFeedsCore.Commissions.ICommissionRule.md#ATAS_DataFeedsCore_Commissions_ICommissionRule_Save),
[Load(string)](ATAS.DataFeedsCore.Commissions.ICommissionRule.md#ATAS_DataFeedsCore_Commissions_ICommissionRule_Load_System_String_)).

```
bool NeedSave { get; }
```

#### Property Value

**bool**

## Methods

### Load(string)

 Restores the state saved by [Save()](ATAS.DataFeedsCore.Commissions.ICommissionRule.md#ATAS_DataFeedsCore_Commissions_ICommissionRule_Save). Called only when a saved state exists for [Name](ATAS.DataFeedsCore.Commissions.ICommissionRule.md#ATAS_DataFeedsCore_Commissions_ICommissionRule_Name).

```
void Load(string value)
```

#### Parameters

**`value` string**

 The saved state.

### Process(MyTrade)

 Returns the commission charged on a trade of the account; 0 for none. The ATAS trading server subtracts it
from the balance and the closed PnL of the account.

```
decimal Process(MyTrade trade)
```

#### Parameters

**`trade` [MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 The trade of the account.

#### Returns

**decimal**

 The commission, in the account currency.

### Process(Order)

 Returns the commission charged on an order; 0 for none.

```
decimal Process(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order.

#### Returns

**decimal**

 The commission, in the account currency.

### Save()

 Returns the state of the rule to save with the account; called only when [NeedSave](ATAS.DataFeedsCore.Commissions.ICommissionRule.md#ATAS_DataFeedsCore_Commissions_ICommissionRule_NeedSave) is
[true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool). The state must not contain line breaks or `|`.

```
string Save()
```

#### Returns

**string**

 The state of the rule.
