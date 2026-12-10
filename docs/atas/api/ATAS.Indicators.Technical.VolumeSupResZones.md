<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.VolumeSupResZones.html, scaricata il 2026-11-12 -->

# Class VolumeSupResZones

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
[Display(ResourceType = typeof(Strings), Description = "VolumeSupResZonesDescription")]
[HelpLink("https://help.atas.net/support/solutions/articles/72000619397")]
public class VolumeSupResZones : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 VolumeSupResZones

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

### VolumeSupResZones()

```
public VolumeSupResZones()
```

## Properties

### AlertBGColor

```
[Display(ResourceType = typeof(Strings), Name = "BackGround", GroupName = "Alerts", Description = "AlertFillColorDescription")]
[DataMember]
public Color AlertBGColor { get; set; }
```

#### Property Value

**Color**

### AlertFile

```
[Display(ResourceType = typeof(Strings), Name = "AlertFile", GroupName = "Alerts", Description = "AlertFileDescription")]
public string AlertFile { get; set; }
```

#### Property Value

**string**

### AlertForeColor

```
[Display(ResourceType = typeof(Strings), Name = "Foreground", GroupName = "Alerts", Description = "AlertTextColorDescription")]
[DataMember]
public Color AlertForeColor { get; set; }
```

#### Property Value

**Color**

### DisplayMode1

```
[Display(ResourceType = typeof(Strings), Name = "DisplayMode", GroupName = "TimeFrame1", Description = "ElementDisplayModeDescription")]
public VolumeSupResZones.DisplayMode DisplayMode1 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[DisplayMode](ATAS.Indicators.Technical.VolumeSupResZones.DisplayMode.md)**

### DisplayMode2

```
[Display(ResourceType = typeof(Strings), Name = "DisplayMode", GroupName = "TimeFrame2", Description = "ElementDisplayModeDescription")]
public VolumeSupResZones.DisplayMode DisplayMode2 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[DisplayMode](ATAS.Indicators.Technical.VolumeSupResZones.DisplayMode.md)**

### DisplayMode3

```
[Display(ResourceType = typeof(Strings), Name = "DisplayMode", GroupName = "TimeFrame3", Description = "ElementDisplayModeDescription")]
public VolumeSupResZones.DisplayMode DisplayMode3 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[DisplayMode](ATAS.Indicators.Technical.VolumeSupResZones.DisplayMode.md)**

### DisplayMode4

```
[Display(ResourceType = typeof(Strings), Name = "DisplayMode", GroupName = "TimeFrame4", Description = "ElementDisplayModeDescription")]
public VolumeSupResZones.DisplayMode DisplayMode4 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[DisplayMode](ATAS.Indicators.Technical.VolumeSupResZones.DisplayMode.md)**

### ExtendLast

```
[Display(ResourceType = typeof(Strings), Name = "ExtendLast", GroupName = "General", Description = "ExtendLastDescription")]
public bool ExtendLast { get; set; }
```

#### Property Value

**bool**

### ExtendPrevious

```
[Display(ResourceType = typeof(Strings), Name = "ExtendPrevious", GroupName = "General", Description = "ExtendPreviousDescription")]
public bool ExtendPrevious { get; set; }
```

#### Property Value

**bool**

### HLLineStyle

```
[Display(ResourceType = typeof(Strings), Name = "LineStyle", GroupName = "HighLow", Description = "LineDashStyleDescription")]
public LineDashStyle HLLineStyle { get; set; }
```

#### Property Value

**[LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)**

### HLLineWidth

```
[Range(1, 20)]
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "HighLow", Description = "LineWidthDescription")]
public int HLLineWidth { get; set; }
```

#### Property Value

**int**

### LabelLocation

```
[Display(ResourceType = typeof(Strings), Name = "LabelLocation", GroupName = "General", Description = "LabelLocationDescription")]
public VolumeSupResZones.LabelLocations LabelLocation { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[LabelLocations](ATAS.Indicators.Technical.VolumeSupResZones.LabelLocations.md)**

### LabelTextSize

```
[Range(1, 50)]
[Display(ResourceType = typeof(Strings), Name = "TextSize", GroupName = "General", Description = "TextSizeDescription")]
public int LabelTextSize { get; set; }
```

#### Property Value

**int**

### OCLineStyle

```
[Display(ResourceType = typeof(Strings), Name = "LineStyle", GroupName = "OpenClose", Description = "LineDashStyleDescription")]
public LineDashStyle OCLineStyle { get; set; }
```

#### Property Value

**[LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)**

### OCLineWidth

```
[Range(1, 20)]
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "OpenClose", Description = "LineWidthDescription")]
public int OCLineWidth { get; set; }
```

#### Property Value

**int**

### ResColor1

```
[Display(ResourceType = typeof(Strings), Name = "ResistanceColor", GroupName = "TimeFrame1", Description = "ResistanceColorDescription")]
public Color ResColor1 { get; set; }
```

#### Property Value

**Color**

### ResColor2

```
[Display(ResourceType = typeof(Strings), Name = "ResistanceColor", GroupName = "TimeFrame2", Description = "ResistanceColorDescription")]
public Color ResColor2 { get; set; }
```

#### Property Value

**Color**

### ResColor3

```
[Display(ResourceType = typeof(Strings), Name = "ResistanceColor", GroupName = "TimeFrame3", Description = "ResistanceColorDescription")]
public Color ResColor3 { get; set; }
```

#### Property Value

**Color**

### ResColor4

```
[Display(ResourceType = typeof(Strings), Name = "ResistanceColor", GroupName = "TimeFrame4", Description = "ResistanceColorDescription")]
public Color ResColor4 { get; set; }
```

#### Property Value

**Color**

### ShowHLLines

```
[Display(ResourceType = typeof(Strings), Name = "ShowLines", GroupName = "HighLow", Description = "IsNeedShowLinesDescription")]
public bool ShowHLLines { get; set; }
```

#### Property Value

**bool**

### ShowOCLines

```
[Display(ResourceType = typeof(Strings), Name = "ShowLines", GroupName = "OpenClose", Description = "IsNeedShowLinesDescription")]
public bool ShowOCLines { get; set; }
```

#### Property Value

**bool**

### ShowTimeFrameLabel

```
[Display(ResourceType = typeof(Strings), Name = "ShowTimeFrameLabel", GroupName = "General", Description = "IsNeedShowLabelDescription")]
public bool ShowTimeFrameLabel { get; set; }
```

#### Property Value

**bool**

### SmaPeriod1

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "SMAPeriod", GroupName = "TimeFrame1", Description = "PeriodDescription")]
public int SmaPeriod1 { get; set; }
```

