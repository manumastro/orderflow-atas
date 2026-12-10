<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.MultiMarketPower.html, scaricata il 2026-11-12 -->

# Class MultiMarketPower

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
[Display(ResourceType = typeof(Strings), Description = "MultiMarketPowerDescription")]
[HelpLink("https://help.atas.net/support/solutions/articles/72000602434")]
public class MultiMarketPower : Indicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 [Indicator](ATAS.Indicators.Indicator.md)

 MultiMarketPower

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

 [ExtendedIndicator.OnNewTrades(IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnNewTrades_System_Collections_Generic_IEnumerable_ATAS_Indicators_MarketDataArg__)

 [ExtendedIndicator.OnBestBidAskChanged(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnBestBidAskChanged_ATAS_Indicators_MarketDataArg_)

 [ExtendedIndicator.MarketDepthsChanged(IEnumerable)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketDepthsChanged_System_Collections_Generic_IEnumerable_ATAS_Indicators_MarketDataArg__)

 [ExtendedIndicator.MarketDepthChanged(MarketDataArg)](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketDepthChanged_ATAS_Indicators_MarketDataArg_)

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

### MultiMarketPower()

```
public MultiMarketPower()
```

## Properties

### Color1

```
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Filter1", Description = "LineColorDescription", Order = 150)]
public Color Color1 { get; set; }
```

#### Property Value

**Color**

### Color2

```
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Filter2", Description = "LineColorDescription", Order = 250)]
public Color Color2 { get; set; }
```

#### Property Value

**Color**

### Color3

```
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Filter3", Description = "LineColorDescription", Order = 350)]
public Color Color3 { get; set; }
```

#### Property Value

**Color**

### Color4

```
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Filter4", Description = "LineColorDescription", Order = 450)]
public Color Color4 { get; set; }
```

#### Property Value

**Color**

### Color5

```
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Filter5", Description = "LineColorDescription", Order = 550)]
public Color Color5 { get; set; }
```

#### Property Value

**Color**

### CumulativeTrades

```
[Display(ResourceType = typeof(Strings), Name = "CumulativeTrades", GroupName = "Filters", Description = "CumulativeTradesModeDescription", Order = 90)]
[PostValueMode(PostValueModes.Delayed, DelayMilliseconds = 500)]
public bool CumulativeTrades { get; set; }
```

#### Property Value

**bool**

### LineWidth1

```
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "Filter1", Description = "LineWidthDescription", Order = 160)]
[Range(1, 100)]
public int LineWidth1 { get; set; }
```

#### Property Value

**int**

### LineWidth2

```
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "Filter2", Description = "LineWidthDescription", Order = 260)]
[Range(1, 100)]
public int LineWidth2 { get; set; }
```

#### Property Value

**int**

### LineWidth3

```
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "Filter3", Description = "LineWidthDescription", Order = 360)]
[Range(1, 100)]
public int LineWidth3 { get; set; }
```

#### Property Value

**int**

### LineWidth4

```
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "Filter4", Description = "LineWidthDescription", Order = 460)]
[Range(1, 100)]
public int LineWidth4 { get; set; }
```

#### Property Value

**int**

### LineWidth5

```
[Display(ResourceType = typeof(Strings), Name = "LineWidth", GroupName = "Filter5", Description = "LineWidthDescription", Order = 560)]
[Range(1, 100)]
public int LineWidth5 { get; set; }
```

#### Property Value

**int**

### MaxVolume1

```
[Browsable(false)]
public decimal MaxVolume1 { get; set; }
```

#### Property Value

**decimal**

### MaxVolume1Money

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MaxVolume1Money { get; set; }
```

#### Property Value

**string**

### MaxVolume2

```
[Browsable(false)]
public decimal MaxVolume2 { get; set; }
```

#### Property Value

**decimal**

### MaxVolume2Money

```
[Browsable(false)]
public string? MaxVolume2Money { get; set; }
```

#### Property Value

**string**

### MaxVolume3

```
[Browsable(false)]
public decimal MaxVolume3 { get; set; }
```

#### Property Value

**decimal**

### MaxVolume3Money

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MaxVolume3Money { get; set; }
```

#### Property Value

**string**

### MaxVolume4

```
[Browsable(false)]
public decimal MaxVolume4 { get; set; }
```

#### Property Value

**decimal**

### MaxVolume4Money

```
[Browsable(false)]
public string? MaxVolume4Money { get; set; }
```

#### Property Value

**string**

### MaxVolume5

```
[Browsable(false)]
public decimal MaxVolume5 { get; set; }
```

#### Property Value

**decimal**

### MaxVolume5Money

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MaxVolume5Money { get; set; }
```

#### Property Value

**string**

### MaximumVolume1

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(ResourceType = typeof(Strings), Name = "MaximumVolume", GroupName = "Filter1", Description = "MaxVolumeFilterCommonDescription", Order = 140)]
public VolumeFilter MaximumVolume1 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MaximumVolume2

```
[Display(ResourceType = typeof(Strings), Name = "MaximumVolume", GroupName = "Filter2", Description = "MaxVolumeFilterCommonDescription", Order = 240)]
public VolumeFilter MaximumVolume2 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MaximumVolume3

```
[Display(ResourceType = typeof(Strings), Name = "MaximumVolume", GroupName = "Filter3", Description = "MaxVolumeFilterCommonDescription", Order = 340)]
public VolumeFilter MaximumVolume3 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MaximumVolume4

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(ResourceType = typeof(Strings), Name = "MaximumVolume", GroupName = "Filter4", Description = "MaxVolumeFilterCommonDescription", Order = 440)]
public VolumeFilter MaximumVolume4 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MaximumVolume5

```
[Display(ResourceType = typeof(Strings), Name = "MaximumVolume", GroupName = "Filter5", Description = "MaxVolumeFilterCommonDescription", Order = 540)]
public VolumeFilter MaximumVolume5 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinVolume1

```
[Browsable(false)]
public decimal MinVolume1 { get; set; }
```

#### Property Value

**decimal**

### MinVolume1Money

```
[Browsable(false)]
public string? MinVolume1Money { get; set; }
```

#### Property Value

**string**

### MinVolume2

```
[Browsable(false)]
public decimal MinVolume2 { get; set; }
```

#### Property Value

**decimal**

### MinVolume2Money

```
[Browsable(false)]
public string? MinVolume2Money { get; set; }
```

#### Property Value

**string**

### MinVolume3

```
[Browsable(false)]
public decimal MinVolume3 { get; set; }
```

#### Property Value

**decimal**

### MinVolume3Money

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MinVolume3Money { get; set; }
```

#### Property Value

**string**

### MinVolume4

```
[Browsable(false)]
public decimal MinVolume4 { get; set; }
```

#### Property Value

**decimal**

### MinVolume4Money

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MinVolume4Money { get; set; }
```

#### Property Value

**string**

### MinVolume5

```
[Browsable(false)]
public decimal MinVolume5 { get; set; }
```

#### Property Value

**decimal**

### MinVolume5Money

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? MinVolume5Money { get; set; }
```

#### Property Value

**string**

### MinimumVolume1

```
[Display(ResourceType = typeof(Strings), Name = "MinimumVolume", GroupName = "Filter1", Description = "MinVolumeFilterCommonDescription", Order = 130)]
public VolumeFilter MinimumVolume1 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinimumVolume2

```
[Display(ResourceType = typeof(Strings), Name = "MinimumVolume", GroupName = "Filter2", Description = "MinVolumeFilterCommonDescription", Order = 230)]
public VolumeFilter MinimumVolume2 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinimumVolume3

```
[Display(ResourceType = typeof(Strings), Name = "MinimumVolume", GroupName = "Filter3", Description = "MinVolumeFilterCommonDescription", Order = 330)]
public VolumeFilter MinimumVolume3 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinimumVolume4

```
[Display(ResourceType = typeof(Strings), Name = "MinimumVolume", GroupName = "Filter4", Description = "MinVolumeFilterCommonDescription", Order = 430)]
public VolumeFilter MinimumVolume4 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### MinimumVolume5

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(ResourceType = typeof(Strings), Name = "MinimumVolume", GroupName = "Filter5", Description = "MinVolumeFilterCommonDescription", Order = 530)]
public VolumeFilter MinimumVolume5 { get; set; }
```

#### Property Value

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

### UseFilter1

```
[Display(ResourceType = typeof(Strings), Name = "Enabled", GroupName = "Filter1", Description = "UseFilterDescription", Order = 100)]
public bool UseFilter1 { get; set; }
```

#### Property Value

**bool**

### UseFilter2

```
[Display(ResourceType = typeof(Strings), Name = "Enabled", GroupName = "Filter2", Description = "UseFilterDescription", Order = 200)]
public bool UseFilter2 { get; set; }
```

#### Property Value

**bool**

### UseFilter3

```
[Display(ResourceType = typeof(Strings), Name = "Enabled", GroupName = "Filter3", Description = "UseFilterDescription", Order = 300)]
public bool UseFilter3 { get; set; }
```

#### Property Value

**bool**

### UseFilter4

```
[Display(ResourceType = typeof(Strings), Name = "Enabled", GroupName = "Filter4", Description = "UseFilterDescription", Order = 400)]
public bool UseFilter4 { get; set; }
```

#### Property Value

**bool**

### UseFilter5

```
[Display(ResourceType = typeof(Strings), Name = "Enabled", GroupName = "Filter5", Description = "UseFilterDescription", Order = 500)]
public bool UseFilter5 { get; set; }
```

#### Property Value

**bool**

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

### OnCumulativeTrade(CumulativeTrade)

 Added in ATAS 8.0.15.

```
protected override void OnCumulativeTrade(CumulativeTrade trade)
```

#### Parameters

**`trade` [CumulativeTrade](ATAS.Indicators.CumulativeTrade.md)**

### OnCumulativeTradesResponse(CumulativeTradesRequest, IEnumerable)

 Called when a response for a cumulative trades request is received.

```
protected override void OnCumulativeTradesResponse(CumulativeTradesRequest request, IEnumerable cumulativeTrades)
```

#### Parameters

**`request` [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md)**

 The [CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md) object representing the original request.

**`cumulativeTrades` IEnumerable**

 The collection of [CumulativeTrade](ATAS.Indicators.CumulativeTrade.md) representing cumulative trades data.

### OnFinishRecalculate()

 The method is executed after the end of the calculation.

```
protected override void OnFinishRecalculate()
```

### OnNewTrade(MarketDataArg)

 Added in ATAS 8.0.15.

```
protected override void OnNewTrade(MarketDataArg trade)
```

#### Parameters

**`trade` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### OnUpdateCumulativeTrade(CumulativeTrade)

 Handles an update event for a cumulative trade represented by a [CumulativeTrade](ATAS.Indicators.CumulativeTrade.md) object.

```
protected override void OnUpdateCumulativeTrade(CumulativeTrade trade)
```

#### Parameters

**`trade` [CumulativeTrade](ATAS.Indicators.CumulativeTrade.md)**

 The [CumulativeTrade](ATAS.Indicators.CumulativeTrade.md) representing the updated cumulative trade data.

### OnValuationChanged()

 Not in ATAS 8.0.15 yet: available from the next version.

```
protected override void OnValuationChanged()
```
