<!-- Fonte: https://docs.atas.net/api/Utils.Common.PerfCounter.html, scaricata il 2026-11-12 -->

# Struct PerfCounter

**Namespace**
Utils.[Common](Utils.Common.md)

**Assembly**
Utils.Common.dll

 A measurement started by [Measure(string)](Utils.Common.PerformanceDiagnoser.md#Utils_Common_PerformanceDiagnoser_Measure_System_String_): the time between its creation and
[Dispose()](Utils.Common.PerfCounter.md#Utils_Common_PerfCounter_Dispose) is recorded under its name. Use it in a `using` statement.

```
public readonly ref struct PerfCounter
```

## Constructors

### PerfCounter(PerformanceDiagnoser, string)

 Starts a measurement now.

```
public PerfCounter(PerformanceDiagnoser diagnoser, string name)
```

#### Parameters

**`diagnoser` [PerformanceDiagnoser](Utils.Common.PerformanceDiagnoser.md)**

 The diagnoser that receives the result.

**`name` string**

 The name the duration is recorded under.

## Properties

### Default

 An empty measurement that records nothing, for when no diagnoser is available.

```
public static PerfCounter Default { get; }
```

#### Property Value

**[PerfCounter](Utils.Common.PerfCounter.md)**

## Methods

### Dispose()

 Ends the measurement and records the elapsed milliseconds in the diagnoser if it is enabled.
Does nothing for [Default](Utils.Common.PerfCounter.md#Utils_Common_PerfCounter_Default).

```
public void Dispose()
```
