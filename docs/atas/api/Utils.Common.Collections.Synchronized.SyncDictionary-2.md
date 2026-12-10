<!-- Fonte: https://docs.atas.net/api/Utils.Common.Collections.Synchronized.SyncDictionary-2.html, scaricata il 2026-11-12 -->

# Class SyncDictionary

**Namespace**
Utils.[Common](Utils.Common.md).[Collections](Utils.Common.Collections.md).[Synchronized](Utils.Common.Collections.Synchronized.md)

**Assembly**
Utils.Common.dll

 A dictionary whose individual operations lock on [SyncRoot](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_SyncRoot), so single calls are safe from several threads.
Compound operations are not atomic unless the caller locks on [SyncRoot](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_SyncRoot); [GetOrAdd(TKey, Func)](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_GetOrAdd__0_System_Func__0__1__),
[TryAdd(TKey, TValue)](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_TryAdd__0__1_) and [TryGetAndRemove(TKey)](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_TryGetAndRemove__0_) cover the common cases. [Cache](Utils.Common.Collections.Synchronized.SyncDictionary-2.md#Utils_Common_Collections_Synchronized_SyncDictionary_2_Cache) is an array snapshot of the values
that is rebuilt lazily after every modification.

```
public class SyncDictionary where TKey : notnull
```

#### Type Parameters

**`TKey`**

 The type of the keys.

**`TValue`**

 The type of the values.

**Inheritance**

 object

 SyncDictionary<TKey, TValue>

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

### SyncDictionary()

 Creates an empty dictionary with the default key comparer.

```
public SyncDictionary()
```

### SyncDictionary(IEnumerable, Func)

 Creates a dictionary filled with the given values, each stored under the key computed by `getKey`.

```
public SyncDictionary(IEnumerable values, Func getKey)
```

#### Parameters

**`values` IEnumerable**

 The values to add.

**`getKey` Func**

 Returns the key of a value.

#### Exceptions

**ArgumentException**

 Two values have the same key.

### SyncDictionary(IEqualityComparer)

 Creates an empty dictionary with the given key comparer.

```
public SyncDictionary(IEqualityComparer keyComparer)
```

#### Parameters

**`keyComparer` IEqualityComparer**

 The comparer used to compare keys.

#### Exceptions

**ArgumentNullException**

 `keyComparer` is null.

### SyncDictionary(int)

 Creates an empty dictionary with the given initial capacity and the default key comparer.

```
public SyncDictionary(int capacity)
```

#### Parameters

**`capacity` int**

 The initial capacity.

### SyncDictionary(int, IEqualityComparer)

 Creates an empty dictionary with the given initial capacity and key comparer.

```
public SyncDictionary(int capacity, IEqualityComparer keyComparer)
```

#### Parameters

**`capacity` int**

 The initial capacity.

**`keyComparer` IEqualityComparer**

 The comparer used to compare keys.

#### Exceptions

**ArgumentNullException**

 `keyComparer` is null.

## Properties

### Cache

 A snapshot array of the values, safe to enumerate while other threads modify the dictionary.
The same array is returned until the next modification; do not change it.

```
public TValue[] Cache { get; }
```

#### Property Value

**TValue[]**

### Count

 Gets the number of elements contained in the System.Collections.Generic.ICollection<T>.

```
public int Count { get; }
```

#### Property Value

**int**

 The number of elements contained in the System.Collections.Generic.ICollection<T>.

### IsReadOnly

 Gets a value indicating whether the System.Collections.Generic.ICollection<T> is read-only.

```
public bool IsReadOnly { get; }
```

#### Property Value

**bool**

 true if the System.Collections.Generic.ICollection<T> is read-only; otherwise, false.

### this[TKey]

 Gets or sets the element with the specified key.

```
public TValue this[TKey key] { get; set; }
```

#### Parameters

**`key` TKey**

 The key of the element to get or set.

#### Property Value

**TValue**

 The element with the specified key.

#### Exceptions

**ArgumentNullException**

 `key` is null.

**KeyNotFoundException**

 The property is retrieved and `key` is not found.

**NotSupportedException**

 The property is set and the System.Collections.Generic.IDictionary<TKey, TValue> is read-only.

### Keys

 Gets an System.Collections.Generic.ICollection<T> containing the keys of the System.Collections.Generic.IDictionary<TKey, TValue>.

```
public ICollection Keys { get; }
```

#### Property Value

**ICollection**

 An System.Collections.Generic.ICollection<T> containing the keys of the object that implements System.Collections.Generic.IDictionary<TKey, TValue>.

### SyncRoot

 The object every operation of this dictionary locks on. Lock on it to make several calls atomic.

```
public object SyncRoot { get; }
```

#### Property Value

**object**

### Values

 Gets an System.Collections.Generic.ICollection<T> containing the values in the System.Collections.Generic.IDictionary<TKey, TValue>.

```
public ICollection Values { get; }
```

#### Property Value

**ICollection**

 An System.Collections.Generic.ICollection<T> containing the values in the object that implements System.Collections.Generic.IDictionary<TKey, TValue>.

## Methods

### Add(KeyValuePair)

 Adds an item to the System.Collections.Generic.ICollection<T>.

```
public void Add(KeyValuePair item)
```

#### Parameters

**`item` KeyValuePair**

 The object to add to the System.Collections.Generic.ICollection<T>.

#### Exceptions

**NotSupportedException**

 The System.Collections.Generic.ICollection<T> is read-only.

### Add(TKey, TValue)

 Adds an element with the provided key and value to the System.Collections.Generic.IDictionary<TKey, TValue>.

```
public void Add(TKey key, TValue value)
```

#### Parameters

**`key` TKey**

 The object to use as the key of the element to add.

**`value` TValue**

 The object to use as the value of the element to add.

#### Exceptions

**ArgumentNullException**

 `key` is null.

**ArgumentException**

 An element with the same key already exists in the System.Collections.Generic.IDictionary<TKey, TValue>.

**NotSupportedException**

 The System.Collections.Generic.IDictionary<TKey, TValue> is read-only.

### Clear()

 Removes all items from the System.Collections.Generic.ICollection<T>.

```
public void Clear()
```

#### Exceptions

**NotSupportedException**

 The System.Collections.Generic.ICollection<T> is read-only.

### Contains(KeyValuePair)

 Determines whether the System.Collections.Generic.ICollection<T> contains a specific value.

```
public bool Contains(KeyValuePair item)
```

#### Parameters

**`item` KeyValuePair**

 The object to locate in the System.Collections.Generic.ICollection<T>.

#### Returns

**bool**

 true if `item` is found in the System.Collections.Generic.ICollection<T>; otherwise, false.

### ContainsKey(TKey)

 Determines whether the System.Collections.Generic.IDictionary<TKey, TValue> contains an element with the specified key.

```
public bool ContainsKey(TKey key)
```

#### Parameters

**`key` TKey**

 The key to locate in the System.Collections.Generic.IDictionary<TKey, TValue>.

#### Returns

**bool**

 true if the System.Collections.Generic.IDictionary<TKey, TValue> contains an element with the key; otherwise, false.

#### Exceptions

**ArgumentNullException**

 `key` is null.

### CopyTo(KeyValuePair[], int)

 Copies the elements of the System.Collections.Generic.ICollection<T> to an System.Array, starting at a particular System.Array index.

```
public void CopyTo(KeyValuePair[] array, int arrayIndex)
```

#### Parameters

**`array` KeyValuePair[]**

 The one-dimensional System.Array that is the destination of the elements copied from System.Collections.Generic.ICollection<T>. The System.Array must have zero-based indexing.

**`arrayIndex` int**

 The zero-based index in `array` at which copying begins.

#### Exceptions

**ArgumentNullException**

 `array` is null.

**ArgumentOutOfRangeException**

 `arrayIndex` is less than 0.

**ArgumentException**

 The number of elements in the source System.Collections.Generic.ICollection<T> is greater than the available space from `arrayIndex` to the end of the destination `array`.

### GetEnumerator()

 Returns an enumerator that iterates through the collection.

```
public IEnumerator> GetEnumerator()
```

#### Returns

**IEnumerator>**

 A System.Collections.Generic.IEnumerator<T> that can be used to iterate through the collection.

### GetOrAdd(TKey, Func)

 Returns the value stored under the key or, if there is none, creates it with `create` and adds it,
atomically under the dictionary lock.

```
public TValue GetOrAdd(TKey key, Func create)
```

#### Parameters

**`key` TKey**

 The key of the value.

**`create` Func**

 Creates the value for a missing key; called under the lock.

#### Returns

**TValue**

 The existing or the created value.

### GetOrAdd(TKey, Func, out bool)

 Returns the value stored under the key or, if there is none, creates it with `create` and adds it.
The lookup, the creation and the addition run under one lock, so concurrent callers never create two values for one key;
`create` blocks every other caller of this dictionary while it runs; it must not wait for threads that use the dictionary.

Added in ATAS 8.0.15.

```
public TValue GetOrAdd(TKey key, Func create, out bool isNew)
```

#### Parameters

**`key` TKey**

 The key of the value.

**`create` Func**

 Creates the value for a missing key. Its exception propagates and nothing is added.

**`isNew` bool**

 true if the value was created by this call; false if it already existed.

#### Returns

**TValue**

 The existing or the created value.

### Remove(KeyValuePair)

 Removes the first occurrence of a specific object from the System.Collections.Generic.ICollection<T>.

```
public bool Remove(KeyValuePair item)
```

#### Parameters

**`item` KeyValuePair**

 The object to remove from the System.Collections.Generic.ICollection<T>.

#### Returns

**bool**

 true if `item` was successfully removed from the System.Collections.Generic.ICollection<T>; otherwise, false. This method also returns false if `item` is not found in the original System.Collections.Generic.ICollection<T>.

#### Exceptions

**NotSupportedException**

 The System.Collections.Generic.ICollection<T> is read-only.

### Remove(TKey)

 Removes the element with the specified key from the System.Collections.Generic.IDictionary<TKey, TValue>.

```
public bool Remove(TKey key)
```

#### Parameters

**`key` TKey**

 The key of the element to remove.

#### Returns

**bool**

 true if the element is successfully removed; otherwise, false. This method also returns false if `key` was not found in the original System.Collections.Generic.IDictionary<TKey, TValue>.

#### Exceptions

**ArgumentNullException**

 `key` is null.

**NotSupportedException**

 The System.Collections.Generic.IDictionary<TKey, TValue> is read-only.

### Remove(TKey, out TValue)

 Removes the element with the specified key and returns its value.

```
public bool Remove(TKey key, out TValue value)
```

#### Parameters

**`key` TKey**

 The key of the element to remove.

**`value` TValue**

 The removed value, or the default value of `TValue` if the key was not found.

#### Returns

**bool**

 true if the element was found and removed; otherwise, false.

### TryAdd(TKey, TValue)

 Adds the value if the key is not present yet; an existing value is left unchanged.

```
public bool TryAdd(TKey key, TValue value)
```

#### Parameters

**`key` TKey**

 The key of the element to add.

**`value` TValue**

 The value to add.

#### Returns

**bool**

 true if the value was added; false if the key already exists.

### TryGetAndRemove(TKey)

 Removes the element with the specified key and returns its value.

Added in ATAS 8.0.15.

```
public TValue? TryGetAndRemove(TKey key)
```

#### Parameters

**`key` TKey**

 The key of the element to remove.

#### Returns

**TValue**

 The removed value, or the default value of `TValue` if the key was not found.

### TryGetValue(TKey)

 Gets the value associated with the specified key.

Added in ATAS 8.0.15.

```
public TValue? TryGetValue(TKey key)
```

#### Parameters

**`key` TKey**

 The key whose value to get.

#### Returns

**TValue**

 The value, or the default value of `TValue` if the key is not found;
for value types a missing key cannot be told from a stored default.

### TryGetValue(TKey, out TValue?)

 Gets the value associated with the specified key.

Added in ATAS 8.0.15.

```
public bool TryGetValue(TKey key, out TValue? value)
```

#### Parameters

**`key` TKey**

 The key whose value to get.

**`value` TValue**

 When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the `value` parameter. This parameter is passed uninitialized.

#### Returns

**bool**

 true if the object that implements System.Collections.Generic.IDictionary<TKey, TValue> contains an element with the specified key; otherwise, false.

#### Exceptions

**ArgumentNullException**

 `key` is null.
