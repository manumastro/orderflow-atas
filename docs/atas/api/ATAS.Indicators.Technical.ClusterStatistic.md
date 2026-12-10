<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.ClusterStatistic.html, scaricata il 2026-11-12 -->

# Class ClusterStatistic

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
[Display(ResourceType = typeof(Strings), Description = "ClusterStatisticDescription")]
[HelpLink("https://help.atas.net/support/solutions/articles/72000602624")]
public class ClusterStatistic : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 ClusterStatistic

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

 [ChartObject.ProcessMouseDoubleClick(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseDoubleClick_OFT_Rendering_Control_RenderControlMouseEventArgs_)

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

### ClusterStatistic()

```
public ClusterStatistic()
```

## Fields

### RowsOrder

```
[Browsable(false)]
public ClusterStatistic.RenderOrder RowsOrder
```

#### Field Value

**[ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[RenderOrder](ATAS.Indicators.Technical.ClusterStatistic.RenderOrder.md)**

## Properties

### AskAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "AskAlert", Description = "AlertFileDescription", Order = 620, ResourceType = typeof(Strings))]
public string AskAlertFile { get; set; }
```

#### Property Value

**string**

### AskAlertFilter

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "AskAlert", Description = "AlertFilterDescription", Order = 610, ResourceType = typeof(Strings))]
public VolumeFilter AskAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### AskAlertValue

 Added in ATAS 8.0.15.

```
[Browsable(false)]
[Range(0, 2147483647)]
public decimal AskAlertValue { get; set; }
```

#### Property Value

**decimal**

### AskAlertValueMoney

```
[Browsable(false)]
public string? AskAlertValueMoney { get; set; }
```

#### Property Value

**string**

### AskColor

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "AskColor", GroupName = "Visualization", Description = "AskColorDescription", Order = 240, ResourceType = typeof(Strings))]
public Color AskColor { get; set; }
```

#### Property Value

**Color**

### BackGroundColor

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "BackGround", GroupName = "Visualization", Description = "LabelFillColorDescription", Order = 200, ResourceType = typeof(Strings))]
public Color BackGroundColor { get; set; }
```

#### Property Value

**Color**

### BgTransparency

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "Transparency", GroupName = "Visualization", Order = 205, ResourceType = typeof(Strings))]
[Range(1, 10)]
public int BgTransparency { get; set; }
```

#### Property Value

**int**

### BidAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "BidAlert", Description = "AlertFileDescription", Order = 720, ResourceType = typeof(Strings))]
public string BidAlertFile { get; set; }
```

#### Property Value

**string**

### BidAlertFilter

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "BidAlert", Description = "AlertFilterDescription", Order = 710, ResourceType = typeof(Strings))]
public VolumeFilter BidAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### BidAlertValue

 Added in ATAS 8.0.15.

```
[Browsable(false)]
[Range(0, 2147483647)]
public decimal BidAlertValue { get; set; }
```

#### Property Value

**decimal**

### BidAlertValueMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? BidAlertValueMoney { get; set; }
```

#### Property Value

**string**

### BidColor

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "BidColor", GroupName = "Visualization", Description = "BidColorDescription", Order = 250, ResourceType = typeof(Strings))]
public Color BidColor { get; set; }
```

#### Property Value

**Color**

### CenterAlign

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "CenterAlign", GroupName = "Text", Description = "CenterAlignDescription", Order = 320, ResourceType = typeof(Strings))]
public bool CenterAlign { get; set; }
```

#### Property Value

**bool**

### CustomSessionStart

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "CustomSessionStart", GroupName = "Session", Description = "CustomSessionStartDescription", Order = 110, ResourceType = typeof(Strings))]
public FilterTimeSpan CustomSessionStart { get; set; }
```

#### Property Value

**[FilterTimeSpan](ATAS.Indicators.FilterTimeSpan.md)**

### DeltaAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "DeltaAlert", Description = "AlertFileDescription", Order = 520, ResourceType = typeof(Strings))]
public string DeltaAlertFile { get; set; }
```

#### Property Value

**string**

### DeltaAlertFilter

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "DeltaAlert", Description = "AlertFilterDescription", Order = 510, ResourceType = typeof(Strings))]
public VolumeFilter DeltaAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### DeltaAlertValue

```
[Browsable(false)]
public decimal DeltaAlertValue { get; set; }
```

