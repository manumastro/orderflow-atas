<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.Chart.ChartStrategy.html, scaricata il 2026-11-12 -->

# Class ChartStrategy

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md).[Chart](ATAS.Strategies.Chart.md)

**Assembly**
ATAS.Strategies.dll

 Represents an abstract class for a chart strategy that extends the functionality of an [Indicator](ATAS.Indicators.Indicator.md) and implements the [IChartStrategy](ATAS.Strategies.Chart.IChartStrategy.md) and [ILoggerSource](Utils.Common.Logging.ILoggerSource.md) interfaces.

```
public abstract class ChartStrategy : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider, IChartStrategy, IStrategy, ILoggerSource
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 ChartStrategy

**Implements**

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

 [IPropertiesEditorOwner](ATAS.Indicators.IPropertiesEditorOwner.md)

 [IMarketTimeProvider](ATAS.Indicators.IMarketTimeProvider.md)

 [IChartStrategy](ATAS.Strategies.Chart.IChartStrategy.md)

 [IStrategy](ATAS.Strategies.IStrategy.md)

 [ILoggerSource](Utils.Common.Logging.ILoggerSource.md)

**Inherited Members**

 [Indicator.IsNewSession(int)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IsNewSession_System_Int32_)

 [Indicator.IsNewWeek(int)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IsNewWeek_System_Int32_)

 [Indicator.IsNewMonth(int)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IsNewMonth_System_Int32_)

 [Indicator.AddText(string, string, bool, int, decimal, Color, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Decimal_System_Drawing_Color_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [Indicator.AddText(string, string, bool, int, decimal, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Decimal_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [Indicator.DoActionInGuiThread(Action)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_DoActionInGuiThread_System_Action_)

 [Indicator.OnSupportsCalculationTimeFrameChanged()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OnSupportsCalculationTimeFrameChanged)

 [Indicator.OnValuationChanged()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OnValuationChanged)

 [Indicator.GetMarketDepthSnapshot()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_GetMarketDepthSnapshot)

 [Indicator.AddText(string, string, bool, int, int, int, int, Color, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Int32_System_Int32_System_Int32_System_Drawing_Color_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [Indicator.RefreshData()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_RefreshData)

 [Indicator.OnApplyDefaultColors()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OnApplyDefaultColors)

 [Indicator.Category](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_Category)

 [Indicator.InstrumentInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_InstrumentInfo)

 [Indicator.TradingManager](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_TradingManager)

 [Indicator.PlatformSettings](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_PlatformSettings)

 [Indicator.MarketDepthInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_MarketDepthInfo)

 [Indicator.ChartInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_ChartInfo)

 [Indicator.TradingStatisticsProvider](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_TradingStatisticsProvider)

 [Indicator.OptionsDataProvider](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OptionsDataProvider)

 [Indicator.CandlesDataProvider](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CandlesDataProvider)

 [Indicator.InstrumentMarketDataProvider](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_InstrumentMarketDataProvider)

 [Indicator.IgnoreHistoryScale](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IgnoreHistoryScale)

 [Indicator.CalculationTimeFrame](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CalculationTimeFrame)

 [Indicator.CalculationTimeFrameSmoothing](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CalculationTimeFrameSmoothing)

 [Indicator.ChartArea](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_ChartArea)

 [Indicator.MouseLocationInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_MouseLocationInfo)

 [Indicator.FirstVisibleBarNumber](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_FirstVisibleBarNumber)

 [Indicator.LastVisibleBarNumber](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_LastVisibleBarNumber)

 [Indicator.VisibleBarsCount](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_VisibleBarsCount)

 [Indicator.CumulativeDomAsks](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CumulativeDomAsks)

 [Indicator.CumulativeDomBids](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CumulativeDomBids)

 [Indicator.Instrument](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_Instrument)

 [Indicator.TickSize](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_TickSize)

 [Indicator.DataPath](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_DataPath)

 [Indicator.ValueAreaPercent](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_ValueAreaPercent)

 [Indicator.ChartType](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_ChartType)

 [Indicator.TimeFrame](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_TimeFrame)

 [Indicator.StringFormat](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_StringFormat)

 [ExtendedIndicator.TryGetService(out T)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_TryGetService__1___0__)

 [ExtendedIndicator.OnPortfolioChanged(Portfolio)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnPortfolioChanged_ATAS_DataFeedsCore_Portfolio_)

 [ExtendedIndicator.OnPortfolioSelected(Portfolio)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnPortfolioSelected_ATAS_DataFeedsCore_Portfolio_)

 [ExtendedIndicator.OnPositionChanged(Position)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnPositionChanged_ATAS_DataFeedsCore_Position_)

 [ExtendedIndicator.OnNewOrder(Order)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnNewOrder_ATAS_DataFeedsCore_Order_)

 [ExtendedIndicator.OnOrderChanged(Order)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderChanged_ATAS_DataFeedsCore_Order_)

 [ExtendedIndicator.OnOrderRegisterFailed(Order, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderRegisterFailed_ATAS_DataFeedsCore_Order_System_String_)

 [ExtendedIndicator.OnOrderCancelFailed(Order, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderCancelFailed_ATAS_DataFeedsCore_Order_System_String_)

 [ExtendedIndicator.OnOrderModifyFailed(Order, Order, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderModifyFailed_ATAS_DataFeedsCore_Order_ATAS_DataFeedsCore_Order_System_String_)

 [ExtendedIndicator.Draw(RenderContext, DrawingLayouts)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Draw_OFT_Rendering_Context_RenderContext_ATAS_Indicators_DrawingLayouts_)

 [ExtendedIndicator.OnRender(RenderContext, DrawingLayouts)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnRender_OFT_Rendering_Context_RenderContext_ATAS_Indicators_DrawingLayouts_)

 [ExtendedIndicator.SubscribeToDrawingEvents(DrawingLayouts)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SubscribeToDrawingEvents_ATAS_Indicators_DrawingLayouts_)

 [ExtendedIndicator.RedrawChart(RedrawArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_RedrawChart_ATAS_Indicators_RedrawArg_)

 [ExtendedIndicator.AddAlert(string, string, string, Color, Color)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AddAlert_System_String_System_String_System_String_System_Windows_Media_Color_System_Windows_Media_Color_)

 [ExtendedIndicator.AddAlert(string, string, string, Color, Color, DateTime)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AddAlert_System_String_System_String_System_String_System_Windows_Media_Color_System_Windows_Media_Color_System_DateTime_)

 [ExtendedIndicator.AddAlert(string, string, string, Color, Color, bool)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AddAlert_System_String_System_String_System_String_System_Windows_Media_Color_System_Windows_Media_Color_System_Boolean_)

 [ExtendedIndicator.AddAlert(string, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AddAlert_System_String_System_String_)

 [ExtendedIndicator.AddText(string, string, bool, int, decimal, int, int, Color, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Decimal_System_Int32_System_Int32_System_Drawing_Color_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [ExtendedIndicator.AddHorizontalLineTillTouch(LineTillTouch)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AddHorizontalLineTillTouch_ATAS_Indicators_Drawing_LineTillTouch_)

 [ExtendedIndicator.RemoveHorizontalLineTillTouchAt(int)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_RemoveHorizontalLineTillTouchAt_System_Int32_)

 [ExtendedIndicator.ReplaceHorizontalLineTillTouch(int, LineTillTouch)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_ReplaceHorizontalLineTillTouch_System_Int32_ATAS_Indicators_Drawing_LineTillTouch_)

 [ExtendedIndicator.ClearHorizontalLinesTillTouch()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_ClearHorizontalLinesTillTouch)

 [ExtendedIndicator.RecalculateValues()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_RecalculateValues)

 [ExtendedIndicator.GetCandle(int)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetCandle_System_Int32_)

 [ExtendedIndicator.Calculate(int, decimal)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Calculate_System_Int32_System_Decimal_)

 [ExtendedIndicator.Dispose()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Dispose)

 [ExtendedIndicator.OnNewTrades(IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnNewTrades_System_Collections_Generic_IEnumerable_ATAS_Indicators_MarketDataArg__)

 [ExtendedIndicator.OnNewTrade(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnNewTrade_ATAS_Indicators_MarketDataArg_)

 [ExtendedIndicator.MarketDepthsChanged(IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketDepthsChanged_System_Collections_Generic_IEnumerable_ATAS_Indicators_MarketDataArg__)

 [ExtendedIndicator.MarketDepthChanged(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketDepthChanged_ATAS_Indicators_MarketDataArg_)

 [ExtendedIndicator.OnCumulativeTrade(CumulativeTrade)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnCumulativeTrade_ATAS_Indicators_CumulativeTrade_)

 [ExtendedIndicator.OnUpdateCumulativeTrade(CumulativeTrade)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnUpdateCumulativeTrade_ATAS_Indicators_CumulativeTrade_)

 [ExtendedIndicator.OnCumulativeTradesResponse(CumulativeTradesRequest, IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnCumulativeTradesResponse_ATAS_Indicators_CumulativeTradesRequest_System_Collections_Generic_IEnumerable_ATAS_Indicators_CumulativeTrade__)

 [ExtendedIndicator.RequestForCumulativeTrades(CumulativeTradesRequest)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_RequestForCumulativeTrades_ATAS_Indicators_CumulativeTradesRequest_)

 [ExtendedIndicator.OnVisibleChanged()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnVisibleChanged)

 [ExtendedIndicator.OnFixedProfilesResponse(IndicatorCandle, FixedProfilePeriods)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnFixedProfilesResponse_ATAS_Indicators_IndicatorCandle_ATAS_Indicators_FixedProfilePeriods_)

 [ExtendedIndicator.OnFixedProfilesResponse(IndicatorCandle, IndicatorCandle, FixedProfilePeriods)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnFixedProfilesResponse_ATAS_Indicators_IndicatorCandle_ATAS_Indicators_IndicatorCandle_ATAS_Indicators_FixedProfilePeriods_)

 [ExtendedIndicator.GetFixedProfile(FixedProfileRequest)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetFixedProfile_ATAS_Indicators_FixedProfileRequest_)

 [ExtendedIndicator.RequestFixedProfileAsync(FixedProfileRequest)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_RequestFixedProfileAsync_ATAS_Indicators_FixedProfileRequest_)

 [ExtendedIndicator.SubscribeMarketByOrderData()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SubscribeMarketByOrderData)

 [ExtendedIndicator.GetTradesCache(TimeSpan)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetTradesCache_System_TimeSpan_)

 [ExtendedIndicator.GetMarketByOrdersCache(TimeSpan)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetMarketByOrdersCache_System_TimeSpan_)

 [ExtendedIndicator.GetMarketByOrdersWithTradesCache(TimeSpan)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetMarketByOrdersWithTradesCache_System_TimeSpan_)

 [ExtendedIndicator.OnMarketByOrdersChanged(IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnMarketByOrdersChanged_System_Collections_Generic_IEnumerable_ATAS_DataFeedsCore_MarketByOrder__)

 [ExtendedIndicator.ApplyDefaultColors()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_ApplyDefaultColors)

 [ExtendedIndicator.SubscribeToTimer(TimeSpan, Action)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SubscribeToTimer_System_TimeSpan_System_Action_)

 [ExtendedIndicator.UnsubscribeFromTimer(TimeSpan, Action)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_UnsubscribeFromTimer_System_TimeSpan_System_Action_)

 [ExtendedIndicator.AlertsEnabled](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_AlertsEnabled)

 [ExtendedIndicator.FullScreenMode](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_FullScreenMode)

 [ExtendedIndicator.DenyToChangePanel](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_DenyToChangePanel)

 [ExtendedIndicator.SupportsCalculationTimeFrame](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SupportsCalculationTimeFrame)

 [ExtendedIndicator.SupportsCalculationTimeFrameSmoothing](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SupportsCalculationTimeFrameSmoothing)

 [ExtendedIndicator.DrawAbovePrice](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_DrawAbovePrice)

 [ExtendedIndicator.EnableCustomDrawing](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_EnableCustomDrawing)

 [ExtendedIndicator.IsLoading](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_IsLoading)

 [ExtendedIndicator.ShowDescription](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_ShowDescription)

 [ExtendedIndicator.Container](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Container)

 [ExtendedIndicator.DataProvider](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_DataProvider)

 [ExtendedIndicator.Storage](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Storage)

 [ExtendedIndicator.HorizontalLinesTillTouch](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_HorizontalLinesTillTouch)

 [ExtendedIndicator.TrendLines](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_TrendLines)

 [ExtendedIndicator.Rectangles](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Rectangles)

 [ExtendedIndicator.Labels](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Labels)

 [ExtendedIndicator.MarketByOrders](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketByOrders)

 [ExtendedIndicator.MarketTime](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketTime)

 [ExtendedIndicator.UtcTime](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_UtcTime)

 [BaseIndicator.MaxCustomNameLength](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_MaxCustomNameLength)

 [BaseIndicator.UsedIndicators](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_UsedIndicators)

 [BaseIndicator.MeasurePerformance(string)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_MeasurePerformance_System_String_)

 [BaseIndicator.OnInitialize()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnInitialize)

 [BaseIndicator.OnRecalculate()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnRecalculate)

 [BaseIndicator.OnFinishRecalculate()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnFinishRecalculate)

 [BaseIndicator.OnCalculate(int, decimal)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnCalculate_System_Int32_System_Decimal_)

 [BaseIndicator.Add(Indicator)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Add_ATAS_Indicators_Indicator_)

 [BaseIndicator.Clear()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Clear)

 [BaseIndicator.OnSourceChanged()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnSourceChanged)

 [BaseIndicator.OnPropertiesEditorChanged(IPropertiesEditor, IPropertiesEditor)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnPropertiesEditorChanged_ATAS_Indicators_IPropertiesEditor_ATAS_Indicators_IPropertiesEditor_)

 [BaseIndicator.RaisePropertyChanged(string)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_RaisePropertyChanged_System_String_)

 [BaseIndicator.RaisePropertyChanged(object, PropertyChangedEventArgs)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_RaisePropertyChanged_System_Object_System_ComponentModel_PropertyChangedEventArgs_)

 [BaseIndicator.RaisePanelPropertyChanged(string)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_RaisePanelPropertyChanged_System_String_)

 [BaseIndicator.RaiseBarValueChanged(int)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_RaiseBarValueChanged_System_Int32_)

 [BaseIndicator.OnDispose()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnDispose)

 [BaseIndicator.ToString()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ToString)

 [BaseIndicator.PerformanceDiagnoser](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PerformanceDiagnoser)

 [BaseIndicator.UseProfiling](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_UseProfiling)

 [BaseIndicator.PropertiesEditor](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PropertiesEditor)

 [BaseIndicator.Name](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Name)

 [BaseIndicator.CustomName](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_CustomName)

 [BaseIndicator.IsDisposed](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_IsDisposed)

 [BaseIndicator.DataSeries](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_DataSeries)

 [BaseIndicator.SupportsExtendedSeries](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_SupportsExtendedSeries)

 [BaseIndicator.LineSeries](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_LineSeries)

 [BaseIndicator.Panel](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Panel)

 [BaseIndicator.IsVerticalIndicator](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_IsVerticalIndicator)

 [BaseIndicator.UseCandles](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_UseCandles)

 [BaseIndicator.ExternalCalculation](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalCalculation)

 [BaseIndicator.CurrentBar](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_CurrentBar)

 [BaseIndicator.SourceDataSeries](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_SourceDataSeries)

 [BaseIndicator.this[int]](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Item_System_Int32_)

 [BaseIndicator.ExternalCalculateBarRequested](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalCalculateBarRequested)

 [BaseIndicator.ExternalRecalculateRequested](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalRecalculateRequested)

 [BaseIndicator.PropertyChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PropertyChanged)

 [BaseIndicator.PanelPropertyChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PanelPropertyChanged)

 [BaseIndicator.BarValueChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_BarValueChanged)

 [ChartObject.ProcessMouseClick(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseClick_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseWheel(int)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseWheel_System_Int32_)

 [ChartObject.ProcessMouseDown(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseDown_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseUp(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseUp_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseMove(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseMove_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseDoubleClick(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseDoubleClick_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.GetCursor(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_GetCursor_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessKeyDown(KeyEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessKeyDown_System_Windows_Input_KeyEventArgs_)

 [ChartObject.ProcessKeyUp(KeyEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessKeyUp_System_Windows_Input_KeyEventArgs_)

 [ChartObject.LockedOnChanged()](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_LockedOnChanged)

 [ChartObject.Visible](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Visible)

 [ChartObject.Locked](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Locked)

 [ChartObject.AllowedInteraction](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_AllowedInteraction)

 [TrackedPropertyBase.SetProperty(ref TProperty, TProperty, Action, Func, string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_SetProperty__1___0____0_System_Action_System_Func___0_System_Boolean__System_String_)

 [TrackedPropertyBase.SetTrackedProperty(ref TProperty, TProperty, Action, string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_SetTrackedProperty__1___0____0_System_Action_System_String__System_String_)

 [TrackedPropertyBase.OnChangeProperty(string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_OnChangeProperty_System_String_)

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

### ChartStrategy(bool)

 Protected constructor for the [ChartStrategy](ATAS.Strategies.Chart.ChartStrategy.md) class.

```
protected ChartStrategy(bool useCandles = false)
```

#### Parameters

**`useCandles` bool**

 A boolean value indicating whether candles are used.

## Properties

### AveragePrice

 Gets the average price of the strategy's trades.

```
[Browsable(false)]
public decimal AveragePrice { get; }
```

#### Property Value

**decimal**

### BestAsk

 Gets the best ask market data associated with this chart strategy.

Added in ATAS 8.0.15.

```
[Browsable(false)]
public MarketDataArg BestAsk { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### BestBid

 Gets the best bid market data associated with this chart strategy.

Added in ATAS 8.0.15.

```
[Browsable(false)]
public MarketDataArg BestBid { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### ChildLoggerSources

 Gets the log sources that belong to the strategy in the logging settings tree.

Added in ATAS 8.0.15.

```
[Browsable(false)]
public ICachedCollection ChildLoggerSources { get; }
```

#### Property Value

**[ICachedCollection](Utils.Common.Collections.Synchronized.ICachedCollection-1.md)**

### ClosedPnL

 Gets the closed profit and loss of the strategy.

```
[Browsable(false)]
public decimal ClosedPnL { get; }
```

#### Property Value

**decimal**

### Connector

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public IDataFeedConnector Connector { get; set; }
```

#### Property Value

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

#### Remarks

 Chart strategies are never given a connector: the host leaves this property
[null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) and the strategy works with the chart data it is attached to.
Only ATM strategies get a value here, and it is the `StrategyDataFeed` wrapper -
never a raw connector - so market-data subscriptions and security search throw
System.NotSupportedException there as well.

### CurrentPosition

 Gets the current position volume of the strategy.

```
[Browsable(false)]
public decimal CurrentPosition { get; }
```

#### Property Value

**decimal**

### IsActivated

 Gets a value indicating whether the strategy is running ([Started](ATAS.Strategies.StrategyStates.md#ATAS_Strategies_StrategyStates_Started)).

```
[Browsable(false)]
public bool IsActivated { get; }
```

#### Property Value

**bool**

### LoggerId

 Gets or sets the identifier of the strategy in the platform logging settings.

```
[Browsable(false)]
public Guid LoggerId { get; set; }
```

#### Property Value

**Guid**

### LoggerName

 Gets or sets the name the strategy writes its log messages under.

Added in ATAS 8.0.15.

```
[Browsable(false)]
public string LoggerName { get; set; }
```

#### Property Value

**string**

### LoggingLevel

 Gets or sets the lowest level of the messages the strategy writes to the log.

```
[Browsable(false)]
public LoggingLevel LoggingLevel { get; set; }
```

#### Property Value

**[LoggingLevel](Utils.Common.Logging.LoggingLevel.md)**

### MyTrades

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public IEnumerable MyTrades { get; }
```

#### Property Value

**IEnumerable**

### OpenPnL

 Gets the open profit and loss of the strategy.

```
[Browsable(false)]
public decimal OpenPnL { get; }
```

#### Property Value

**decimal**

### Orders

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public IEnumerable Orders { get; }
```

#### Property Value

**IEnumerable**

### ParentLoggerSource

 Gets or sets the log source the strategy belongs to in the logging settings tree.

Added in ATAS 8.0.15.

```
[Browsable(false)]
public ILoggerSource ParentLoggerSource { get; set; }
```

#### Property Value

**[ILoggerSource](Utils.Common.Logging.ILoggerSource.md)**

### Portfolio

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public Portfolio Portfolio { get; set; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

#### Remarks

 This property does not support setting. Attempting to set this property will throw a System.NotSupportedException.

#### Exceptions

**NotSupportedException**

### Security

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public Security Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

#### Remarks

 This property does not support setting. Attempting to set this property will throw a System.NotSupportedException.

#### Exceptions

**NotSupportedException**

### State

 Gets the current state of the strategy.

```
[Browsable(false)]
public StrategyStates State { get; protected set; }
```

#### Property Value

**[StrategyStates](ATAS.Strategies.StrategyStates.md)**

### TPlusLimit

 Gets or sets the T+ limits for the strategy.

```
[Browsable(false)]
public TPlusLimits? TPlusLimit { get; set; }
```

#### Property Value

**[TPlusLimits](ATAS.DataFeedsCore.TPlusLimits.md)?**

#### Remarks

 This property does not support setting. Attempting to set this property will throw a System.NotSupportedException.

#### Exceptions

**NotSupportedException**

## Methods

### CanProcess(int)

 Determines if the strategy can process data for the specified bar.

```
protected virtual bool CanProcess(int bar)
```

#### Parameters

**`bar` int**

 The index of the current bar.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the strategy can process data for the specified bar, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) otherwise.

### CancelOrder(Order)

 Added in ATAS 8.0.15.

```
public void CancelOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be canceled.

### CancelOrderAsync(Order)

 Added in ATAS 8.0.15.

```
public Task CancelOrderAsync(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be canceled.

#### Returns

**Task**

### ModifyOrder(Order, Order)

 Added in ATAS 8.0.15.

```
public void ModifyOrder(Order order, Order newOrder)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be modified.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The new order with updated parameters.

### ModifyOrderAsync(Order, Order)

 Added in ATAS 8.0.15.

```
public Task ModifyOrderAsync(Order order, Order newOrder)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be modified.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The new order with updated parameters.

#### Returns

**Task**

### OnBestBidAskChanged(MarketDataArg)

 Added in ATAS 8.0.15.

```
protected override void OnBestBidAskChanged(MarketDataArg depth)
```

#### Parameters

**`depth` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

 The [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the market depth data.

### OnContainerChanged(IIndicatorContainer)

 Added in ATAS 8.0.15.

```
protected override void OnContainerChanged(IIndicatorContainer container)
```

#### Parameters

**`container` [IIndicatorContainer](ATAS.Indicators.IIndicatorContainer.md)**

 The new value of the [IIndicatorContainer](ATAS.Indicators.IIndicatorContainer.md) that the indicator is attached to.

### OnCurrentPositionChanged()

 Method called when the volume of the current position changes.

```
protected virtual void OnCurrentPositionChanged()
```

### OnDataProviderChanged(IIndicatorDataProvider, IIndicatorDataProvider)

 Added in ATAS 8.0.15.

```
protected override void OnDataProviderChanged(IIndicatorDataProvider oldDataProvider, IIndicatorDataProvider newDataProvider)
```

#### Parameters

**`oldDataProvider` [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 The old [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md) value.

**`newDataProvider` [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 The new [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md) value.

### OnNewMyTrade(MyTrade)

 Added in ATAS 8.0.15.

```
protected override void OnNewMyTrade(MyTrade myTrade)
```

#### Parameters

**`myTrade` [MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 The new trade executed by the indicator's own strategy.

### OnStarted()

 Method called when the strategy is started.

```
protected virtual void OnStarted()
```

### OnStopped()

 Method called when the strategy is stopped.

```
protected virtual void OnStopped()
```

### OnStopping()

 Method called when the strategy is stopping.

```
protected virtual void OnStopping()
```

### OnSuspended()

 Method called when the strategy is suspended.

```
protected virtual void OnSuspended()
```

### OpenOrder(Order)

 Added in ATAS 8.0.15.

```
public void OpenOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be opened.

### OpenOrderAsync(Order)

 Added in ATAS 8.0.15.

```
public Task OpenOrderAsync(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be opened.

#### Returns

**Task**

### RaiseShowNotification(string, string, LoggingLevel)

 Raises a notification message with the specified `message`, `title` (optional), and logging level `level`.
If the `title` is not provided, the name of the strategy is used as the title.
Depending on the logging level, the message is logged using the corresponding logging method (Info, Warning, or Error).
Finally, the ShowNotification event is raised to notify subscribers about the notification.

Added in ATAS 8.0.15.

```
protected void RaiseShowNotification(string message, string title = null, LoggingLevel level = LoggingLevel.Info)
```

#### Parameters

**`message` string**

 The notification message.

**`title` string**

 The title of the notification (optional).

**`level` [LoggingLevel](Utils.Common.Logging.LoggingLevel.md)**

 The logging level of the notification (defaults to Info).

### SetProperty(ref TValue, TValue, string, Action)

 Sets the value of a property `propertyName` to `newValue`.
If the new value is different from the current value, the property is updated and a PropertyChanged event is raised.
Additionally, if an onChanged action is provided, it will be invoked with the old and new values after the property has been updated.
Returns [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the property was updated, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) otherwise.

Added in ATAS 8.0.15.

```
protected bool SetProperty(ref TValue storage, TValue newValue, string propertyName, Action onChanged = null)
```

#### Parameters

**`storage` TValue**

 A reference to the property value.

**`newValue` TValue**

 The new value to be set.

**`propertyName` string**

 The name of the property.

**`onChanged` Action**

 An optional action to be invoked when the property value changes.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the property was updated, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) otherwise.

#### Type Parameters

**`TValue`**

 The type of the property value.

### ShrinkPrice(decimal)

 Rounds the given price `price` to the nearest tick size of the security and returns the result.

```
protected decimal ShrinkPrice(decimal price)
```

#### Parameters

**`price` decimal**

 The price value to be rounded.

#### Returns

**decimal**

 The rounded price value.

### Start()

 Starts the strategy without waiting for it; use [StartAsync()](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_StartAsync) instead.

```
[Obsolete("Use StartAsync instead.")]
public void Start()
```

### StartAsync()

 Added in ATAS 8.0.15.

```
public Task StartAsync()
```

#### Returns

**Task**

### Stop()

 Stops the strategy without waiting for it; use [StopAsync()](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_StopAsync) instead.

```
[Obsolete("Use StopAsync instead.")]
public void Stop()
```

### StopAsync()

 Added in ATAS 8.0.15.

```
public Task StopAsync()
```

#### Returns

**Task**

### StopWithNotification(string)

 Added in ATAS 8.0.15.

```
[Obsolete("Use StopAsync instead.")]
public void StopWithNotification(string message)
```

#### Parameters

**`message` string**

 The message to be displayed as a notification.

### StopWithNotificationAsync(string)

 Shows a warning notification with the message and stops the strategy. Does nothing for a stopped strategy.

Added in ATAS 8.0.15.

```
public Task StopWithNotificationAsync(string message)
```

#### Parameters

**`message` string**

 The text of the notification.

#### Returns

**Task**

 A task that completes when the strategy is stopped.

### Suspend()

 Suspends the strategy without waiting for it; use [SuspendAsync()](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_SuspendAsync) instead.

```
[Obsolete("Use SuspendAsync instead.")]
public void Suspend()
```

### SuspendAsync()

 Suspends a running strategy: calls [OnStopping()](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_OnStopping), moves it to [Suspended](ATAS.Strategies.StrategyStates.md#ATAS_Strategies_StrategyStates_Suspended),
then calls [OnSuspended()](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_OnSuspended) and [OnStopped()](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_OnStopped). Does nothing for a stopped strategy.

Added in ATAS 8.0.15.

```
public Task SuspendAsync()
```

#### Returns

**Task**

 A task that completes when the strategy is suspended.

## Events

### LoggerSettingsChanged

 Occurs when [LoggerName](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_LoggerName) or [LoggingLevel](ATAS.Strategies.Chart.ChartStrategy.md#ATAS_Strategies_Chart_ChartStrategy_LoggingLevel) changes.

```
public event Action LoggerSettingsChanged
```

#### Event Type

**Action**

### ShowNotification

 Occurs when the strategy needs to show a notification or alert.

```
public event EventHandler ShowNotification
```

#### Event Type

**EventHandler**

### StateChanged

 Occurs when the state of the strategy changes.

```
public event EventHandler StateChanged
```

#### Event Type

**EventHandler**
