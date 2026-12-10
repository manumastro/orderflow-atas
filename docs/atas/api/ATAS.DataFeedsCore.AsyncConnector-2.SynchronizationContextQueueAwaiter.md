<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextQueueAwaiter.html, scaricata il 2026-11-12 -->

# Struct AsyncConnector.SynchronizationContextQueueAwaiter

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Custom awaiter to control continuation execution on the `ConnectorSynchronizationContext`
This awaiter always passes the continuation to the connector's queue

```
public readonly struct AsyncConnector.SynchronizationContextQueueAwaiter
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### SynchronizationContextQueueAwaiter(SynchronizationContext)

 Initializes the awaiter of a context.

```
public SynchronizationContextQueueAwaiter(SynchronizationContext context)
```

#### Parameters

**`context` SynchronizationContext**

 The context to continue on.

## Properties

### IsCompleted

 Always [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool): the continuation is always queued, also on the connector's thread.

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