#### Property Value

**decimal**

### DeltaAlertValueMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? DeltaAlertValueMoney { get; set; }
```

#### Property Value

**string**

### DeltaChangeAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "DeltaChangeAlert", Description = "AlertFileDescription", Order = 1320, ResourceType = typeof(Strings))]
public string DeltaChangeAlertFile { get; set; }
```

#### Property Value

**string**

### DeltaChangeAlertFilter

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "DeltaChangeAlert", Description = "AlertFilterDescription", Order = 1310, ResourceType = typeof(Strings))]
public VolumeFilter DeltaChangeAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### DeltaChangeAlertValue

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public decimal DeltaChangeAlertValue { get; set; }
```

#### Property Value

**decimal**

### DeltaChangeAlertValueMoney

```
[Browsable(false)]
public string? DeltaChangeAlertValueMoney { get; set; }
```

#### Property Value

**string**

### DeltaPerVolumeAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "DeltaPerVolumeAlert", Description = "AlertFileDescription", Order = 820, ResourceType = typeof(Strings))]
public string DeltaPerVolumeAlertFile { get; set; }
```

#### Property Value

**string**

### DeltaPerVolumeAlertValue

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "DeltaPerVolumeAlert", Description = "AlertFilterDescription", Order = 810, ResourceType = typeof(Strings))]
[Range(0, 100)]
public decimal DeltaPerVolumeAlertValue { get; set; }
```

#### Property Value

**decimal**

### Font

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "Font", GroupName = "Text", Description = "FontSettingDescription", Order = 310, ResourceType = typeof(Strings))]
public FontSetting Font { get; set; }
```

#### Property Value

**[FontSetting](OFT.Rendering.Settings.FontSetting.md)**

### GridColor

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "Grid", GroupName = "Visualization", Description = "GridColorDescription", Order = 210, ResourceType = typeof(Strings))]
public Color GridColor { get; set; }
```

#### Property Value

**Color**

### HeaderBackground

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "Color", GroupName = "Headers", Description = "HeaderBackgroundDescription", Order = 330, ResourceType = typeof(Strings))]
public Color HeaderBackground { get; set; }
```

#### Property Value

**Color**

### HeightAlertFile

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "HeightAlert", Description = "AlertFileDescription", Order = 1720, ResourceType = typeof(Strings))]
public string HeightAlertFile { get; set; }
```

#### Property Value

**string**

### HeightAlertValue

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "HeightAlert", Description = "AlertFilterDescription", Order = 1710, ResourceType = typeof(Strings))]
[Range(0, 2147483647)]
public decimal HeightAlertValue { get; set; }
```

#### Property Value

**decimal**

### HideRowsDescription

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "HideRowsDescription", GroupName = "Headers", Description = "HideHeadersDescription", Order = 340, ResourceType = typeof(Strings))]
public bool HideRowsDescription { get; set; }
```

#### Property Value

**bool**

### MaxDeltaAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "MaxDeltaAlert", Description = "AlertFileDescription", Order = 1120, ResourceType = typeof(Strings))]
public string MaxDeltaAlertFile { get; set; }
```

#### Property Value

**string**

### MaxDeltaAlertFilter

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "MaxDeltaAlert", Description = "AlertFilterDescription", Order = 1110, ResourceType = typeof(Strings))]
public VolumeFilter MaxDeltaAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MaxDeltaAlertValue

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public decimal MaxDeltaAlertValue { get; set; }
```

#### Property Value

**decimal**

### MaxDeltaAlertValueMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MaxDeltaAlertValueMoney { get; set; }
```

#### Property Value

**string**

### MinDeltaAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "MinDeltaAlert", Description = "AlertFileDescription", Order = 1220, ResourceType = typeof(Strings))]
public string MinDeltaAlertFile { get; set; }
```

#### Property Value

**string**

### MinDeltaAlertFilter

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "MinDeltaAlert", Description = "AlertFilterDescription", Order = 1210, ResourceType = typeof(Strings))]
public VolumeFilter MinDeltaAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinDeltaAlertValue

```
[Browsable(false)]
public decimal MinDeltaAlertValue { get; set; }
```

#### Property Value

**decimal**

### MinDeltaAlertValueMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MinDeltaAlertValueMoney { get; set; }
```

#### Property Value

**string**

