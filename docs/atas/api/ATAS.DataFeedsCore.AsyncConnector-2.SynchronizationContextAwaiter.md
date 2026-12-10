<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextAwaiter.html, scaricata il 2026-11-12 -->

# Struct AsyncConnector.SynchronizationContextAwaiter

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Custom awaiter to control continuation execution on the `ConnectorSynchronizationContext`

```
public readonly struct AsyncConnector.SynchronizationContextAwaiter
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### SynchronizationContextAwaiter(SynchronizationContext)

 Initializes the awaiter of a context.

```
public SynchronizationContextAwaiter(SynchronizationContext context)
```

#### Parameters

**`context` SynchronizationContext**

 The context to continue on.

## Properties

### IsCompleted

 Whether the caller already runs on the context: then the code after the `await` continues at once.

```
public bool IsCompleted { get; }
```

#### Property Value

**bool**

## Methods

### GetResult()

 Ends the `await`; there is no result.

```
public void GetResult()
```

### OnCompleted(Action)

 Posts the continuation to the context.

```
public void OnCompleted(Action continuation)
```

#### Parameters

**`continuation` Action**

 The code after the `await`.
