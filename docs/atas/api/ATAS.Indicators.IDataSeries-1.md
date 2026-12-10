<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IDataSeries-1.html, scaricata il 2026-11-12 -->

# Interface IDataSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for typed data series, providing essential properties and methods.

```
public interface IDataSeries : IDataSeries, INotifyPanelPropertyChanged
```

#### Type Parameters

**`T`**

**Inherited Members**

 [IDataSeries.Clear()](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_Clear)

 [IDataSeries.Id](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_Id)

 [IDataSeries.RenderId](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_RenderId)

 [IDataSeries.Type](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_Type)

 [IDataSeries.Name](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_Name)

 [IDataSeries.DescriptionKey](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_DescriptionKey)

 [IDataSeries.Count](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_Count)

 [IDataSeries.IsHidden](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_IsHidden)

 [IDataSeries.IsVisible](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_IsVisible)

 [IDataSeries.DrawAbovePrice](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_DrawAbovePrice)

 [IDataSeries.UseMinimizedModeIfEnabled](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_UseMinimizedModeIfEnabled)

 [IDataSeries.ValueCurrency](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_ValueCurrency)

 [IDataSeries.IgnoredByAlerts](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_IgnoredByAlerts)

 [IDataSeries.ResetAlertsOnNewBar](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_ResetAlertsOnNewBar)

 [IDataSeries.ShowTooltip](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_ShowTooltip)

 [IDataSeries.ShowNameOnMouseOver](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_ShowNameOnMouseOver)

 [IDataSeries.Changed](ATAS.Indicators.IDataSeries.md#ATAS_Indicators_IDataSeries_Changed)

 [INotifyPanelPropertyChanged.PanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md#ATAS_Indicators_INotifyPanelPropertyChanged_PanelPropertyChanged)

**Extension Methods**

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### this[int]

 Gets or sets the element at the specified index.

```
T this[int index] { get; set; }
```

#### Parameters

**`index` int**

 must be a non-negative integer.

#### Property Value

**T**

 An element of type T at the specified index.