### SessionCumMode

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "SessionDeltaMode", GroupName = "Session", Description = "SessionModeDescription", Order = 100, ResourceType = typeof(Strings))]
public ClusterStatistic.SessionMode SessionCumMode { get; set; }
```

#### Property Value

**[ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md).[SessionMode](ATAS.Indicators.Technical.ClusterStatistic.SessionMode.md)**

### SessionDeltaAlertFile

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "SessionDeltaAlert", Description = "AlertFileDescription", Order = 920, ResourceType = typeof(Strings))]
public string SessionDeltaAlertFile { get; set; }
```

#### Property Value

**string**

### SessionDeltaAlertValue

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "SessionDeltaAlert", Description = "AlertFilterDescription", Order = 910, ResourceType = typeof(Strings))]
public decimal SessionDeltaAlertValue { get; set; }
```

#### Property Value

**decimal**

### SessionDeltaPerVolumeAlertFile

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "SessionDeltaPerVolumeAlert", Description = "AlertFileDescription", Order = 1020, ResourceType = typeof(Strings))]
public string SessionDeltaPerVolumeAlertFile { get; set; }
```

#### Property Value

**string**

### SessionDeltaPerVolumeAlertValue

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "SessionDeltaPerVolumeAlert", Description = "AlertFilterDescription", Order = 1010, ResourceType = typeof(Strings))]
public decimal SessionDeltaPerVolumeAlertValue { get; set; }
```

#### Property Value

**decimal**

### SessionVolumeAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "SessionVolumeAlert", Description = "AlertFileDescription", Order = 1520, ResourceType = typeof(Strings))]
public string SessionVolumeAlertFile { get; set; }
```

#### Property Value

**string**

### SessionVolumeAlertValue

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "SessionVolumeAlert", Description = "AlertFilterDescription", Order = 1510, ResourceType = typeof(Strings))]
[Range(0, 2147483647)]
public decimal SessionVolumeAlertValue { get; set; }
```

#### Property Value

**decimal**

### ShowAsk

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowAsk", GroupName = "Rows", Description = "ShowAsksDescription", Order = 110, ResourceType = typeof(Strings))]
public bool ShowAsk { get; set; }
```

#### Property Value

**bool**

### ShowBid

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowBid", GroupName = "Rows", Description = "ShowBidsDescription", Order = 110, ResourceType = typeof(Strings))]
public bool ShowBid { get; set; }
```

#### Property Value

**bool**

### ShowDelta

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowDelta", GroupName = "Rows", Description = "ShowDeltaDescription", Order = 120, ResourceType = typeof(Strings))]
public bool ShowDelta { get; set; }
```

#### Property Value

**bool**

### ShowDeltaChange

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowDeltaChange", GroupName = "Rows", Description = "ShowDeltaChangeDescription", Order = 175, ResourceType = typeof(Strings))]
public bool ShowDeltaChange { get; set; }
```

#### Property Value

**bool**

### ShowDeltaPerVolume

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowDeltaPerVolume", GroupName = "Rows", Description = "ShowDeltaPerVolumeDescription", Order = 130, ResourceType = typeof(Strings))]
public bool ShowDeltaPerVolume { get; set; }
```

#### Property Value

**bool**

### ShowDuration

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowDuration", GroupName = "Rows", Description = "ShowCandleDurationDescription", Order = 196, ResourceType = typeof(Strings))]
public bool ShowDuration { get; set; }
```

#### Property Value

**bool**

### ShowHighLow

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowHeight", GroupName = "Rows", Description = "ShowCandleHeightDescription", Order = 193, ResourceType = typeof(Strings))]
public bool ShowHighLow { get; set; }
```

#### Property Value

**bool**

### ShowMaximumDelta

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowMaximumDelta", GroupName = "Rows", Description = "ShowMaximumDeltaDescription", Order = 160, ResourceType = typeof(Strings))]
public bool ShowMaximumDelta { get; set; }
```

#### Property Value

**bool**

### ShowMinimumDelta

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowMinimumDelta", GroupName = "Rows", Description = "ShowMinimumDeltaDescription", Order = 170, ResourceType = typeof(Strings))]
public bool ShowMinimumDelta { get; set; }
```

#### Property Value

**bool**

