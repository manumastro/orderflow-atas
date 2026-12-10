<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PortfolioViewer.html, scaricata il 2026-11-12 -->

# Class PortfolioViewer

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a portfolio viewer used in the application.

```
public class PortfolioViewer
```

**Inheritance**

 object

 PortfolioViewer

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

### PortfolioViewer()

```
public PortfolioViewer()
```

## Properties

### AccountId

 Gets or sets the account ID associated with the portfolio viewer.

```
[Browsable(false)]
public string? AccountId { get; set; }
```

#### Property Value

**string**

### Id

 Gets or sets the ID of the portfolio viewer.

```
[Browsable(false)]
public long Id { get; set; }
```

#### Property Value

**long**

### IsDeleted

 Gets or sets a value indicating whether the portfolio viewer is marked as deleted.

```
[Browsable(false)]
public bool IsDeleted { get; set; }
```

#### Property Value

**bool**

### Portfolio

 Gets or sets the portfolio associated with the portfolio viewer.

```
public Portfolio? Portfolio { get; set; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

### ProcessedTime

 Gets or sets the time when the portfolio viewer was last processed.

```
[Browsable(false)]
public DateTime? ProcessedTime { get; set; }
```

#### Property Value

**DateTime?**

### User

 Gets or sets the user associated with the portfolio viewer.

```
public User? User { get; set; }
```

#### Property Value

**[User](ATAS.DataFeedsCore.User.md)**

### UserId

 Gets or sets the ID of the user associated with the portfolio viewer.

```
[Browsable(false)]
public long UserId { get; set; }
```

#### Property Value

**long**

## Methods

### Clone()

 Creates a new instance of the [PortfolioViewer](ATAS.DataFeedsCore.PortfolioViewer.md) class that is a shallow copy of the current instance.

```
public PortfolioViewer Clone()
```

#### Returns

**[PortfolioViewer](ATAS.DataFeedsCore.PortfolioViewer.md)**

 A shallow copy of the current instance.
