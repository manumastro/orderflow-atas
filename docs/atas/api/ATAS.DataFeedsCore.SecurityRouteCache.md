<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.SecurityRouteCache.html, scaricata il 2026-11-12 -->

# Class SecurityRouteCache

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Set of [SecurityRoute](ATAS.DataFeedsCore.SecurityRoute.md) rules of one [TradingOptions](ATAS.DataFeedsCore.TradingOptions.md), indexed by exchange and code. Not thread-safe.

```
public class SecurityRouteCache
```

**Inheritance**

 object

 SecurityRouteCache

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

### SecurityRouteCache(TradingOptions)

 Initializes an empty set of rules for the trading options.

```
public SecurityRouteCache(TradingOptions tradingOptions)
```

#### Parameters

**`tradingOptions` [TradingOptions](ATAS.DataFeedsCore.TradingOptions.md)**

 The owner options; its [Id](ATAS.DataFeedsCore.TradingOptions.md#ATAS_DataFeedsCore_TradingOptions_Id) is written to the rules returned by [GetRoutes()](ATAS.DataFeedsCore.SecurityRouteCache.md#ATAS_DataFeedsCore_SecurityRouteCache_GetRoutes).

#### Exceptions

**ArgumentNullException**

 `tradingOptions` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

## Methods

### Add(SecurityRoute)

 Adds the rule, replacing an existing rule with the same exchange and code.

```
public void Add(SecurityRoute route)
```

#### Parameters

**`route` [SecurityRoute](ATAS.DataFeedsCore.SecurityRoute.md)**

 The rule.

### Add(IEnumerable)

 Adds the rules, replacing existing rules with the same exchange and code.

```
public void Add(IEnumerable routes)
```

#### Parameters

**`routes` IEnumerable**

 The rules.

### Clear()

 Removes all rules.

```
public void Clear()
```

### GetRoute(Security)

 Finds the account to route orders for the security to. Rules for the security's exchange are used when there are any,
otherwise the `` exchange rules; among them the rule for the security's code wins over the `` code rule.

Added in ATAS 8.0.15.

```
public string? GetRoute(Security security)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security of the order.

#### Returns

**string**

 The account, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when no rule matches.

### GetRoutes()

 Returns all rules, setting their [TradingOptionsId](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_TradingOptionsId) to the owner options' identifier.

```
public IEnumerable GetRoutes()
```

#### Returns

**IEnumerable**

 A materialized array of the rules.