### ShowSessionDelta

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowSessionDelta", GroupName = "Rows", Description = "ShowSessionDeltaDescription", Order = 140, ResourceType = typeof(Strings))]
public bool ShowSessionDelta { get; set; }
```

#### Property Value

**bool**

### ShowSessionDeltaPerVolume

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowSessionDeltaPerVolume", GroupName = "Rows", Description = "ShowSessionDeltaPerVolumeDescription", Order = 150, ResourceType = typeof(Strings))]
public bool ShowSessionDeltaPerVolume { get; set; }
```

#### Property Value

**bool**

### ShowSessionVolume

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowSessionVolume", GroupName = "Rows", Description = "ShowSessionVolumeDescription", Order = 191, ResourceType = typeof(Strings))]
public bool ShowSessionVolume { get; set; }
```

#### Property Value

**bool**

### ShowTicks

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowTradesCount", GroupName = "Rows", Description = "ShowTradesCountDescription", Order = 192, ResourceType = typeof(Strings))]
public bool ShowTicks { get; set; }
```

#### Property Value

**bool**

### ShowTime

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowTime", GroupName = "Rows", Description = "ShowCandleTimeDescription", Order = 194, ResourceType = typeof(Strings))]
public bool ShowTime { get; set; }
```

#### Property Value

**bool**

### ShowVolume

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowVolume", GroupName = "Rows", Description = "ShowVolumesDescription", Order = 180, ResourceType = typeof(Strings))]
public bool ShowVolume { get; set; }
```

#### Property Value

**bool**

### ShowVolumePerSecond

```
[Tab(TabName = "Data", TabOrder = 0, ResourceType = typeof(Strings))]
[Display(Name = "ShowVolumePerSecond", GroupName = "Rows", Description = "ShowVolumePerSecondDescription", Order = 190, ResourceType = typeof(Strings))]
public bool ShowVolumePerSecond { get; set; }
```

#### Property Value

**bool**

### TextColor

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "Color", GroupName = "Text", Description = "LabelTextColorDescription", Order = 300, ResourceType = typeof(Strings))]
public Color TextColor { get; set; }
```

#### Property Value

**Color**

### TradesAlertFile

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "TradesAlert", Description = "AlertFileDescription", Order = 1620, ResourceType = typeof(Strings))]
public string TradesAlertFile { get; set; }
```

#### Property Value

**string**

### TradesAlertValue

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "TradesAlert", Description = "AlertFilterDescription", Order = 1610, ResourceType = typeof(Strings))]
[Range(0, 2147483647)]
public decimal TradesAlertValue { get; set; }
```

#### Property Value

**decimal**

### UseAskAlert

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "AskAlert", Description = "UseAlertDescription", Order = 600, ResourceType = typeof(Strings))]
public bool UseAskAlert { get; set; }
```

#### Property Value

**bool**

### UseBidAlert

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "BidAlert", Description = "UseAlertDescription", Order = 700, ResourceType = typeof(Strings))]
public bool UseBidAlert { get; set; }
```

#### Property Value

**bool**

### UseDeltaAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "DeltaAlert", Description = "UseAlertDescription", Order = 500, ResourceType = typeof(Strings))]
public bool UseDeltaAlert { get; set; }
```

#### Property Value

**bool**

### UseDeltaChangeAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "DeltaChangeAlert", Description = "UseAlertDescription", Order = 1300, ResourceType = typeof(Strings))]
public bool UseDeltaChangeAlert { get; set; }
```

#### Property Value

**bool**

### UseDeltaPerVolumeAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "DeltaPerVolumeAlert", Description = "UseAlertDescription", Order = 800, ResourceType = typeof(Strings))]
public bool UseDeltaPerVolumeAlert { get; set; }
```

#### Property Value

**bool**

### UseHeightAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "HeightAlert", Description = "UseAlertDescription", Order = 1700, ResourceType = typeof(Strings))]
public bool UseHeightAlert { get; set; }
```

#### Property Value

**bool**

### UseMaxDeltaAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "MaxDeltaAlert", Description = "UseAlertDescription", Order = 1100, ResourceType = typeof(Strings))]
public bool UseMaxDeltaAlert { get; set; }
```

#### Property Value

**bool**

### UseMinDeltaAlert

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "MinDeltaAlert", Description = "UseAlertDescription", Order = 1200, ResourceType = typeof(Strings))]
public bool UseMinDeltaAlert { get; set; }
```

#### Property Value

**bool**

### UseSessionDeltaAlert

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "SessionDeltaAlert", Description = "UseAlertDescription", Order = 900, ResourceType = typeof(Strings))]
public bool UseSessionDeltaAlert { get; set; }
```

