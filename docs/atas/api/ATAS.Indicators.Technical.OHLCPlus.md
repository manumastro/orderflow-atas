<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.OHLCPlus.html, scaricata il 2026-11-12 -->

# Class OHLCPlus

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

 Added in ATAS 8.0.15.

```
[Display(ResourceType = typeof(Strings), Description = "OHLCPlusDescription")]
public class OHLCPlus : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 OHLCPlus

**Implements**

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

 [IPropertiesEditorOwner](ATAS.Indicators.IPropertiesEditorOwner.md)

 [IMarketTimeProvider](ATAS.Indicators.IMarketTimeProvider.md)

**Inherited Members**

 [Indicator.IsNewSession(int)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IsNewSession_System_Int32_)

 [Indicator.IsNewWeek(int)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IsNewWeek_System_Int32_)

 [Indicator.IsNewMonth(int)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_IsNewMonth_System_Int32_)

 [Indicator.AddText(string, string, bool, int, decimal, Color, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Decimal_System_Drawing_Color_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [Indicator.AddText(string, string, bool, int, decimal, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Decimal_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [Indicator.DoActionInGuiThread(Action)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_DoActionInGuiThread_System_Action_)

 [Indicator.OnDataProviderChanged(IIndicatorDataProvider, IIndicatorDataProvider)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OnDataProviderChanged_ATAS_Indicators_IIndicatorDataProvider_ATAS_Indicators_IIndicatorDataProvider_)

 [Indicator.OnSupportsCalculationTimeFrameChanged()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OnSupportsCalculationTimeFrameChanged)

 [Indicator.OnValuationChanged()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_OnValuationChanged)

 [Indicator.GetMarketDepthSnapshot()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_GetMarketDepthSnapshot)

 [Indicator.AddText(string, string, bool, int, int, int, int, Color, Color, Color, float, DrawingText.TextAlign, bool)](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_AddText_System_String_System_String_System_Boolean_System_Int32_System_Int32_System_Int32_System_Int32_System_Drawing_Color_System_Drawing_Color_System_Drawing_Color_System_Single_ATAS_Indicators_Drawing_DrawingText_TextAlign_System_Boolean_)

 [Indicator.RefreshData()](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_RefreshData)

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

 [ExtendedIndicator.OnContainerChanged(IIndicatorContainer)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnContainerChanged_ATAS_Indicators_IIndicatorContainer_)

 [ExtendedIndicator.TryGetService(out T)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_TryGetService__1___0__)

 [ExtendedIndicator.OnPortfolioChanged(Portfolio)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnPortfolioChanged_ATAS_DataFeedsCore_Portfolio_)

 [ExtendedIndicator.OnPortfolioSelected(Portfolio)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnPortfolioSelected_ATAS_DataFeedsCore_Portfolio_)

 [ExtendedIndicator.OnPositionChanged(Position)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnPositionChanged_ATAS_DataFeedsCore_Position_)

 [ExtendedIndicator.OnNewOrder(Order)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnNewOrder_ATAS_DataFeedsCore_Order_)

 [ExtendedIndicator.OnOrderChanged(Order)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderChanged_ATAS_DataFeedsCore_Order_)

 [ExtendedIndicator.OnNewMyTrade(MyTrade)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnNewMyTrade_ATAS_DataFeedsCore_MyTrade_)

 [ExtendedIndicator.OnOrderRegisterFailed(Order, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderRegisterFailed_ATAS_DataFeedsCore_Order_System_String_)

 [ExtendedIndicator.OnOrderCancelFailed(Order, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderCancelFailed_ATAS_DataFeedsCore_Order_System_String_)

 [ExtendedIndicator.OnOrderModifyFailed(Order, Order, string)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnOrderModifyFailed_ATAS_DataFeedsCore_Order_ATAS_DataFeedsCore_Order_System_String_)

 [ExtendedIndicator.Draw(RenderContext, DrawingLayouts)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_Draw_OFT_Rendering_Context_RenderContext_ATAS_Indicators_DrawingLayouts_)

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

 [ExtendedIndicator.OnBestBidAskChanged(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnBestBidAskChanged_ATAS_Indicators_MarketDataArg_)

 [ExtendedIndicator.MarketDepthsChanged(IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketDepthsChanged_System_Collections_Generic_IEnumerable_ATAS_Indicators_MarketDataArg__)

 [ExtendedIndicator.MarketDepthChanged(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketDepthChanged_ATAS_Indicators_MarketDataArg_)

 [ExtendedIndicator.OnCumulativeTrade(CumulativeTrade)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnCumulativeTrade_ATAS_Indicators_CumulativeTrade_)

 [ExtendedIndicator.OnUpdateCumulativeTrade(CumulativeTrade)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnUpdateCumulativeTrade_ATAS_Indicators_CumulativeTrade_)

 [ExtendedIndicator.OnCumulativeTradesResponse(CumulativeTradesRequest, IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnCumulativeTradesResponse_ATAS_Indicators_CumulativeTradesRequest_System_Collections_Generic_IEnumerable_ATAS_Indicators_CumulativeTrade__)

 [ExtendedIndicator.RequestForCumulativeTrades(CumulativeTradesRequest)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_RequestForCumulativeTrades_ATAS_Indicators_CumulativeTradesRequest_)

 [ExtendedIndicator.OnVisibleChanged()](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnVisibleChanged)

 [ExtendedIndicator.OnFixedProfilesResponse(IndicatorCandle, FixedProfilePeriods)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnFixedProfilesResponse_ATAS_Indicators_IndicatorCandle_ATAS_Indicators_FixedProfilePeriods_)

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

 [BaseIndicator.OnRecalculate()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnRecalculate)

 [BaseIndicator.OnFinishRecalculate()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnFinishRecalculate)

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

### OHLCPlus()

```
public OHLCPlus()
```

## Properties

### AutoUpdateLevels

```
[Display(ResourceType = typeof(Strings), GroupName = "Calculation", Name = "AutoUpdate", Description = "OhlcPlusAutoUpdateDescription", Order = 910)]
public bool AutoUpdateLevels { get; set; }
```

#### Property Value

**bool**

### ContractCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "BarClose", Order = 40)]
public LevelSettings ContractCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "Equilibrium", Order = 50)]
public LevelSettings ContractEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "BarHigh", Order = 20)]
public LevelSettings ContractHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "BarLow", Order = 30)]
public LevelSettings ContractLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "BarOpen", Order = 10)]
public LevelSettings ContractOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "POC", Order = 60)]
public LevelSettings ContractPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "VAH", Order = 70)]
public LevelSettings ContractVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "Contract", Name = "VAL", Order = 80)]
public LevelSettings ContractVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ContractVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "Contract", Order = 65)]
public LevelSettings ContractVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "BarClose", Order = 40)]
public LevelSettings DayCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "Equilibrium", Order = 50)]
public LevelSettings DayEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "BarHigh", Order = 20)]
public LevelSettings DayHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "BarLow", Order = 30)]
public LevelSettings DayLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "BarOpen", Order = 10)]
public LevelSettings DayOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "POC", Order = 60)]
public LevelSettings DayPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "VAH", Order = 70)]
public LevelSettings DayVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentDay", Name = "VAL", Order = 80)]
public LevelSettings DayVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### DayVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "CurrentDay", Order = 65)]
public LevelSettings DayVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "BarClose", Order = 40)]
public LevelSettings MonthCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "Equilibrium", Order = 50)]
public LevelSettings MonthEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "BarHigh", Order = 20)]
public LevelSettings MonthHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "BarLow", Order = 30)]
public LevelSettings MonthLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "BarOpen", Order = 10)]
public LevelSettings MonthOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "POC", Order = 60)]
public LevelSettings MonthPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "VAH", Order = 70)]
public LevelSettings MonthVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentMonth", Name = "VAL", Order = 80)]
public LevelSettings MonthVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### MonthVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "CurrentMonth", Order = 65)]
public LevelSettings MonthVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "BarClose", Order = 40)]
public LevelSettings PrevDayCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "Equilibrium", Order = 50)]
public LevelSettings PrevDayEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "BarHigh", Order = 20)]
public LevelSettings PrevDayHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "BarLow", Order = 30)]
public LevelSettings PrevDayLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "BarOpen", Order = 10)]
public LevelSettings PrevDayOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "POC", Order = 60)]
public LevelSettings PrevDayPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "VAH", Order = 70)]
public LevelSettings PrevDayVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousDay", Name = "VAL", Order = 80)]
public LevelSettings PrevDayVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevDayVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "PreviousDay", Order = 65)]
public LevelSettings PrevDayVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "BarClose", Order = 40)]
public LevelSettings PrevMonthCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "Equilibrium", Order = 50)]
public LevelSettings PrevMonthEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "BarHigh", Order = 20)]
public LevelSettings PrevMonthHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "BarLow", Order = 30)]
public LevelSettings PrevMonthLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "BarOpen", Order = 10)]
public LevelSettings PrevMonthOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "POC", Order = 60)]
public LevelSettings PrevMonthPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "VAH", Order = 70)]
public LevelSettings PrevMonthVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousMonth", Name = "VAL", Order = 80)]
public LevelSettings PrevMonthVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevMonthVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "PreviousMonth", Order = 65)]
public LevelSettings PrevMonthVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "BarClose", Order = 40)]
public LevelSettings PrevWeekCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "Equilibrium", Order = 50)]
public LevelSettings PrevWeekEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "BarHigh", Order = 20)]
public LevelSettings PrevWeekHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "BarLow", Order = 30)]
public LevelSettings PrevWeekLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "BarOpen", Order = 10)]
public LevelSettings PrevWeekOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "POC", Order = 60)]
public LevelSettings PrevWeekPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "VAH", Order = 70)]
public LevelSettings PrevWeekVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "PreviousWeek", Name = "VAL", Order = 80)]
public LevelSettings PrevWeekVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### PrevWeekVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "PreviousWeek", Order = 65)]
public LevelSettings PrevWeekVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### ToggleVisibilityHotKey

```
[Display(ResourceType = typeof(Strings), GroupName = "Visibility", Name = "ToggleLevelsVisibilityHotKey", Order = 1000)]
public Key[] ToggleVisibilityHotKey { get; set; }
```

#### Property Value

**Key[]**

### UseAbsolutePrices

```
[Display(ResourceType = typeof(Strings), GroupName = "Calculation", Name = "AbsolutePrice", Description = "OhlcPlusAbsolutePriceDescription", Order = 900)]
public bool UseAbsolutePrices { get; set; }
```

#### Property Value

**bool**

### WeekCloseLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "BarClose", Order = 40)]
public LevelSettings WeekCloseLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekEquilibriumLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "Equilibrium", Order = 50)]
public LevelSettings WeekEquilibriumLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekHighLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "BarHigh", Order = 20)]
public LevelSettings WeekHighLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekLowLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "BarLow", Order = 30)]
public LevelSettings WeekLowLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekOpenLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "BarOpen", Order = 10)]
public LevelSettings WeekOpenLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekPOCLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "POC", Order = 60)]
public LevelSettings WeekPOCLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekVAHLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "VAH", Order = 70)]
public LevelSettings WeekVAHLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekVALLevel

```
[Display(ResourceType = typeof(Strings), GroupName = "CurrentWeek", Name = "VAL", Order = 80)]
public LevelSettings WeekVALLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

