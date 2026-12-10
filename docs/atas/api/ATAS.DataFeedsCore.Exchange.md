<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Exchange.html, scaricata il 2026-11-12 -->

# Class Exchange

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Exchange with its time zone and weekly trading sessions; used to convert data feed times
and to find session, week and month boundaries.

```
[DataContract]
public class Exchange : IEntity, IKnowSession
```

**Inheritance**

 object

 Exchange

**Implements**

 [IEntity](ATAS.DataFeedsCore.IEntity.md)

 [IKnowSession](ATAS.DataFeedsCore.IKnowSession.md)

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

### Exchange()

 Creates an exchange with one default session (Monday 00:00 to Saturday 00:00).

```
public Exchange()
```

## Properties

### Code

 Unique code of the exchange record; the key other entities refer to.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "Code")]
public string Code { get; set; }
```

#### Property Value

**string**

### ConvertTradeTimeToLocal

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the times passed to the session methods are already in exchange local time;
[false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when they are in UTC and are converted with [TimeZoneInfo](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_TimeZoneInfo) first.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "ConvertTradeTimeToLocal")]
public bool ConvertTradeTimeToLocal { get; set; }
```

#### Property Value

**bool**

### Country

 Country of the exchange.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "Country")]
public string Country { get; set; }
```

#### Property Value

**string**

### EntityType

 Always [Exchange](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_Exchange).

```
[Browsable(false)]
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### ExchangeCode

 Code of the exchange as it is known to the data feed (stored in the `Exchange` column); may differ from [Code](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_Code).

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "ExchangeCode")]
public string ExchangeCode { get; set; }
```

#### Property Value

**string**

### FirstDayOfWeek

 First day of the week used by [IsNewWeek(DateTime, DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsNewWeek_System_DateTime_System_DateTime_).

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "FirstDayOfWeek")]
public DayOfWeek FirstDayOfWeek { get; set; }
```

#### Property Value

**DayOfWeek**

### IsSystemExchange

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) for an exchange that comes from the instruments registry; such an exchange cannot be edited by the user.

```
[Browsable(false)]
public bool IsSystemExchange { get; set; }
```

#### Property Value

**bool**

### Name

 Display name of the exchange; also returned by [ToString()](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_ToString).

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "Name")]
public string Name { get; set; }
```

#### Property Value

**string**

### TimeZone

 System identifier of the exchange time zone; kept in sync with [TimeZoneInfo](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_TimeZoneInfo).
Setting an identifier the system does not know throws System.TimeZoneNotFoundException.

```
[DataMember]
[Browsable(false)]
public string? TimeZone { get; set; }
```

#### Property Value

**string**

### TimeZoneInfo

 Time zone in which [WorkingTimes](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_WorkingTimes) are defined; kept in sync with [TimeZone](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_TimeZone).

```
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "TimeZone")]
public TimeZoneInfo? TimeZoneInfo { get; set; }
```

#### Property Value

**TimeZoneInfo**

### WorkingTimes

 Weekly trading sessions of the exchange, in exchange local time. A new instance contains one default session.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "WorkingTimes")]
public List WorkingTimes { get; set; }
```

#### Property Value

**List**

## Methods

### Clone()

 Creates a copy of the exchange with copies of its sessions; [IsSystemExchange](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsSystemExchange) is not copied.

```
public Exchange Clone()
```

#### Returns

**[Exchange](ATAS.DataFeedsCore.Exchange.md)**

 The new exchange.

### GetNextSessionOpen(DateTime)

 Finds the start of the next session that opens at or after a time.

```
public DateTime? GetNextSessionOpen(DateTime time)
```

#### Parameters

**`time` DateTime**

 Time in UTC, or in exchange local time when [ConvertTradeTimeToLocal](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_ConvertTradeTimeToLocal) is set.

#### Returns

**DateTime?**

 The session start in the same time base as `time`, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when there are no sessions
or `time` is within 7 days of System.DateTime.MaxValue.

### GetPreviousSessionClose(DateTime)

 Finds the end of the last session that closed at or before a time.

```
public DateTime? GetPreviousSessionClose(DateTime time)
```

#### Parameters

**`time` DateTime**

 Time in UTC, or in exchange local time when [ConvertTradeTimeToLocal](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_ConvertTradeTimeToLocal) is set.

#### Returns

**DateTime?**

 The session end in the same time base as `time`, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when there are no sessions
or `time` is within 7 days of System.DateTime.MinValue.

### GetWorkingDateTime(DateTime)

 Gets the start and end of the session that contains a time.