#### Property Value

**int**

### SmaPeriod2

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "SMAPeriod", GroupName = "TimeFrame2", Description = "PeriodDescription")]
public int SmaPeriod2 { get; set; }
```

#### Property Value

**int**

### SmaPeriod3

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "SMAPeriod", GroupName = "TimeFrame3", Description = "PeriodDescription")]
public int SmaPeriod3 { get; set; }
```

#### Property Value

**int**

### SmaPeriod4

```
[Range(1, 2147483647)]
[Display(ResourceType = typeof(Strings), Name = "SMAPeriod", GroupName = "TimeFrame4", Description = "PeriodDescription")]
public int SmaPeriod4 { get; set; }
```

#### Property Value

**int**

### SupColor1

```
[Display(ResourceType = typeof(Strings), Name = "SupportColor", GroupName = "TimeFrame1", Description = "SupportColorDescription")]
public Color SupColor1 { get; set; }
```

#### Property Value

**Color**

### SupColor2

```
[Display(ResourceType = typeof(Strings), Name = "SupportColor", GroupName = "TimeFrame2", Description = "SupportColorDescription")]
public Color SupColor2 { get; set; }
```

#### Property Value

**Color**

### SupColor3

```
[Display(ResourceType = typeof(Strings), Name = "SupportColor", GroupName = "TimeFrame3", Description = "SupportColorDescription")]
public Color SupColor3 { get; set; }
```

#### Property Value

**Color**

### SupColor4

```
[Display(ResourceType = typeof(Strings), Name = "SupportColor", GroupName = "TimeFrame4", Description = "SupportColorDescription")]
public Color SupColor4 { get; set; }
```

#### Property Value

**Color**

### TimeFrameType1

```
[Display(ResourceType = typeof(Strings), Name = "TimeFrame", GroupName = "TimeFrame1", Description = "SelectTimeframeDescription")]
public VolumeSupResZones.TimeFrameScale TimeFrameType1 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[TimeFrameScale](ATAS.Indicators.Technical.VolumeSupResZones.TimeFrameScale.md)**

### TimeFrameType2

```
[Display(ResourceType = typeof(Strings), Name = "TimeFrame", GroupName = "TimeFrame2", Description = "SelectTimeframeDescription")]
public VolumeSupResZones.TimeFrameScale TimeFrameType2 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[TimeFrameScale](ATAS.Indicators.Technical.VolumeSupResZones.TimeFrameScale.md)**

### TimeFrameType3

```
[Display(ResourceType = typeof(Strings), Name = "TimeFrame", GroupName = "TimeFrame3", Description = "SelectTimeframeDescription")]
public VolumeSupResZones.TimeFrameScale TimeFrameType3 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[TimeFrameScale](ATAS.Indicators.Technical.VolumeSupResZones.TimeFrameScale.md)**

### TimeFrameType4

```
[Display(ResourceType = typeof(Strings), Name = "TimeFrame", GroupName = "TimeFrame4", Description = "SelectTimeframeDescription")]
public VolumeSupResZones.TimeFrameScale TimeFrameType4 { get; set; }
```

#### Property Value

**[VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md).[TimeFrameScale](ATAS.Indicators.Technical.VolumeSupResZones.TimeFrameScale.md)**

### UseAlert

```
[Display(ResourceType = typeof(Strings), Name = "UseAlert", GroupName = "Alerts", Description = "UseAlertDescription")]
public bool UseAlert { get; set; }
```

#### Property Value

**bool**

### ZoneTransparency1

```
[Range(0, 10)]
[Display(ResourceType = typeof(Strings), Name = "Transparency", GroupName = "TimeFrame1", Description = "VisualObjectsTransparencyDescription")]
public int ZoneTransparency1 { get; set; }
```

#### Property Value

**int**

### ZoneTransparency2

```
[Range(0, 10)]
[Display(ResourceType = typeof(Strings), Name = "Transparency", GroupName = "TimeFrame2", Description = "VisualObjectsTransparencyDescription")]
public int ZoneTransparency2 { get; set; }
```

#### Property Value

**int**

### ZoneTransparency3

```
[Range(0, 10)]
[Display(ResourceType = typeof(Strings), Name = "Transparency", GroupName = "TimeFrame3", Description = "VisualObjectsTransparencyDescription")]
public int ZoneTransparency3 { get; set; }
```

#### Property Value

**int**

### ZoneTransparency4

```
[Range(0, 10)]
[Display(ResourceType = typeof(Strings), Name = "Transparency", GroupName = "TimeFrame4", Description = "VisualObjectsTransparencyDescription")]
public int ZoneTransparency4 { get; set; }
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

### OnRecalculate()

 The method is executed before a new calculation.

```
protected override void OnRecalculate()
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
