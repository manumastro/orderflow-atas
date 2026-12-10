<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Commissions.CommissionGroup.html, scaricata il 2026-11-12 -->

# Class CommissionGroup

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Commissions](ATAS.DataFeedsCore.Commissions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A named set of commission rules assigned to accounts through [Commission](ATAS.DataFeedsCore.TradingOptions.md#ATAS_DataFeedsCore_TradingOptions_Commission). The ATAS
trading server charges the rules of the group on the trades of the account; see [CommissionRulesGroup](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md).

```
public class CommissionGroup : IEntity
```

**Inheritance**

 object

 CommissionGroup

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

### CommissionGroup()

 Creates a group with no rules.

```
public CommissionGroup()
```

## Properties

### EntityType

 Always [CommissionGroup](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_CommissionGroup).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### GroupId

 Identifier of the user group that owns this commission group.

```
[Browsable(false)]
public long GroupId { get; set; }
```

#### Property Value

**long**

### Id

 Database identifier of the group; [CommissionId](ATAS.DataFeedsCore.TradingOptions.md#ATAS_DataFeedsCore_TradingOptions_CommissionId) refers to it.

```
[Browsable(false)]
public long Id { get; set; }
```

#### Property Value

**long**

### Name

 Name of the group, shown when the group is chosen.

```
public string Name { get; set; }
```

#### Property Value

**string**

### Rules

 The rules of the group, each saved as its type name and settings. Empty by default.

```
public List Rules { get; set; }
```

#### Property Value

**List**

## Methods

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.Commissions.CommissionGroup.md#ATAS_DataFeedsCore_Commissions_CommissionGroup_PropertyChanged).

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

 Occurs when [Id](ATAS.DataFeedsCore.Commissions.CommissionGroup.md#ATAS_DataFeedsCore_Commissions_CommissionGroup_Id), [Name](ATAS.DataFeedsCore.Commissions.CommissionGroup.md#ATAS_DataFeedsCore_Commissions_CommissionGroup_Name) or [Rules](ATAS.DataFeedsCore.Commissions.CommissionGroup.md#ATAS_DataFeedsCore_Commissions_CommissionGroup_Rules) is replaced.

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
