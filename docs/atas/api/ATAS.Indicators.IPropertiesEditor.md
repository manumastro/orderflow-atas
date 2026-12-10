<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IPropertiesEditor.html, scaricata il 2026-11-12 -->

# Interface IPropertiesEditor

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 The settings editor (property grid) that shows the settings of an indicator; lets the indicator expand and collapse
setting categories and expandable properties. The platform passes it through [PropertiesEditor](ATAS.Indicators.IPropertiesEditorOwner.md#ATAS_Indicators_IPropertiesEditorOwner_PropertiesEditor).

```
public interface IPropertiesEditor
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

## Methods

### BeginInit()

 Starts a batch of changes: until [EndInit()](ATAS.Indicators.IPropertiesEditor.md#ATAS_Indicators_IPropertiesEditor_EndInit) is called, expand and collapse requests are queued instead of being applied.

```
void BeginInit()
```

### EndInit()

 Ends the batch started by [BeginInit()](ATAS.Indicators.IPropertiesEditor.md#ATAS_Indicators_IPropertiesEditor_BeginInit) and applies the queued expand and collapse requests.

```
Task EndInit()
```

#### Returns

**Task**

 A task that completes when the queued requests have been applied.

### GetIsExpandedCategory(string?)

 Gets whether the settings category (group) with the specified name is expanded.

```
bool? GetIsExpandedCategory(string? categoryName)
```

#### Parameters

**`categoryName` string**

 The name of the category.

#### Returns

**bool?**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the category is expanded, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if it is collapsed,
or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) if `categoryName` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or white space.

### GetIsExpandedProperty(string?)

 Gets whether the expandable property with the specified name is expanded.

```
bool? GetIsExpandedProperty(string? propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the property.

#### Returns

**bool?**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the property is expanded, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if it is collapsed,
or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) if `propertyName` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or white space.

### Refresh()

 Refreshes the property grid to reflect changes in property visibility or values.

Added in ATAS 8.0.15.

```
void Refresh()
```

### SetIsExpandedCategory(string?, bool)

 Expands or collapses the settings category (group) with the specified name.

```
void SetIsExpandedCategory(string? categoryName, bool isExpanded)
```

#### Parameters

**`categoryName` string**

 The name of the category.

**`isExpanded` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to expand the category; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to collapse it.

### SetIsExpandedProperty(string?, bool)

 Expands or collapses the expandable property with the specified name.

```
void SetIsExpandedProperty(string? propertyName, bool isExpanded)
```

#### Parameters

**`propertyName` string**

 The name of the property.

**`isExpanded` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to expand the property; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to collapse it.
