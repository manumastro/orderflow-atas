<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.ClusterSearch.html, scaricata il 2026-11-12 -->

# Class ClusterSearch

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
[Display(ResourceType = typeof(Strings), Description = "ClusterSearchDescription")]
[HelpLink("https://help.atas.net/support/solutions/articles/72000602240")]
public class ClusterSearch : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 ClusterSearch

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

### ClusterSearch()

```
public ClusterSearch()
```

## Properties

### AlertColor

```
[Display(ResourceType = typeof(Strings), GroupName = "Alerts", Name = "BackGround", Order = 740, Description = "AlertBackgroundDescription")]
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
public Color AlertColor { get; set; }
```

#### Property Value

**Color**

### AlertFile

```
[Display(ResourceType = typeof(Strings), GroupName = "Alerts", Name = "AlertFile", Order = 720, Description = "AlertFileDescription")]
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
public string AlertFile { get; set; }
```

#### Property Value

**string**

### AutoFilter

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Name = "AutoFilter", Description = "ClusterSearchAutofilterDescription", Order = 215)]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public bool AutoFilter { get; set; }
```

#### Property Value

**bool**

### BarsRange

```
[Display(ResourceType = typeof(Strings), GroupName = "LocationFilters", Name = "BarsRange", Order = 410, Description = "BarsRangeDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Range(1, 10000)]
public int BarsRange { get; set; }
```

#### Property Value

**int**

### CalcType

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Name = "CalculationMode", Description = "CalculationModeDescription", Order = 200)]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public ClusterSearch.CalcMode CalcType { get; set; }
```

#### Property Value

**[ClusterSearch](ATAS.Indicators.Technical.ClusterSearch.md).[CalcMode](ATAS.Indicators.Technical.ClusterSearch.CalcMode.md)**

### CandleDir

```
[Display(ResourceType = typeof(Strings), GroupName = "LocationFilters", Name = "CandleDirection", Description = "CandleDirectionDescription", Order = 400)]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public ClusterSearch.CandleDirection CandleDir { get; set; }
```

#### Property Value

**[ClusterSearch](ATAS.Indicators.Technical.ClusterSearch.md).[CandleDirection](ATAS.Indicators.Technical.ClusterSearch.CandleDirection.md)**

### ClusterColor

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "ObjectsColor", Order = 605, Description = "VisualObjectsDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public Color ClusterColor { get; set; }
```

#### Property Value

**Color**

### Days

```
[Range(0, 2147483647)]
[Display(ResourceType = typeof(Strings), GroupName = "Calculation", Name = "DaysLookBack", Order = 2147483647, Description = "DaysLookBackDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public int Days { get; set; }
```

#### Property Value

**int**

### DeltaFilter

```
[Browsable(false)]
public decimal DeltaFilter { get; set; }
```

#### Property Value

**decimal**

### DeltaFilterMoney

```
[Browsable(false)]
public string? DeltaFilterMoney { get; set; }
```

#### Property Value

**string**

### DeltaImbalance

```
[Display(ResourceType = typeof(Strings), GroupName = "DeltaFilters", Name = "DeltaImbalance", Order = 300, Description = "DeltaImbalanceDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Range(-100, 100)]
public decimal DeltaImbalance { get; set; }
```

#### Property Value

**decimal**

### DeltaVolumeFilter

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(ResourceType = typeof(Strings), GroupName = "DeltaFilters", Name = "DeltaFilter", Order = 310, Description = "DeltaFilterDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public VolumeFilter DeltaVolumeFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### FixedSizes

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "FixedSizes", Order = 640, Description = "FixedSizesDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public bool FixedSizes { get; set; }
```

#### Property Value

**bool**

### MaxAverageTrade

```
[Browsable(false)]
[Range(0, 10000000)]
public decimal MaxAverageTrade { get; set; }
```

#### Property Value

**decimal**

### MaxAverageTradeFilter

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Name = "MaximumAverageTrade", Order = 480, Description = "MaxAvgTradeDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public VolumeFilter MaxAverageTradeFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MaxAverageTradeMoney

```
[Browsable(false)]
public string? MaxAverageTradeMoney { get; set; }
```

#### Property Value

**string**

### MaxCandleBodyHeight

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "MaximumCandleBodyHeight", GroupName = "CandleHeight", Order = 471, Description = "MaxCandleBodyHeightDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public FilterInt MaxCandleBodyHeight { get; set; }
```

#### Property Value

**[FilterInt](ATAS.Indicators.FilterInt.md)**

### MaxCandleHeight

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "MaximumCandleHeight", GroupName = "CandleHeight", Order = 461, Description = "MaxCandleHeightDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public FilterInt MaxCandleHeight { get; set; }
```

#### Property Value

**[FilterInt](ATAS.Indicators.FilterInt.md)**

### MaxPercent

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Name = "MaxVolumePercent", Order = 492, Description = "MaxPercentDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Range(0, 100)]
public decimal MaxPercent { get; set; }
```

#### Property Value

**decimal**

### MaxSize

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "MaximumSize", Order = 670, Description = "MaximumSizeDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public int MaxSize { get; set; }
```

#### Property Value

**int**

### MaximumFilter

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Description = "MaximumFilterDescription", Name = "MaxValue", Order = 230)]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public VolumeFilter MaximumFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinAverageTrade

```
[Browsable(false)]
[Range(0, 10000000)]
public decimal MinAverageTrade { get; set; }
```

#### Property Value

**decimal**

### MinAverageTradeFilter

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Name = "MinimumAverageTrade", Order = 470, Description = "MinAvgTradeDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public VolumeFilter MinAverageTradeFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinAverageTradeMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MinAverageTradeMoney { get; set; }
```

#### Property Value

**string**

### MinCandleBodyHeight

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "MinimumCandleBodyHeight", GroupName = "CandleHeight", Order = 470, Description = "MinCandleBodyHeightDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public FilterInt MinCandleBodyHeight { get; set; }
```

#### Property Value

**[FilterInt](ATAS.Indicators.FilterInt.md)**

### MinCandleHeight

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "MinimumCandleHeight", GroupName = "CandleHeight", Order = 460, Description = "MinCandleHeightDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public FilterInt MinCandleHeight { get; set; }
```

#### Property Value

**[FilterInt](ATAS.Indicators.FilterInt.md)**

### MinPercent

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Name = "MinVolumePercent", Order = 490, Description = "MinPercentDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Range(0, 100)]
public decimal MinPercent { get; set; }
```

#### Property Value

**decimal**

### MinSize

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "MinimumSize", Order = 660, Description = "MinimumSizeDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public int MinSize { get; set; }
```

#### Property Value

**int**

### MinimumFilter

```
[Display(ResourceType = typeof(Strings), GroupName = "Filters", Description = "MinimumFilterDescription", Name = "MinValue", Order = 220)]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public VolumeFilter MinimumFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### OnlyOneSelectionPerBar

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "OnlyOneSelectionPerBar", Order = 590, Description = "OneSelectionPerBarDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public bool OnlyOneSelectionPerBar { get; set; }
```

#### Property Value

**bool**

### PipsFromHigh

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), GroupName = "LocationFilters", Name = "PipsFromHigh", Order = 430, Description = "PipsFromHighDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public Filter PipsFromHigh { get; set; }
```

#### Property Value

**[Filter](ATAS.Indicators.Filter.md)**

### PipsFromLow

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), GroupName = "LocationFilters", Name = "PipsFromLow", Order = 440, Description = "PipsFromLowDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public Filter PipsFromLow { get; set; }
```

#### Property Value

**[Filter](ATAS.Indicators.Filter.md)**

### PriceLoc

```
[Display(ResourceType = typeof(Strings), GroupName = "LocationFilters", Name = "PriceLocation", Order = 450, Description = "PriceLocationDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public ClusterSearch.PriceLocation PriceLoc { get; set; }
```

#### Property Value

**[ClusterSearch](ATAS.Indicators.Technical.ClusterSearch.md).[PriceLocation](ATAS.Indicators.Technical.ClusterSearch.PriceLocation.md)**

### PriceRange

```
[Display(ResourceType = typeof(Strings), GroupName = "LocationFilters", Name = "PriceRange", Order = 420, Description = "PriceRangeDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Range(1, 100000)]
public int PriceRange { get; set; }
```

#### Property Value

**int**

### PriceSelectionColor

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "PriceSelectionColor", Order = 620, Description = "PriceSelectionColorDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public Color PriceSelectionColor { get; set; }
```

#### Property Value

**Color**

### ShowPriceSelection

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "ShowPriceSelection", Order = 615, Description = "ShowPriceSelectionDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public bool ShowPriceSelection { get; set; }
```

#### Property Value

**bool**

### Size

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "Size", Order = 650, Description = "SizeDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public int Size { get; set; }
```

#### Property Value

**int**

### TimeFrom

```
[Display(ResourceType = typeof(Strings), GroupName = "TimeFiltration", Name = "TimeFrom", Order = 510, Description = "TimeFromDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public TimeSpan TimeFrom { get; set; }
```

#### Property Value

**TimeSpan**

### TimeTo

```
[Display(ResourceType = typeof(Strings), GroupName = "TimeFiltration", Name = "TimeTo", Order = 520, Description = "TimeToDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public TimeSpan TimeTo { get; set; }
```

#### Property Value

**TimeSpan**

### Transparency

```
[Browsable(false)]
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "ClusterSelectionTransparency", Order = 625, Description = "PriceSelectionTransparencyDescription")]
[Range(0, 100)]
public int Transparency { get; set; }
```

#### Property Value

**int**

### Type

```
[Browsable(false)]
[Obsolete]
public DynamicLevels.MiddleClusterType Type { get; set; }
```

#### Property Value

**[DynamicLevels](ATAS.Indicators.Technical.DynamicLevels.md).[MiddleClusterType](ATAS.Indicators.Technical.DynamicLevels.MiddleClusterType.md)**

### UseAlerts

```
[Display(ResourceType = typeof(Strings), GroupName = "Alerts", Name = "UseAlerts", Order = 700, Description = "UseAlertDescription")]
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
public bool UseAlerts { get; set; }
```

#### Property Value

**bool**

### UsePrevClose

```
[Display(ResourceType = typeof(Strings), GroupName = "Calculation", Name = "UsePreviousClose", Order = 800, Description = "CalculateOnBarCloseDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public bool UsePrevClose { get; set; }
```

#### Property Value

**bool**

### UseTimeFilter

```
[Display(ResourceType = typeof(Strings), GroupName = "TimeFiltration", Name = "UseTimeFilter", Order = 500, Description = "UseTimeFilterDescription")]
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
public bool UseTimeFilter { get; set; }
```

#### Property Value

**bool**

### VisualObjectsTransparency

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "VisualObjectsTransparency", Order = 610, Description = "VisualObjectsTransparencyDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Range(0, 100)]
public int VisualObjectsTransparency { get; set; }
```

#### Property Value

**int**

### VisualType

```
[Display(ResourceType = typeof(Strings), GroupName = "Visualization", Name = "VisualMode", Order = 600, Description = "VisualModeDescription")]
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
public ObjectType VisualType { get; set; }
```

#### Property Value

**[ObjectType](ATAS.Indicators.ObjectType.md)**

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

### OnFinishRecalculate()

 The method is executed after the end of the calculation.

```
protected override void OnFinishRecalculate()
```

### OnInitialize()

 The method is executed before the first calculation.

```
protected override void OnInitialize()
```

### OnNewTrades(IEnumerable)

 Handles a collection of new trade data represented by [MarketDataArg](ATAS.Indicators.MarketDataArg.md) objects.

```
protected override void OnNewTrades(IEnumerable trades)
```

#### Parameters

**`trades` IEnumerable**

 An IEnumerable of [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the new trade data.

### OnRecalculate()

 The method is executed before a new calculation.

```
protected override void OnRecalculate()
```

### OnValuationChanged()

 Not in ATAS 8.0.15 yet: available from the next version.

```
protected override void OnValuationChanged()
```
