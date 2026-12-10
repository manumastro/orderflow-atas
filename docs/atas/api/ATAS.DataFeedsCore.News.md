<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.News.html, scaricata il 2026-11-12 -->

# Class News

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Text message sent to the user by a connector or the trading server; raised through the connector news event.

```
public class News : IEntity
```

**Inheritance**

 object

 News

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

### News()

```
public News()
```

## Properties

### AccountID

 Account the message relates to; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when it does not relate to an account.

```
public string AccountID { get; set; }
```

#### Property Value

**string**

### EntityType

 Always [News](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_News).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### Id

 Database identifier of the message.

```
public long Id { get; set; }
```

#### Property Value

**long**

### IsHandled

 Set by the trading server once the message has been delivered to an online session of the user.

```
public bool IsHandled { get; set; }
```

#### Property Value

**bool**

### Source

 Source of the message, e.g. a URL or the name of the sending system; may be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

```
public string Source { get; set; }
```

#### Property Value

**string**

### Text

 Body of the message; may be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

```
public string Text { get; set; }
```

#### Property Value

**string**

### Time

 Time of the message; [default](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/default) when the source does not provide it.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Title

 Headline of the message.

```
public string Title { get; set; }
```

#### Property Value

**string**

### Type

 Kind of the message.

```
public NewsType Type { get; set; }
```

#### Property Value

**[NewsType](ATAS.DataFeedsCore.NewsType.md)**

### User

 Recipient of the message; setting it also updates [UserId](ATAS.DataFeedsCore.News.md#ATAS_DataFeedsCore_News_UserId).

```
public User? User { get; set; }
```

#### Property Value

**[User](ATAS.DataFeedsCore.User.md)**

### UserId

 Identifier of the recipient [User](ATAS.DataFeedsCore.News.md#ATAS_DataFeedsCore_News_User); 0 when not set.

```
public long UserId { get; set; }
```

#### Property Value

**long**

## Methods

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.News.md#ATAS_DataFeedsCore_News_PropertyChanged).

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 Name of the changed property.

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

 Occurs when a property changes.

```
 Added in ATAS 8.0.15.

```

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