#### Property Value

**bool**

### UseSessionDeltaPerVolumeAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "SessionDeltaPerVolumeAlert", Description = "UseAlertDescription", Order = 1000, ResourceType = typeof(Strings))]
public bool UseSessionDeltaPerVolumeAlert { get; set; }
```

#### Property Value

**bool**

### UseSessionVolumeAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "SessionVolumeAlert", Description = "UseAlertDescription", Order = 1500, ResourceType = typeof(Strings))]
public bool UseSessionVolumeAlert { get; set; }
```

#### Property Value

**bool**

### UseTradesAlert

 Added in ATAS 8.0.15.

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "TradesAlert", Description = "UseAlertDescription", Order = 1600, ResourceType = typeof(Strings))]
public bool UseTradesAlert { get; set; }
```

#### Property Value

**bool**

### UseVolumeAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "VolumeAlert", Description = "UseAlertDescription", Order = 400, ResourceType = typeof(Strings))]
public bool UseVolumeAlert { get; set; }
```

#### Property Value

**bool**

### UseVolumePerSecondAlert

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Enabled", GroupName = "VolumePerSecondAlert", Description = "UseAlertDescription", Order = 1400, ResourceType = typeof(Strings))]
public bool UseVolumePerSecondAlert { get; set; }
```

#### Property Value

**bool**

### VisibleProportion

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "VisibleProportion", GroupName = "Visualization", Description = "VisibleProportionDescription", Order = 220, ResourceType = typeof(Strings))]
public bool VisibleProportion { get; set; }
```

#### Property Value

**bool**

### VolumeAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "VolumeAlert", Description = "AlertFileDescription", Order = 420, ResourceType = typeof(Strings))]
public string VolumeAlertFile { get; set; }
```

#### Property Value

**string**

### VolumeAlertFilter

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "VolumeAlert", Description = "AlertFilterDescription", Order = 410, ResourceType = typeof(Strings))]
public VolumeFilter VolumeAlertFilter { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### VolumeAlertValue

```
[Browsable(false)]
[Range(0, 2147483647)]
public decimal VolumeAlertValue { get; set; }
```

#### Property Value

**decimal**

### VolumeAlertValueMoney

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? VolumeAlertValueMoney { get; set; }
```

#### Property Value

**string**

### VolumeColor

```
[Tab(TabName = "Visualization", TabOrder = 1, ResourceType = typeof(Strings))]
[Display(Name = "Volume", GroupName = "Visualization", Description = "VolumeColorDescription", Order = 230, ResourceType = typeof(Strings))]
public Color VolumeColor { get; set; }
```

#### Property Value

**Color**

### VolumePerSecondAlertFile

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "AlertFile", GroupName = "VolumePerSecondAlert", Description = "AlertFileDescription", Order = 1420, ResourceType = typeof(Strings))]
public string VolumePerSecondAlertFile { get; set; }
```

#### Property Value

**string**

### VolumePerSecondAlertValue

```
[Tab(TabName = "Alerts", TabOrder = 2, ResourceType = typeof(Strings))]
[Display(Name = "Filter", GroupName = "VolumePerSecondAlert", Description = "AlertFilterDescription", Order = 1410, ResourceType = typeof(Strings))]
[Range(0, 2147483647)]
public decimal VolumePerSecondAlertValue { get; set; }
```

#### Property Value

**decimal**

## Methods

### GetCursor(RenderControlMouseEventArgs)

 Gets the cursor to display when the mouse is over the chart object.

```
public override StdCursor GetCursor(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**[StdCursor](OFT.Rendering.StdCursor.md)**

 The standard cursor to display.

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

### ProcessMouseDown(RenderControlMouseEventArgs)

 Processes a mouse down event on the chart object.

```
public override bool ProcessMouseDown(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseMove(RenderControlMouseEventArgs)

 Processes a mouse move event on the chart object.

```
public override bool ProcessMouseMove(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.

### ProcessMouseUp(RenderControlMouseEventArgs)

 Processes a mouse up event on the chart object.

```
public override bool ProcessMouseUp(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

 The mouse event arguments.

#### Returns

**bool**

 `true` if the event was handled; otherwise, `false`.
