<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.User.html, scaricata il 2026-11-12 -->

# Class User

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 User account of the ATAS trading server.

```
public class User : IEntity
```

**Inheritance**

 object

 User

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

### User()

 Creates an empty user.

```
public User()
```

### User(string, string)

 Creates a user with a login and a password; a new salt is generated and the password is stored as a hash.

```
public User(string login, string password)
```

#### Parameters

**`login` string**

 Login name.

**`password` string**

 Plain-text password.

#### Exceptions

**ArgumentNullException**

 `login` or `password` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

## Properties

### Address

 Postal address; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Address { get; set; }
```

#### Property Value

**string**

### Country

 Country; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Country { get; set; }
```

#### Property Value

**string**

### Description

 Free-text description; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Description { get; set; }
```

#### Property Value

**string**

### Email

 E-mail address; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Email { get; set; }
```

#### Property Value

**string**

### EntityType

 Always [User](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_User).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### ExpiryDate

 Date the user access expires; changed by [UserChangeTypes](ATAS.DataFeedsCore.UserChangeTypes.md) requests. [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public DateTime? ExpiryDate { get; set; }
```

#### Property Value

**DateTime?**

### Group

 Group the user belongs to; setting it also updates [GroupId](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_GroupId).

```
public UserGroup? Group { get; set; }
```

#### Property Value

**[UserGroup](ATAS.DataFeedsCore.UserGroup.md)**

### GroupId

 Identifier of the user [Group](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_Group).

```
[Browsable(false)]
public long GroupId { get; set; }
```

#### Property Value

**long**

### Id

 Database identifier of the user; setting it re-links [Portfolios](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_Portfolios) to this user.

```
[Browsable(false)]
public long Id { get; set; }
```

#### Property Value

**long**

### IsLocked

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the user is locked and cannot log on.

```
[Browsable(false)]
public bool IsLocked { get; set; }
```

#### Property Value

**bool**

### IsOnline

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) while the user has a session on the server; not stored in the database.

```
[Browsable(false)]
public bool IsOnline { get; set; }
```

#### Property Value

**bool**

### LastLogonTime

 Time of the last logon; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the user has never logged on.

```
public DateTime? LastLogonTime { get; set; }
```

#### Property Value

**DateTime?**

### Login

 Login name.

```
public string Login { get; set; }
```

#### Property Value

**string**

### Name

 Display name of the user.

```
public string Name { get; set; }
```

#### Property Value

**string**

### Password

 Base64 SHA-256 hash of [Salt](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_Salt) followed by the password; not the password itself.

```
public string Password { get; set; }
```

#### Property Value

**string**

### Phone

 Phone number; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Phone { get; set; }
```

#### Property Value

**string**

### PortfolioViewers

 Viewer entries of the user: portfolios of other users the user is allowed to view. Created on first access.

```
[Browsable(false)]
public List PortfolioViewers { get; }
```

#### Property Value

**List**

### Portfolios

 Portfolios owned by the user.

```
[Browsable(false)]
public List Portfolios { get; }
```

#### Property Value

**List**

### Role

 Role that defines the user permissions; setting it also updates [RoleId](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_RoleId).

```
public UserRole? Role { get; set; }
```

#### Property Value

**[UserRole](ATAS.DataFeedsCore.UserRole.md)**

### RoleId

 Identifier of the user [Role](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_Role).

```
[Browsable(false)]
public long RoleId { get; set; }
```

#### Property Value

**long**

### Salt

 Random salt prepended to the password before hashing.

```
[Browsable(false)]
public string Salt { get; set; }
```

#### Property Value

**string**

### Zip

 Postal code; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public string? Zip { get; set; }
```

#### Property Value

**string**

## Methods

### Check(string)

 Checks a password against the stored hash.

```
public bool Check(string password)
```

#### Parameters

**`password` string**

 Plain-text password.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the password matches; after [SetFakePassword()](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_SetFakePassword) the given password is stored first,
so the check succeeds.

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_PropertyChanged).

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 Name of the changed property.

### SetFakePassword()

 Replaces the password with a placeholder: the next [Check(string)](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_Check_System_String_) accepts any password and stores it as the new one.

```
public void SetFakePassword()
```

### ToString()

 Returns a string that represents the current object.

```
public override string ToString()
```

#### Returns

**string**

 A string that represents the current object.

### Update(string)

 Sets a new password: generates a new [Salt](ATAS.DataFeedsCore.User.md#ATAS_DataFeedsCore_User_Salt) and stores the hash.

```
public void Update(string password)
```

#### Parameters

**`password` string**

 Plain-text password.

## Events

### PropertyChanged

 Occurs when a property changes.

```
 Added in ATAS 8.0.15.

```

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
