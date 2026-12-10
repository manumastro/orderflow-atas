<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.SampleProperties.html, scaricata il 2026-11-12 -->

# Class SampleProperties

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
public class SampleProperties : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 SampleProperties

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

 [ExtendedIndicator.OnBestBidAskChanged(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnBestBidAskChanged_ATAS_Indicators_MarketDataArg_)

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

 [BaseIndicator.Add(Indicator)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Add_ATAS_Indicators_Indicator_)

 [BaseIndicator.Clear()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_Clear)

 [BaseIndicator.OnSourceChanged()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnSourceChanged)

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

### SampleProperties()

```
public SampleProperties()
```

## Properties

### ActivateProperties

```
[Display(Name = "Enable Properties", GroupName = "Activate properties")]
public bool ActivateProperties { get; set; }
```

#### Property Value

**bool**

### ActiveFilter1

```
[Display(Name = "Number property", GroupName = "Activate properties")]
public Filter ActiveFilter1 { get; set; }
```

#### Property Value

**[Filter](ATAS.Indicators.Filter.md)**

### ActiveFilter2

```
[Display(Name = "Bool property", GroupName = "Activate properties")]
public FilterBool ActiveFilter2 { get; set; }
```

#### Property Value

**[FilterBool](ATAS.Indicators.FilterBool.md)**

### ActiveFilter3

```
[Display(Name = "String property", GroupName = "Activate properties")]
public FilterString ActiveFilter3 { get; set; }
```

#### Property Value

**[FilterString](ATAS.Indicators.FilterString.md)**

### Boolean

```
[Display(Name = "Boolean", GroupName = "Examples")]
public bool Boolean { get; set; }
```

#### Property Value

**bool**

### Brush

```
[Display(Name = "Brush", GroupName = "Examples")]
public BrushSettings Brush { get; set; }
```

#### Property Value

**[BrushSettings](OFT.Rendering.Settings.BrushSettings.md)**

### CategoryManager

```
[Display(Name = "Category", GroupName = "Management")]
public bool CategoryManager { get; set; }
```

#### Property Value

**bool**

### ColorsSource

```
[IsExpanded]
[Display(Name = "Colors", GroupName = "Examples")]
public ObservableCollection ColorsSource { get; set; }
```

#### Property Value

**ObservableCollection**

### CustomProperty

```
[IsExpanded]
[Display(Name = "Custom class", GroupName = "Custom class properties")]
public CustomClass CustomProperty { get; set; }
```

#### Property Value

**[CustomClass](ATAS.Indicators.Technical.CustomClass.md)**

### DateTime

```
[Display(Name = "Date", GroupName = "Examples")]
[Mask(MaskTypes.DateTime, "dd.MM.yyyy")]
public DateTime DateTime { get; set; }
```

#### Property Value

**DateTime**

### Decimal

```
[Display(Name = "Decimal", GroupName = "Examples")]
[NumericEditor(0, 100, Step = 0.5, DisplayFormat = "F2")]
public decimal Decimal { get; set; }
```

#### Property Value

**decimal**

### Directory

```
[Display(Name = "Directory", GroupName = "Examples")]
[SelectDirectoryEditor(IsTextEditable = false, ShowNewFolderButton = true)]
public string Directory { get; set; }
```

#### Property Value

**string**

### Email

```
[Display(Name = "E-mail", GroupName = "Examples")]
[RegularExpression("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")]
public string Email { get; set; }
```

#### Property Value

**string**

### Enum

```
[Display(Name = "Enum", GroupName = "Examples")]
public SampleProperties.FilterTypes Enum { get; set; }
```

#### Property Value

**[SampleProperties](ATAS.Indicators.Technical.SampleProperties.md).[FilterTypes](ATAS.Indicators.Technical.SampleProperties.FilterTypes.md)**

### ExpandableProperty

```
[Display(Name = "Expandable property", GroupName = "Custom class properties")]
public CustomClass ExpandableProperty { get; set; }
```

#### Property Value

**[CustomClass](ATAS.Indicators.Technical.CustomClass.md)**

### File

```
[Display(Name = "File", GroupName = "Examples")]
[SelectFileEditor(Environment.SpecialFolder.MyDocuments, Filter = "Text files (*.txt)|*.txt", IsTextEditable = false)]
public string File { get; set; }
```

#### Property Value

**string**

### Files

```
[Display(Name = "Files", GroupName = "Examples")]
[SelectFileEditor(Environment.SpecialFolder.MyDocuments, Filter = "Text files (*.txt)|*.txt", IsTextEditable = false, Multiselect = true)]
public string Files { get; set; }
```

#### Property Value

**string**

### FilterDecimal

```
[Display(Name = "Filter Decimal", GroupName = "Examples")]
[Range(-100, 100)]
[DisplayFormat(DataFormatString = "##0.0##")]
public Filter FilterDecimal { get; set; }
```

#### Property Value

**[Filter](ATAS.Indicators.Filter.md)**

### FilterInt

```
[Display(Name = "Filter Integer", GroupName = "Examples")]
public FilterInt FilterInt { get; set; }
```

#### Property Value

**[FilterInt](ATAS.Indicators.FilterInt.md)**

### FilterRange

```
[IsExpanded]
[Display(Name = "Range", GroupName = "Examples")]
public SampleProperties.Range FilterRange { get; set; }
```

#### Property Value

**[SampleProperties](ATAS.Indicators.Technical.SampleProperties.md).[Range](ATAS.Indicators.Technical.SampleProperties.Range.md)**

### FilterText

```
[Display(Name = "Filter Text", GroupName = "Examples")]
[Mask(MaskTypes.Regular, "..-..")]
public FilterString FilterText { get; set; }
```

#### Property Value

**[FilterString](ATAS.Indicators.FilterString.md)**

### FilterType

```
[Display(Name = "Filter Enum", GroupName = "Examples")]
public Filter FilterType { get; set; }
```

#### Property Value

**[Filter](ATAS.Indicators.Filter-1.md)**

### Filters

```
[Display(Name = "Filters", GroupName = "Examples")]
[DisplayFormat(DataFormatString = "F2")]
public ObservableCollection Filters { get; set; }
```

#### Property Value

**ObservableCollection**

### Font

```
[Display(Name = "Font", GroupName = "Examples")]
public FontSetting Font { get; set; }
```

#### Property Value

**[FontSetting](OFT.Rendering.Settings.FontSetting.md)**

### HeatmapType

```
[Display(Name = "Heatmap", GroupName = "Examples")]
public HeatmapTypes HeatmapType { get; set; }
```

#### Property Value

**[HeatmapTypes](OFT.Rendering.Heatmap.HeatmapTypes.md)**

### HotKeys

```
[Display(Name = "Hot Key", GroupName = "Examples")]
public Key[] HotKeys { get; set; }
```

#### Property Value

**Key[]**

### Integer

```
[Display(Name = "Integer", GroupName = "Examples")]
[Range(0, 100)]
public int Integer { get; set; }
```

#### Property Value

**int**

### IpAddress

```
[Display(Name = "IP-address", GroupName = "Examples")]
public EndPoint IpAddress { get; set; }
```

#### Property Value

**EndPoint**

### ManagedProperty1

```
[Display(Name = "Managed Property 1", GroupName = "ManagedCategory")]
public int ManagedProperty1 { get; set; }
```

#### Property Value

**int**

### ManagetProperty2

```
[Display(Name = "Managed Property 2", GroupName = "ManagedCategory")]
public int ManagetProperty2 { get; set; }
```

#### Property Value

**int**

### NoBrowsable

```
[Browsable(false)]
public int NoBrowsable { get; set; }
```

#### Property Value

**int**

### Numbers

```
[IsExpanded]
[Display(Name = "Numbers", GroupName = "Examples")]
[Range(0, 100)]
[DisplayFormat(DataFormatString = "P")]
public ObservableCollection Numbers { get; set; }
```

#### Property Value

**ObservableCollection**

### Password

```
[Display(Name = "Password", GroupName = "Examples")]
public SecureString Password { get; set; }
```

#### Property Value

**SecureString**

### Pen

```
[Display(Name = "Pen", GroupName = "Examples")]
public PenSettings Pen { get; set; }
```

#### Property Value

**[PenSettings](OFT.Rendering.Settings.PenSettings.md)**

### PropertyManager

```
[Display(Name = "Property", GroupName = "Management")]
public bool PropertyManager { get; set; }
```

#### Property Value

**bool**

### Ranges

```
[Display(Name = "Ranges", GroupName = "Examples")]
public ObservableCollection Ranges { get; set; }
```

#### Property Value

**ObservableCollection**

### Selector

```
[Display(Name = "Selector", GroupName = "Examples")]
[ComboBoxEditor(typeof(SampleProperties.EntitiesSource), DisplayMember = "Name", ValueMember = "Value")]
public int? Selector { get; set; }
```

#### Property Value

**int?**

### TimeSpan

```
[Display(Name = "Time Span", GroupName = "Examples")]
[Mask(MaskTypes.DateTimeAdvancingCaret, "HH:mm:ss")]
public TimeSpan TimeSpan { get; set; }
```

#### Property Value

**TimeSpan**

### TimeZone

```
[Display(Name = "Time Zone", GroupName = "Examples")]
public TimeZoneInfo TimeZone { get; set; }
```

#### Property Value

**TimeZoneInfo**

### TrackBar

```
[Display(Name = "Track Bar", GroupName = "Examples")]
[NumericEditor(NumericEditorTypes.TrackBar, -100, 100)]
public int TrackBar { get; set; }
```

#### Property Value

**int**

## Methods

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

### OnPropertiesEditorChanged(IPropertiesEditor?, IPropertiesEditor?)

 Called when the [PropertiesEditor](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PropertiesEditor) property changes.

Added in ATAS 8.0.15.

```
protected override void OnPropertiesEditorChanged(IPropertiesEditor? oldValue, IPropertiesEditor? newValue)
```

#### Parameters

**`oldValue` [IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)**

 The previous properties editor instance.

**`newValue` [IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)**

 The new properties editor instance.
