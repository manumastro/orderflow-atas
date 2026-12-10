<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ConnectionRefusalExtensions.html, scaricata il 2026-11-12 -->

# Class ConnectionRefusalExtensions

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Helpers that find a [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md) in a connection error.

```
 Added in ATAS 8.0.15.

```

```
public static class ConnectionRefusalExtensions
```

**Inheritance**

 object

 ConnectionRefusalExtensions

## Methods

### FindConnectionRefusal(Exception?)

 The [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md) itself or the one the error wraps, so a message shown to the user
can come from the refusal rather than from the wrapper. Null when there is none.

```
public static ConnectionRefusedException? FindConnectionRefusal(this Exception? error)
```

#### Parameters

**`error` Exception**

#### Returns

**[ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md)**

### IsConnectionRefusal(Exception?)

 Checks whether the error is or wraps a [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md), also inside an System.AggregateException.

```
public static bool IsConnectionRefusal(this Exception? error)
```

#### Parameters

**`error` Exception**

 The error; may be [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when a refusal is found.

### TryGetConnectionRefusal(Exception?, out ConnectionRefusalReason)

 Finds the [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md) in the error or in its inner exceptions
(a connect failure is usually rethrown through a task and may arrive wrapped).

```
public static bool TryGetConnectionRefusal(this Exception? error, out ConnectionRefusalReason reason)
```

#### Parameters

**`error` Exception**

**`reason` [ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)**

#### Returns

**bool**
