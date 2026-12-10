<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.SecurityFilter.html, scaricata il 2026-11-12 -->

# Class SecurityFilter

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Criteria of a security search request sent to a connector (`SearchSecurities`). Each connector uses the fields it supports;
empty strings and zero values mean that the criterion is not set.

```
public class SecurityFilter
```

**Inheritance**

 object

 SecurityFilter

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

### SecurityFilter()

```
public SecurityFilter()
```

## Properties

### Code

 Gets or sets the security code (symbol) in the connector's format.

```
public string Code { get; set; }
```

#### Property Value

**string**

### ContractCode

 Gets or sets the contract code from the ATAS instrument catalog.

```
public string ContractCode { get; set; }
```

#### Property Value

**string**

### ContractExchange

 Gets or sets the exchange code of the contract in the ATAS instrument catalog.

```
public string ContractExchange { get; set; }
```

#### Property Value

**string**

### ContractId

 Gets or sets the identifier of the contract in the ATAS instrument catalog; 0 when not set.

```
public long ContractId { get; set; }
```

#### Property Value

**long**

### Exchange

 Gets or sets the exchange code in the connector's format.

```
public string Exchange { get; set; }
```

#### Property Value

**string**

### Expiration

 Gets or sets the expiration date of the requested contract (for futures); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when not set.

```
public DateTime? Expiration { get; set; }
```

#### Property Value

**DateTime?**

### Id

 Gets or sets the security ID ([SecurityId](ATAS.DataFeedsCore.Security.md#ATAS_DataFeedsCore_Security_SecurityId)).

```
public string Id { get; set; }
```

#### Property Value

**string**

### RequestId

 Gets or sets the identifier of the search request; when it is 0, the connector assigns a new one when the search starts.

```
public long RequestId { get; set; }
```

#### Property Value

**long**

### Type

 Gets or sets the security type.

```
public SecType Type { get; set; }
```

#### Property Value

**[SecType](ATAS.DataFeedsCore.SecType.md)**

## Methods

### ToString()

 Returns the set criteria for logs, for example `Request:0000002A Code:NQZ5 Exchange:CME`.

```
public override string ToString()
```

#### Returns

**string**

 The description.