### WeekVWAPLevel

```
[Display(ResourceType = typeof(Strings), Name = "VWAP", GroupName = "CurrentWeek", Order = 65)]
public LevelSettings WeekVWAPLevel { get; set; }
```

#### Property Value

**[LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)**

## Methods

### OnApplyDefaultColors()

 Invoked to apply default colors to the drawing elements.

```
protected override void OnApplyDefaultColors()
```

#### Remarks

 This method can be overridden in derived classes to customize or set default color values for the drawing elements.
When this method is called, it is an opportunity for the derived class to apply its own default color scheme
to the drawing elements used in the specific implementation.

### OnCalculate(int, decimal)

 The main indicator calculation method is called for each bar on the history, then it is called on each tick.

```
protected override void OnCalculate(int bar, decimal value)
```

#### Parameters

**`bar` int**

 Bar number.

**`value` decimal**

 Input data series value.

### OnFixedProfilesResponse(IndicatorCandle, IndicatorCandle, FixedProfilePeriods)

 This method is called when the online data provider responds with fixed profile data.
Override this method in derived classes to handle the received fixed profile data.

```
protected override void OnFixedProfilesResponse(IndicatorCandle fixedProfileScaled, IndicatorCandle fixedProfileOriginScale, FixedProfilePeriods period)
```

#### Parameters

**`fixedProfileScaled` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

 The fixed profile data scaled to a specific period.

**`fixedProfileOriginScale` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

 The fixed profile data without scaling.

**`period` [FixedProfilePeriods](ATAS.Indicators.FixedProfilePeriods.md)**

 The period of the fixed profile data (e.g., daily, weekly, monthly, etc.).

### OnInitialize()

 The method is executed before the first calculation.

```
protected override void OnInitialize()
```

### OnRender(RenderContext, DrawingLayouts)

 Override this method for implementing your own data rendering logic.

```
protected override void OnRender(RenderContext context, DrawingLayouts layout)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

 The rendering context used to draw on the chart.

**`layout` [DrawingLayouts](ATAS.Indicators.DrawingLayouts.md)**

 The layout information for the drawing.

### ProcessKeyDown(KeyEventArgs)

 Processes a key down event on the chart object.

```
public override bool ProcessKeyDown(KeyEventArgs e)
```

#### Parameters

**`e` KeyEventArgs**

 The key event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.
