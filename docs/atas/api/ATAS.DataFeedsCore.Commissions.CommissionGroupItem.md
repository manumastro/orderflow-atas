<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Commissions.CommissionGroupItem.html, scaricata il 2026-11-12 -->

# Class CommissionGroupItem

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Commissions](ATAS.DataFeedsCore.Commissions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 One rule of a [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md) in its saved form: the rule type and its serialized settings.

```
public class CommissionGroupItem
```

**Inheritance**

 object

 CommissionGroupItem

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

### CommissionGroupItem()

```
public CommissionGroupItem()
```

## Properties

### GroupId

 The [Id](ATAS.DataFeedsCore.Commissions.CommissionGroup.md#ATAS_DataFeedsCore_Commissions_CommissionGroup_Id) of the group the rule belongs to; set when the group is saved.

```
public long GroupId { get; set; }
```

#### Property Value

**long**

### Rule

 The deserialized rule, when the code that loaded the item filled it; may be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) otherwise
(the commission rules are created from [TypeName](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md#ATAS_DataFeedsCore_Commissions_CommissionGroupItem_TypeName) and [Settings](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md#ATAS_DataFeedsCore_Commissions_CommissionGroupItem_Settings)).

```
public ICommissionRule Rule { get; set; }
```

#### Property Value

**[ICommissionRule](ATAS.DataFeedsCore.Commissions.ICommissionRule.md)**

### Settings

 The serialized rule, deserialized as [TypeName](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md#ATAS_DataFeedsCore_Commissions_CommissionGroupItem_TypeName).

```
public string Settings { get; set; }
```

#### Property Value

**string**

### TypeName

 Type name of the rule, an [ICommissionRule](ATAS.DataFeedsCore.Commissions.ICommissionRule.md) implementation; [Init(CommissionGroup)](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md#ATAS_DataFeedsCore_Commissions_CommissionRulesGroup_Init_ATAS_DataFeedsCore_Commissions_CommissionGroup_)
skips the rule when the type is not found.

```
public string TypeName { get; set; }
```

#### Property Value

**string**

## Methods

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md#ATAS_DataFeedsCore_Commissions_CommissionGroupItem_PropertyChanged).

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

 Occurs when a property value changes; the properties of this class do not raise it themselves.

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