```
 Added in ATAS 8.0.15.

```

```
public Tuple? GetWorkingDateTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 Time in UTC, or in exchange local time when [ConvertTradeTimeToLocal](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_ConvertTradeTimeToLocal) is set.

#### Returns

**Tuple**

 Session start and end in the same time base as `time`, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the time is outside any session.

### GetWorkingTime(DateTime)

 Finds the session that contains a time.

```
 Added in ATAS 8.0.15.

```

```
public WorkingTime? GetWorkingTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 Time in UTC, or in exchange local time when [ConvertTradeTimeToLocal](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_ConvertTradeTimeToLocal) is set.

#### Returns

**[WorkingTime](ATAS.DataFeedsCore.WorkingTime.md)**

 The first matching entry of [WorkingTimes](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_WorkingTimes), or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the time is outside any session.

### IsNewMonth(DateTime, DateTime)

 Checks whether two times belong to different months.

```
public bool IsNewMonth(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 Previous time, in the same time base as for [IsWorkingTime(DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsWorkingTime_System_DateTime_).

**`newTime` DateTime**

 New time, in the same time base as for [IsWorkingTime(DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsWorkingTime_System_DateTime_).

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the month differs; the session end times are compared when both times are inside sessions,
otherwise (and always for MOEX exchanges) the times themselves.

### IsNewSession(DateTime, DateTime)

 Checks whether `newTime` starts a new trading session relative to `prevTime`.

```
public bool IsNewSession(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 Previous time, in the same time base as for [IsWorkingTime(DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsWorkingTime_System_DateTime_).

**`newTime` DateTime**

 New time, in the same time base as for [IsWorkingTime(DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsWorkingTime_System_DateTime_).

#### Returns

**bool**

 [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when `newTime` is outside any session; [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when `prevTime`
is outside any session, or the two times belong to different [WorkingTimes](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_WorkingTimes) entries or to the same weekday of different dates.

### IsNewWeek(DateTime, DateTime)

 Checks whether two times belong to different weeks, counted from [FirstDayOfWeek](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_FirstDayOfWeek).

```
public bool IsNewWeek(DateTime prevTime, DateTime newTime)
```

#### Parameters

**`prevTime` DateTime**

 Previous time, in the same time base as for [IsWorkingTime(DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsWorkingTime_System_DateTime_).

**`newTime` DateTime**

 New time, in the same time base as for [IsWorkingTime(DateTime)](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_IsWorkingTime_System_DateTime_).

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the week of year differs; the session start times are compared when both times are inside sessions,
otherwise the times themselves.

### IsWorkingTime(DateTime)

 Checks whether a time falls into one of the [WorkingTimes](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_WorkingTimes).

```
public bool IsWorkingTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 Time in UTC, or in exchange local time when [ConvertTradeTimeToLocal](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_ConvertTradeTimeToLocal) is set.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the time is inside a session.

### OnPropertyChanged(string)

 Raises [PropertyChanged](ATAS.DataFeedsCore.Exchange.md#ATAS_DataFeedsCore_Exchange_PropertyChanged).

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 Name of the changed property.

### ToLocalTime(DateTime)

 Converts a UTC time to exchange local time.

```
public DateTime ToLocalTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 UTC time; its System.DateTime.Kind is ignored.

#### Returns

**DateTime**

 Exchange local time with System.DateTimeKind.Unspecified kind.

### ToString()

 Returns a string that represents the current object.

```
public override string ToString()
```

#### Returns

**string**

 A string that represents the current object.

### ToUtcTime(DateTime)

 Converts an exchange local time to UTC.

```
public DateTime ToUtcTime(DateTime time)
```

#### Parameters

**`time` DateTime**

 Exchange local time; its System.DateTime.Kind is ignored.

#### Returns

**DateTime**

 UTC time with System.DateTimeKind.Unspecified kind.

### TrimToMinTradedRange(DateTime, DateTime)

 Trims a time range so that both ends lie inside trading sessions.

```
public (DateTime? MinTradedTime, DateTime? MaxTradedTime) TrimToMinTradedRange(DateTime from, DateTime to)
```

#### Parameters

**`from` DateTime**

 Range start; moved forward to the next session open when it is outside a session.

**`to` DateTime**

 Range end; moved back to the previous session close when it is outside a session.

#### Returns

**(DateTime? MinTradedTime, DateTime? MaxTradedTime)**

 The trimmed range, or both values [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when no traded time remains.

## Events

### PropertyChanged

 Occurs when a property shown in the exchange editor changes.

```
 Added in ATAS 8.0.15.

```

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
