<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.WorkingTime.html, scaricata il 2026-11-12 -->

# Class WorkingTime

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Weekly trading session of an [Exchange](ATAS.DataFeedsCore.Exchange.md), in exchange local time.

```
[DataContract]
public class WorkingTime : IEntity
```

**Inheritance**

 object

 WorkingTime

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

### WorkingTime()

 Creates a session from Monday 00:00 to Saturday 00:00.

```
public WorkingTime()
```

## Properties

### EndDay

 Day of the week on which the session closes; the session must not wrap past Saturday.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "EndDay")]
public DayOfWeek EndDay { get; set; }
```

#### Property Value

**DayOfWeek**

### EndTime

 Time of day at which the session closes.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "EndTime")]
public TimeSpan EndTime { get; set; }
```

#### Property Value

**TimeSpan**

### EntityType

 Always [WorkingTime](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_WorkingTime).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### Exchange

 [Code](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_Code) of the exchange the session belongs to.

```
[DataMember]
[Browsable(false)]
public string Exchange { get; set; }
```

#### Property Value

**string**

### StartDay

 Day of the week on which the session opens.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "StartDay")]
public DayOfWeek StartDay { get; set; }
```

#### Property Value

**DayOfWeek**

### StartTime

 Time of day at which the session opens.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "StartTime")]
public TimeSpan StartTime { get; set; }
```

#### Property Value

**TimeSpan**

## Methods

### Clone()

 Creates a copy of the session days and times; [Exchange](ATAS.DataFeedsCore.WorkingTime.md#ATAS_DataFeedsCore_WorkingTime_Exchange) is not copied.

```
public WorkingTime Clone()
```

#### Returns

**[WorkingTime](ATAS.DataFeedsCore.WorkingTime.md)**

 The new session.

### IsWorkingTime(DateTime)

 Checks whether a time is inside the session; both bounds are inclusive.

```
public bool IsWorkingTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 Exchange local time; only its day of week and time of day are used.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the time is inside the session.

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.WorkingTime.md#ATAS_DataFeedsCore_WorkingTime_PropertyChanged).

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

 Occurs when a session day or time changes.

```
 Added in ATAS 8.0.15.

```

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
