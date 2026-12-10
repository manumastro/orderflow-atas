<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.UserRole.html, scaricata il 2026-11-12 -->

# Class UserRole

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Named set of administrative rights ([EntityAction](ATAS.DataFeedsCore.EntityAction.md) values) of the ATAS emulation server.

```
public class UserRole : IEntity
```

**Inheritance**

 object

 UserRole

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

### UserRole()

 Initializes a new role without rights.

```
public UserRole()
```

## Properties

### Description

 Gets or sets an optional description of the role.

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

### Id

 Gets or sets the database identifier of the role.

```
[Browsable(false)]
public long Id { get; set; }
```

#### Property Value

**long**

### Name

 Gets or sets the display name of the role.

```
public string Name { get; set; }
```

#### Property Value

**string**

### Rights

 Gets or sets the actions the role allows. Empty by default.

```
public HashSet Rights { get; set; }
```

#### Property Value

**HashSet**

## Methods

### OnPropertyChanged(string)

 Raises the [PropertyChanged](ATAS.DataFeedsCore.UserRole.md#ATAS_DataFeedsCore_UserRole_PropertyChanged) event.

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
