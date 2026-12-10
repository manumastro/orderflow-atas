<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.UserChange.html, scaricata il 2026-11-12 -->

# Class UserChange

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Record of an administrator's change of a user's access expiration date.

```
public class UserChange
```

**Inheritance**

 object

 UserChange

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

### UserChange()

```
public UserChange()
```

## Properties

### Admin

 User who made the change; setting it also updates [AdminId](ATAS.DataFeedsCore.UserChange.md#ATAS_DataFeedsCore_UserChange_AdminId).

```
[Browsable(false)]
public User Admin { get; set; }
```

#### Property Value

**[User](ATAS.DataFeedsCore.User.md)**

### AdminId

 Identifier of [Admin](ATAS.DataFeedsCore.UserChange.md#ATAS_DataFeedsCore_UserChange_Admin); 0 when not set.

```
[Browsable(false)]
public long AdminId { get; set; }
```

#### Property Value

**long**

### ChangeType

 Kind of the change.

```
public UserChangeTypes ChangeType { get; set; }
```

#### Property Value

**[UserChangeTypes](ATAS.DataFeedsCore.UserChangeTypes.md)**

### EntityType

 Always [UserChange](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_UserChange).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### Id

 Database identifier of the record.

```
[Browsable(false)]
public long Id { get; set; }
```

#### Property Value

**long**

### Time

 Time of the change, in UTC.

```
[Browsable(false)]
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### User

 User whose expiration date was changed; setting it also updates [UserId](ATAS.DataFeedsCore.UserChange.md#ATAS_DataFeedsCore_UserChange_UserId).

```
public User User { get; set; }
```

#### Property Value

**[User](ATAS.DataFeedsCore.User.md)**

### UserId

 Identifier of [User](ATAS.DataFeedsCore.UserChange.md#ATAS_DataFeedsCore_UserChange_User); 0 when not set.

```
[Browsable(false)]
public long UserId { get; set; }
```

#### Property Value

**long**

### Value

 Period by which the expiration date was changed, as an invariant System.TimeSpan string.

```
public string Value { get; set; }
```

#### Property Value

**string**

## Methods

### ToString()

 Returns the user, the change type and the value.

```
public override string ToString()
```

#### Returns

**string**

 A string such as `"user (role) ExtendExpirationPeriod for 30.00:00:00"`.
