<!-- Fonte: https://docs.atas.net/api/Utils.Common.Collections.Synchronized.html, scaricata il 2026-11-12 -->

# Namespace Utils.Common.Collections.Synchronized

### Classes

**[SyncDictionary](Utils.Common.Collections.Synchronized.SyncDictionary-2.md)**

 A dictionary whose individual operations lock on [SyncRoot](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_SyncRoot), so single calls are safe from several threads.
Compound operations are not atomic unless the caller locks on [SyncRoot](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_SyncRoot); [GetOrAdd(TKey, Func)](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_GetOrAdd__0_System_Func__0__1__),
[TryAdd(TKey, TValue)](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_TryAdd__0__1_) and [TryGetAndRemove(TKey)](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_TryGetAndRemove__0_) cover the common cases. [Cache](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_Cache) is an array snapshot of the values
that is rebuilt lazily after every modification.

**[SyncList](Utils.Common.Collections.Synchronized.SyncList-1.md)**

 A list whose individual operations lock on `SyncRoot`, so single calls are safe from several threads.
Compound operations (check-then-act, enumeration) are not atomic: lock on `SyncRoot` around them,
or read `Cache`, an array snapshot that is rebuilt lazily after every modification.

### Interfaces

**[ICachedCollection](Utils.Common.Collections.Synchronized.ICachedCollection-1.md)**

 A synchronized collection that also exposes an array snapshot of its items, for reading or enumerating
while other threads may modify the collection.
