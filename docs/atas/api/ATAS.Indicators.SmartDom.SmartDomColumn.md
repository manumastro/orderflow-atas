<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.SmartDom.SmartDomColumn.html, scaricata il 2026-11-12 -->

# Class SmartDomColumn

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[SmartDom](ATAS.Indicators.SmartDom.md)

**Assembly**
ATAS.Indicators.dll

 Base class of a SmartDOM column written in a custom assembly. Derive from it, mark the class with
[SmartDomColumnAttribute](ATAS.Indicators.SmartDom.SmartDomColumnAttribute.md), give it a public parameterless constructor and override
[OnDrawCell(RenderContext, SmartDomCell)](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnDrawCell_OFT_Rendering_Context_RenderContext_ATAS_Indicators_SmartDom_SmartDomCell_); the other hooks are optional.

Not in ATAS 8.0.15 yet: available from the next version.

```
[Obfuscation(Feature = "renaming", ApplyToMembers = true, Exclude = true)]
public abstract class SmartDomColumn
```

**Inheritance**

 object

 SmartDomColumn

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Remarks

The platform never calls one column instance concurrently: data callbacks, the timer and the drawing are
serialized, so the column needs no locks for its own fields. Data callbacks are delivered on a platform
thread shortly after the data arrives (in arrival order), never on the thread of the data feed.

Public read/write properties are the column settings: they are shown in the column settings (use
`[Display]` for names, groups and order, `[Browsable(false)]` to hide one) and saved with the
workspace. [OnSettingsChanged()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnSettingsChanged) is called after the user changed them.

If an override throws, the platform logs the exception, releases the instance ([OnDispose()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnDispose)) and shows
the error in the column header; changing one of the column settings or loading the layout again starts a new
instance with the saved settings.

## Constructors

### SmartDomColumn()

 Initializes the column. The platform creates it with its parameterless constructor; the column is attached to
its SmartDOM afterwards, so do not use the platform services here.

```
protected SmartDomColumn()
```

## Properties

### Context

 The SmartDOM the column is shown in. Available from [OnInitialize()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnInitialize) on.

```
protected ISmartDomColumnContext Context { get; }
```

#### Property Value

**[ISmartDomColumnContext](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md)**

#### Exceptions

**InvalidOperationException**

 The column is not attached to a SmartDOM yet.

### IsAttached

 True once the column is attached to a SmartDOM ([Context](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_Context) is available).

```
protected bool IsAttached { get; }
```

#### Property Value

**bool**

## Methods

### OnBestBidAskChanged(MarketDataArg)

 The best bid or the best ask changed ([DataType](ATAS.Indicators.MarketDataArg.md#ATAS_Indicators_MarketDataArg_DataType) tells which).

```
protected virtual void OnBestBidAskChanged(MarketDataArg bestPrice)
```

#### Parameters

**`bestPrice` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### OnCellClick(SmartDomCell, RenderControlMouseEventArgs)

 The user clicked a cell of the column. Return `true` if the column handled the click (the SmartDOM
then shows no context menu for a right click).

```
protected virtual bool OnCellClick(SmartDomCell cell, RenderControlMouseEventArgs e)
```

#### Parameters

**`cell` [SmartDomCell](ATAS.Indicators.SmartDom.SmartDomCell.md)**

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

#### Returns

**bool**

### OnDispose()

 The platform stops using this instance: the column was removed from the SmartDOM or its layout was replaced, the
SmartDOM was closed (also when the workspace is switched or the platform exits), the column was stopped by an error,
the tariff no longer allows custom columns, its settings were replaced as a whole, or the assembly was reloaded.
Called exactly once for every instance whose constructor completed, even if [OnInitialize()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnInitialize) was not
reached or threw. Release what the column created (timers, files, subscriptions to your own services, native
resources) here; no other method is called afterwards. An exception thrown here is logged and ignored.

```
protected virtual void OnDispose()
```

### OnDrawCell(RenderContext, SmartDomCell)

 Draws one cell. The platform has already filled the cell with the column background; draw the content
within [Bounds](ATAS.Indicators.SmartDom.SmartDomCell.md#ATAS_Indicators_SmartDom_SmartDomCell_Bounds). Called for every visible row of every frame — keep it cheap.

```
protected abstract void OnDrawCell(RenderContext context, SmartDomCell cell)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`cell` [SmartDomCell](ATAS.Indicators.SmartDom.SmartDomCell.md)**

### OnDrawColumn(RenderContext, Rectangle)

 Called once per frame before the cells are drawn, with the rectangle of the whole column (header included).
Use it for drawings that span several rows.

```
protected virtual void OnDrawColumn(RenderContext context, Rectangle bounds)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`bounds` Rectangle**

### OnDrawHeader(RenderContext, Rectangle, string)

 Draws the column header. The default implementation fills the header with the standard header background
and draws `text` (the header set by the user) in its center.

```
protected virtual void OnDrawHeader(RenderContext context, Rectangle bounds, string text)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`bounds` Rectangle**

**`text` string**

### OnInitialize()

 Called when the column is attached to a SmartDOM (normally once per instance), after its saved settings were
restored. [Context](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_Context) is available from here on.

```
protected virtual void OnInitialize()
```

### OnInstrumentChanged()

 Called after the SmartDOM switched to another instrument: reset the accumulated data here.

```
protected virtual void OnInstrumentChanged()
```

### OnMarketDepthChanged(IReadOnlyList)

 Changed order book levels ([DataType](ATAS.Indicators.MarketDataArg.md#ATAS_Indicators_MarketDataArg_DataType) is [Bid](ATAS.Indicators.MarketDataType.md#ATAS_Indicators_MarketDataType_Bid) or
[Ask](ATAS.Indicators.MarketDataType.md#ATAS_Indicators_MarketDataType_Ask); a zero volume removes the level). The current book is available through
[GetBidVolume(decimal)](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md#ATAS_Indicators_SmartDom_ISmartDomColumnContext_GetBidVolume_System_Decimal_), [GetAskVolume(decimal)](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md#ATAS_Indicators_SmartDom_ISmartDomColumnContext_GetAskVolume_System_Decimal_) and
[GetDepth(bool)](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md#ATAS_Indicators_SmartDom_ISmartDomColumnContext_GetDepth_System_Boolean_).

```
protected virtual void OnMarketDepthChanged(IReadOnlyList levels)
```

#### Parameters

**`levels` IReadOnlyList**

### OnNewTrades(IReadOnlyList)

 New trades of the instrument, oldest first. Do not keep the list: it belongs to this call.

```
protected virtual void OnNewTrades(IReadOnlyList trades)
```

#### Parameters

**`trades` IReadOnlyList**

### OnSettingsChanged()

 Called after the column settings changed (and once after [OnInitialize()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnInitialize)).

```
protected virtual void OnSettingsChanged()
```

### OnTimer()

 Called about ten times per second while the SmartDOM is visible.

```
protected virtual void OnTimer()
```
