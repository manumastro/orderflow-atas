<!-- Fonte: https://docs.atas.net/api/Utils.Common.PerformanceDiagnoser.html, scaricata il 2026-11-12 -->

# Class PerformanceDiagnoser

**Namespace**
Utils.[Common](Utils.Common.md)

**Assembly**
Utils.Common.dll

 Allows to track performance time of critical methods

Stores all execution times for a [Interval](Utils.Common.PerformanceDiagnoser.md#Utils_Common_PerformanceDiagnoser_Interval)

```
public class PerformanceDiagnoser
```

**Inheritance**

 object

 PerformanceDiagnoser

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

### PerformanceDiagnoser(Action?)

 Creates a disabled diagnoser.

Added in ATAS 8.0.15.

```
public PerformanceDiagnoser(Action? slowActionCallback = null)
```

#### Parameters

**`slowActionCallback` Action**

 Called with the measurement name and its duration in milliseconds when a measurement
exceeds [SlowTimeThreshold](Utils.Common.PerformanceDiagnoser.md#Utils_Common_PerformanceDiagnoser_SlowTimeThreshold); runs on the thread that ends the measurement. Null for no callback.

## Properties

### Counters

 Gets list of all tracked objects

```
public ConcurrentDictionary Counters { get; }
```

#### Property Value

**ConcurrentDictionary**

### Enabled

 Whether measurements are recorded; false by default, so a new instance records nothing until it is enabled.
Disabling clears [Counters](Utils.Common.PerformanceDiagnoser.md#Utils_Common_PerformanceDiagnoser_Counters).

```
public bool Enabled { get; set; }
```

#### Property Value

**bool**

### Interval

 How long to track the history

```
public TimeSpan Interval { get; set; }
```

#### Property Value

**TimeSpan**

### SlowTimeThreshold

 Gets or sets time in milliseconds when to fire callback

If some of measurements will exceed this value

Use 0 to disable callbacks

```
public int SlowTimeThreshold { get; set; }
```

#### Property Value

**int**

## Methods

### Measure(string)

 Returns lightweight tracker object. This object must be used in `using` clause

```
public PerfCounter Measure(string caller)
```

#### Parameters

**`caller` string**

#### Returns

**[PerfCounter](Utils.Common.PerfCounter.md)**
