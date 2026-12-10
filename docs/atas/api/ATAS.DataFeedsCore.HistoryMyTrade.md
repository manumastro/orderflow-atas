<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.HistoryMyTrade.html, scaricata il 2026-11-12 -->

# Class HistoryMyTrade

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a historical trade record.

```
public class HistoryMyTrade
```

**Inheritance**

 object

 HistoryMyTrade

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.IsLong(HistoryMyTrade)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_IsLong_ATAS_DataFeedsCore_HistoryMyTrade_)

 [Extensions.IsReplay(HistoryMyTrade)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_IsReplay_ATAS_DataFeedsCore_HistoryMyTrade_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### HistoryMyTrade()

```
public HistoryMyTrade()
```

## Properties

### AccountID

 Gets or sets the account ID associated with the historical trade.

```
public string? AccountID { get; set; }
```

#### Property Value

**string**

### ClosePrice

 Gets or sets the close price of the historical trade.

```
public decimal ClosePrice { get; set; }
```

#### Property Value

**decimal**

### CloseTime

 Gets or sets the close time of the historical trade.

```
public DateTime CloseTime { get; set; }
```

#### Property Value

**DateTime**

### CloseVolume

 Gets or sets the close volume of the historical trade.

```
public decimal CloseVolume { get; set; }
```

#### Property Value

**decimal**

### Comment

 Gets or sets the comment associated with the historical trade.

```
public string Comment { get; set; }
```

#### Property Value

**string**

### Commission

 Gets or sets the commission associated with the historical trade.

```
public decimal? Commission { get; set; }
```

#### Property Value

**decimal?**

### EnterTrade

 Gets or sets the enter trade associated with the historical trade.

```
public MyTrade EnterTrade { get; set; }
```

#### Property Value

**[MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

### EnterTradeId

 Gets or sets the ID of the trade that opened the position.
Not a LinqToDB column: the legacy SQLite storage has no such field, and the file cache
persists the property through an explicit registry configuration instead.

Added in ATAS 8.0.15.

```
public string? EnterTradeId { get; set; }
```

#### Property Value

**string**

### ExitTrade

 Gets or sets the exit trade associated with the historical trade.

```
public MyTrade ExitTrade { get; set; }
```

#### Property Value

**[MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

### ExitTradeId

 Gets or sets the ID of the trade that closed the position.
Not a LinqToDB column: see [EnterTradeId](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_EnterTradeId).

Added in ATAS 8.0.15.

```
public string? ExitTradeId { get; set; }
```

#### Property Value

**string**

### Id

 Gets or sets the unique identifier of the historical trade.

```
public long Id { get; set; }
```

#### Property Value

**long**

### IsComplete

 Gets whether both the opening and the closing part of the trade are known: open and close prices and times are all non-default.

```
public bool IsComplete { get; }
```

#### Property Value

**bool**

### MissingDataCase

 Indicates what part of the trade is missing

```
public MissingDataCases MissingDataCase { get; set; }
```

#### Property Value

**[MissingDataCases](ATAS.DataFeedsCore.MissingDataCases.md)**

### OpenPrice

 Gets or sets the open price of the historical trade.

```
public decimal OpenPrice { get; set; }
```

#### Property Value

**decimal**

### OpenTime

 Gets or sets the open time of the historical trade.

```
public DateTime OpenTime { get; set; }
```

#### Property Value

**DateTime**

### OpenVolume

 Gets or sets the open volume of the historical trade.

```
public decimal OpenVolume { get; set; }
```

#### Property Value

**decimal**

### Playbooks

 Gets or sets the trading journal playbooks the trade is assigned to. Empty by default.

Added in ATAS 8.0.15.

```
[DataMember]
[LocalizedCategory(typeof(Strings), "Common")]
[LocalizedDisplayName(typeof(Strings), "Playbooks")]
public List Playbooks { get; set; }
```

#### Property Value

**List**

### PnL

 Gets or sets the profit and loss (PnL) of the historical trade.

```
public decimal PnL { get; set; }
```

#### Property Value

**decimal**

### Portfolio

 Gets or sets the portfolio object associated with the historical trade.

```
public Portfolio? Portfolio { get; set; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

### PricePnL

 Gets or sets the PnL in price units of the historical trade.

```
public decimal PricePnL { get; set; }
```

#### Property Value

**decimal**

### Reviewed

 Gets or sets the reviewed flag of the trade. Stored with the trade record; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default.

Added in ATAS 8.0.15.

```
public bool Reviewed { get; set; }
```

#### Property Value

**bool**

### ScreenshotLink

 Gets or sets the screenshot link associated with the historical trade.
Not a LinqToDB column: the legacy SQLite storage has no such field (importing an old cache
would fail with "no such column"), the file cache persists the property through
`HistoryMyTradesFileCacheRegistry` instead.

Not in ATAS 8.0.15 yet: available from the next version.

```
public string? ScreenshotLink { get; set; }
```

#### Property Value

**string**

### Security

 Gets or sets the security object associated with the historical trade.

```
public Security? Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### SecurityCode

 Gets or sets the security code associated with the historical trade.

```
public string? SecurityCode { get; set; }
```

#### Property Value

**string**

### SecurityId

 Gets or sets the security ID associated with the historical trade.

```
public string? SecurityId { get; set; }
```

#### Property Value

**string**

### TicksPnL

 Gets or sets the PnL in ticks of the historical trade.

```
public decimal TicksPnL { get; set; }
```

#### Property Value

**decimal**

## Methods

### Clone()

 Creates a shallow copy of the trade record. [Reviewed](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_Reviewed), [Playbooks](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_Playbooks) and [MissingDataCase](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_MissingDataCase) are not copied.

```
public HistoryMyTrade Clone()
```

#### Returns

**[HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)**

 The copy.

### OnPropertyChanged(string)

 Raises the [PropertyChanged](ATAS.DataFeedsCore.HistoryMyTrade.md#ATAS_DataFeedsCore_HistoryMyTrade_PropertyChanged) event for a specific property.

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the property that changed.

### ToString()

 Returns a short description for logs: the opening direction, security ID, open and close prices and the absolute open volume.

```
public override string ToString()
```

#### Returns

**string**

 The description, or `Empty HistoryMyTrade` when neither the enter nor the exit trade is set.

## Events

### PropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
