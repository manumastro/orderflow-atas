<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.UserGroup.html, scaricata il 2026-11-12 -->

# Class UserGroup

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Group of users of the ATAS emulation (simulated trading) server. Defines the prefix of new account numbers,
the exchanges whose market data the users may subscribe to and the default [TradingOptions](ATAS.DataFeedsCore.TradingOptions.md) of their portfolios.
Groups form a hierarchy through [Parent](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_Parent).

```
public class UserGroup : IEntity
```

**Inheritance**

 object

 UserGroup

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

### UserGroup()

 Initializes a new group with no exchanges and default trading options.

```
public UserGroup()
```

## Properties

### AllowLogonWithWrongPassword

 Gets or sets whether users of the group are logged on even with a wrong password; the server then stores the new password for the user.

```
public bool AllowLogonWithWrongPassword { get; set; }
```

#### Property Value

**bool**

### Code

 Gets or sets the group code, used as the prefix of the account IDs of new portfolios.

```
public string Code { get; set; }
```

#### Property Value

**string**

### DefaultExpiration

 Gets or sets the period by which the expiration of a user of the group is extended by default; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when there is no default.

```
public TimeSpan? DefaultExpiration { get; set; }
```

#### Property Value

**TimeSpan?**

### Description

 Gets or sets an optional description of the group.

```
public string? Description { get; set; }
```

#### Property Value

**string**

### EntityType

 Gets the type of the entity.

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### Exchanges

 Gets or sets the exchanges whose market data users of the group may subscribe to.

```
public List Exchanges { get; set; }
```

#### Property Value

**List**

### Id

 Gets or sets the database identifier of the group.

```
[Browsable(false)]
public long Id { get; set; }
```

#### Property Value

**long**

### LastPortfolioNumber

 Gets or sets the number of the last account created in the group; it is incremented for each new account and written,
as five hexadecimal digits after [Code](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_Code), into the new account ID.

```
public int LastPortfolioNumber { get; set; }
```

#### Property Value

**int**

### Name

 Gets or sets the display name of the group.

```
public string Name { get; set; }
```

#### Property Value

**string**

### Parent

 Gets or sets the parent group; setting it also updates [ParentId](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_ParentId).

```
public UserGroup? Parent { get; set; }
```

#### Property Value

**[UserGroup](ATAS.DataFeedsCore.UserGroup.md)**

### ParentId

 Gets or sets the identifier of [Parent](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_Parent); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for a top-level group.

```
[Browsable(false)]
public long? ParentId { get; set; }
```

#### Property Value

**long?**

### StatisticsServerUrl

 Gets or sets the URL template of the trading statistics page, with `{0}` replaced by the encrypted account ID.
[null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) means that the value of the parent group is used; see [GetStatisticsServerUrl(Portfolio)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_GetStatisticsServerUrl_ATAS_DataFeedsCore_Portfolio_).

```
public string? StatisticsServerUrl { get; set; }
```

#### Property Value

**string**

### TradingOptions

 Gets or sets the trading and risk rules of the group's portfolios, used for portfolios that have no options of their own;
setting it also updates [TradingOptionsId](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_TradingOptionsId).

```
public TradingOptions TradingOptions { get; set; }
```

#### Property Value

**[TradingOptions](ATAS.DataFeedsCore.TradingOptions.md)**

### TradingOptionsId

 Gets or sets the identifier of [TradingOptions](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_TradingOptions).

```
[Browsable(false)]
public long? TradingOptionsId { get; set; }
```

#### Property Value

**long?**

## Methods

### OnPropertyChanged(string)

 Raises the [PropertyChanged](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_PropertyChanged) event.

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the changed property.

### ToString()

 Returns a string that represents the current object.

```
public override string ToString()
```

#### Returns

**string**

 A string that represents the current object.

## Events

### PropertyChanged

 Occurs when a property value changes.

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
