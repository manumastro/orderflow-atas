<!-- Fonte: https://docs.atas.net/api/Utils.Common.Network.MovingAverage.html, scaricata il 2026-11-12 -->

# Class MovingAverage

**Namespace**
Utils.[Common](Utils.Common.md).[Network](Utils.Common.Network.md)

**Assembly**
Utils.Common.dll

 Moving average calculator. Calculates average value of all given items
Safe to use in cross-thread environment

```
public class MovingAverage
```

**Inheritance**

 object

 MovingAverage

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### MovingAverage(TimeSpan)

 Creates an empty set that keeps the values added within the last `interval`.

```
public MovingAverage(TimeSpan interval)
```

#### Parameters

**`interval` TimeSpan**

 The length of the time window; older values are dropped on the next call of any method.

## Methods

### GetAverage()

 Returns an average of all items

```
public double GetAverage()
```

#### Returns

**double**

 The average of the values.

#### Remarks

 Covers the values added within the interval; 0 when there are none.

### GetHistory()

 Returns an array of all records in the interval

```
public (long Timestamp, int Value)[] GetHistory()
```

#### Returns

**(long Timestamp, int Value)[]**

 The records with their timestamps.

#### Remarks

 The records are in the order they were added; `Timestamp` is a System.Diagnostics.Stopwatch.GetTimestamp() value
(ticks of System.Diagnostics.Stopwatch.Frequency), not a date. The array is a copy.

### GetMax()

 Get maximum value in the set

```
public int GetMax()
```

#### Returns

**int**

 The largest value.

#### Remarks

 Covers the values added within the interval; 0 when there are none.

### GetSum()

 Returns the sum of the values added within the interval; 0 when there are none.

```
public int GetSum()
```

#### Returns

**int**

 The sum of the values.

#### Exceptions

**OverflowException**

 The sum exceeds the range of int.

### Update(int)

 Adds value to the set with current timestamp

```
public void Update(int value)
```

#### Parameters

**`value` int**

 The value to add.
