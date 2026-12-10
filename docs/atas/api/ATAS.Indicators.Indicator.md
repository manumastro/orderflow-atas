<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Indicator.html, scaricata il 2026-11-12 -->

# Class Indicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base class for custom indicators.

```
[DataContract]
public abstract class Indicator : ExtendedIndicator, INotifyPanelPropertyChanged, IPropertiesEditorOwner, IMarketTimeProvider
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 [BaseIndicator](ATAS.Indicators.BaseIndicator.md)

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

 Indicator

**Implements**

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

 [IPropertiesEditorOwner](ATAS.Indicators.IPropertiesEditorOwner.md)

 [IMarketTimeProvider](ATAS.Indicators.IMarketTimeProvider.md)

**Derived**

 [ACBW](ATAS.Indicators.Technical.ACBW.md)

 [ACDC](ATAS.Indicators.Technical.ACDC.md)

 [ACR](ATAS.Indicators.Technical.ACR.md)

 [AD](ATAS.Indicators.Technical.AD.md)

 [ADF](ATAS.Indicators.Technical.ADF.md)

 [ADR](ATAS.Indicators.Technical.ADR.md)

 [ADX](ATAS.Indicators.Technical.ADX.md)

 [ADXR](ATAS.Indicators.Technical.ADXR.md)

 [AMA](ATAS.Indicators.Technical.AMA.md)

 [ATR](ATAS.Indicators.Technical.ATR.md)

 [ATRN](ATAS.Indicators.Technical.ATRN.md)

 [AccountInfoDisplay](ATAS.Indicators.Technical.AccountInfoDisplay.md)

 [ActiveVolume](ATAS.Indicators.Technical.ActiveVolume.md)

 [AdaptiveBinaryWaveMA](ATAS.Indicators.Technical.AdaptiveBinaryWaveMA.md)

 [AdaptiveRsiAverage](ATAS.Indicators.Technical.AdaptiveRsiAverage.md)

 [Alligator](ATAS.Indicators.Technical.Alligator.md)

 [Angle](ATAS.Indicators.Technical.Angle.md)

 [AroonIndicator](ATAS.Indicators.Technical.AroonIndicator.md)

 [AroonOscillator](ATAS.Indicators.Technical.AroonOscillator.md)

 [AskBidBars](ATAS.Indicators.Technical.AskBidBars.md)

 [AverageDelta](ATAS.Indicators.Technical.AverageDelta.md)

 [AveragePriceBar](ATAS.Indicators.Technical.AveragePriceBar.md)

 [AwesomeOscillator](ATAS.Indicators.Technical.AwesomeOscillator.md)

 [BOP](ATAS.Indicators.Technical.BOP.md)

 [BWMA](ATAS.Indicators.Technical.BWMA.md)

 [BalanceOI](ATAS.Indicators.Technical.BalanceOI.md)

 [BandsEnvelope](ATAS.Indicators.Technical.BandsEnvelope.md)

 [BarDifference](ATAS.Indicators.Technical.BarDifference.md)

 [BarNumbering](ATAS.Indicators.Technical.BarNumbering.md)

 [BarRange](ATAS.Indicators.Technical.BarRange.md)

 [BarTimer](ATAS.Indicators.Technical.BarTimer.md)

 [BarVolumeFilter](ATAS.Indicators.Technical.BarVolumeFilter.md)

 [BarsPattern](ATAS.Indicators.Technical.BarsPattern.md)

 [BidAsk](ATAS.Indicators.Technical.BidAsk.md)

 [BidAskVR](ATAS.Indicators.Technical.BidAskVR.md)

 [BlockMA](ATAS.Indicators.Technical.BlockMA.md)

 [BollingerBands](ATAS.Indicators.Technical.BollingerBands.md)

 [BollingerBandsBandwidth](ATAS.Indicators.Technical.BollingerBandsBandwidth.md)

 [BollingerBandsPercent](ATAS.Indicators.Technical.BollingerBandsPercent.md)

 [BollingerSqueeze](ATAS.Indicators.Technical.BollingerSqueeze.md)

 [BollingerSqueezeV2](ATAS.Indicators.Technical.BollingerSqueezeV2.md)

 [BollingerSqueezeV3](ATAS.Indicators.Technical.BollingerSqueezeV3.md)

 [CAV](ATAS.Indicators.Technical.CAV.md)

 [CBI](ATAS.Indicators.Technical.CBI.md)

 [CCI](ATAS.Indicators.Technical.CCI.md)

 [CFO](ATAS.Indicators.Technical.CFO.md)

 [CMF](ATAS.Indicators.Technical.CMF.md)

 [CMO](ATAS.Indicators.Technical.CMO.md)

 [CMS](ATAS.Indicators.Technical.CMS.md)

 [CamarillaPivots](ATAS.Indicators.Technical.CamarillaPivots.md)

 [CandleStatistics](ATAS.Indicators.Technical.CandleStatistics.md)

 [ChaikinOscillator](ATAS.Indicators.Technical.ChaikinOscillator.md)

 [ChandeMomentum](ATAS.Indicators.Technical.ChandeMomentum.md)

 [ClusterSearch](ATAS.Indicators.Technical.ClusterSearch.md)

 [ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md)

 [ColorBarHighLow](ATAS.Indicators.Technical.ColorBarHighLow.md)

 [ColorBarOpenClose](ATAS.Indicators.Technical.ColorBarOpenClose.md)

 [CoppockCurve](ATAS.Indicators.Technical.CoppockCurve.md)

 [CotHigh](ATAS.Indicators.Technical.CotHigh.md)

 [CumulativeDailyVolume](ATAS.Indicators.Technical.CumulativeDailyVolume.md)

 [CumulativeDelta](ATAS.Indicators.Technical.CumulativeDelta.md)

 [CurrentPrice](ATAS.Indicators.Technical.CurrentPrice.md)

 [DEMA](ATAS.Indicators.Technical.DEMA.md)

 [DINeg](ATAS.Indicators.Technical.DINeg.md)

 [DIPos](ATAS.Indicators.Technical.DIPos.md)

 [DMI](ATAS.Indicators.Technical.DMI.md)

 [DOM](ATAS.Indicators.Technical.DOM.md)

 [DX](ATAS.Indicators.Technical.DX.md)

 [DailyChange](ATAS.Indicators.Technical.DailyChange.md)

 [DailyHighLow](ATAS.Indicators.Technical.DailyHighLow.md)

 [DailyLines](ATAS.Indicators.Technical.DailyLines.md)

 [DeMarker](ATAS.Indicators.Technical.DeMarker.md)

 [DeTrended](ATAS.Indicators.Technical.DeTrended.md)

 [DeTrendedDi](ATAS.Indicators.Technical.DeTrendedDi.md)

 [Delta](ATAS.Indicators.Technical.Delta.md)

 [DeltaColoredCandles](ATAS.Indicators.Technical.DeltaColoredCandles.md)

 [DeltaStrength](ATAS.Indicators.Technical.DeltaStrength.md)

 [DeltaTurnaround](ATAS.Indicators.Technical.DeltaTurnaround.md)

 [Demand](ATAS.Indicators.Technical.Demand.md)

 [Dispersion](ATAS.Indicators.Technical.Dispersion.md)

 [DividedByPrice](ATAS.Indicators.Technical.DividedByPrice.md)

 [DmIndex](ATAS.Indicators.Technical.DmIndex.md)

 [DmOscillator](ATAS.Indicators.Technical.DmOscillator.md)

 [DomPower](ATAS.Indicators.Technical.DomPower.md)

 [DomStrength](ATAS.Indicators.Technical.DomStrength.md)

 [Donchian](ATAS.Indicators.Technical.Donchian.md)

 [DoubleStochastic](ATAS.Indicators.Technical.DoubleStochastic.md)

 [DoubleStochasticBressert](ATAS.Indicators.Technical.DoubleStochasticBressert.md)

 [DtOscillator](ATAS.Indicators.Technical.DtOscillator.md)

 [DynamicLevels](ATAS.Indicators.Technical.DynamicLevels.md)

 [DynamicLevelsChannel](ATAS.Indicators.Technical.DynamicLevelsChannel.md)

 [EMA](ATAS.Indicators.Technical.EMA.md)

 [EMV](ATAS.Indicators.Technical.EMV.md)

 [ElderRay](ATAS.Indicators.Technical.ElderRay.md)

 [Ergodic](ATAS.Indicators.Technical.Ergodic.md)

 [Exhaustion](ATAS.Indicators.Technical.Exhaustion.md)

 [ExternalCharts](ATAS.Indicators.Technical.ExternalCharts.md)

 [FCV](ATAS.Indicators.Technical.FCV.md)

 [FairValueGap](ATAS.Indicators.Technical.FairValueGap.md)

 [FisherTransform](ATAS.Indicators.Technical.FisherTransform.md)

 [FisherTransformInverse](ATAS.Indicators.Technical.FisherTransformInverse.md)

 [FisherTransformInverseRsi](ATAS.Indicators.Technical.FisherTransformInverseRsi.md)

 [ForceIndex](ATAS.Indicators.Technical.ForceIndex.md)

 [Fractals](ATAS.Indicators.Technical.Fractals.md)

 [GMMA](ATAS.Indicators.Technical.GMMA.md)

 [Gaps](ATAS.Indicators.Technical.Gaps.md)

 [GreatestSwing](ATAS.Indicators.Technical.GreatestSwing.md)

 [HMA](ATAS.Indicators.Technical.HMA.md)

 [HRanges](ATAS.Indicators.Technical.HRanges.md)

 [HVR](ATAS.Indicators.Technical.HVR.md)

 [HeikenAshi](ATAS.Indicators.Technical.HeikenAshi.md)

 [HeikenAshiSmoothed](ATAS.Indicators.Technical.HeikenAshiSmoothed.md)

 [HerrickPayoff](ATAS.Indicators.Technical.HerrickPayoff.md)

 [HighLow](ATAS.Indicators.Technical.HighLow.md)

 [Highest](ATAS.Indicators.Technical.Highest.md)

 [HurstExponent](ATAS.Indicators.Technical.HurstExponent.md)

 [Ichimoku](ATAS.Indicators.Technical.Ichimoku.md)

 [ImbalanceRatio](ATAS.Indicators.Technical.ImbalanceRatio.md)

 [Inertia](ATAS.Indicators.Technical.Inertia.md)

 [Inertia2](ATAS.Indicators.Technical.Inertia2.md)

 [InitialBalance](ATAS.Indicators.Technical.InitialBalance.md)

 [InsideEqualsBar](ATAS.Indicators.Technical.InsideEqualsBar.md)

 [KAMA](ATAS.Indicators.Technical.KAMA.md)

 [KDJ](ATAS.Indicators.Technical.KDJ.md)

 [KdFast](ATAS.Indicators.Technical.KdFast.md)

 [KdSlow](ATAS.Indicators.Technical.KdSlow.md)

 [KeltnerChannel](ATAS.Indicators.Technical.KeltnerChannel.md)

 [Kurtosis](ATAS.Indicators.Technical.Kurtosis.md)

 [LinRegChannel](ATAS.Indicators.Technical.LinRegChannel.md)

 [LinRegSlope](ATAS.Indicators.Technical.LinRegSlope.md)

 [LinearReg](ATAS.Indicators.Technical.LinearReg.md)

 [Logo](ATAS.Indicators.Technical.Logo.md)

 [Lowest](ATAS.Indicators.Technical.Lowest.md)

 [MACD](ATAS.Indicators.Technical.MACD.md)

 [MFI](ATAS.Indicators.Technical.MFI.md)

 [MMed](ATAS.Indicators.Technical.MMed.md)

 [MSI](ATAS.Indicators.Technical.MSI.md)

 [MaDifference](ATAS.Indicators.Technical.MaDifference.md)

 [MaEnvelope](ATAS.Indicators.Technical.MaEnvelope.md)

 [MacdBbImproved](ATAS.Indicators.Technical.MacdBbImproved.md)

 [MacdBbStandart](ATAS.Indicators.Technical.MacdBbStandart.md)

 [MacdLeader](ATAS.Indicators.Technical.MacdLeader.md)

 [MacdVW](ATAS.Indicators.Technical.MacdVW.md)

 [MarginZones](ATAS.Indicators.Technical.MarginZones.md)

 [MarketFacilitation](ATAS.Indicators.Technical.MarketFacilitation.md)

 [MarketPower](ATAS.Indicators.Technical.MarketPower.md)

 [MaxLevels](ATAS.Indicators.Technical.MaxLevels.md)

 [McClellanOscillator](ATAS.Indicators.Technical.McClellanOscillator.md)

 [MeanDev](ATAS.Indicators.Technical.MeanDev.md)

 [Momentum](ATAS.Indicators.Technical.Momentum.md)

 [MomentumOscillator](ATAS.Indicators.Technical.MomentumOscillator.md)

 [MomentumTrend](ATAS.Indicators.Technical.MomentumTrend.md)

 [MovingAverage](ATAS.Indicators.Technical.MovingAverage.md)

 [MultiMarketPower](ATAS.Indicators.Technical.MultiMarketPower.md)

 [MurrayMath](ATAS.Indicators.Technical.MurrayMath.md)

 [MutualFundBars](ATAS.Indicators.Technical.MutualFundBars.md)

 [OBV](ATAS.Indicators.Technical.OBV.md)

 [OHLCPlus](ATAS.Indicators.Technical.OHLCPlus.md)

 [OIAnalyzer](ATAS.Indicators.Technical.OIAnalyzer.md)

 [OSMA](ATAS.Indicators.Technical.OSMA.md)

 [OpenInterest](ATAS.Indicators.Technical.OpenInterest.md)

 [OpenLine](ATAS.Indicators.Technical.OpenLine.md)

 [OrderBlock](ATAS.Indicators.Technical.OrderBlock.md)

 [OrderBookAlerts](ATAS.Indicators.Technical.OrderBookAlerts.md)

 [OrderFlow](ATAS.Indicators.Technical.OrderFlow.md)

 [OutsideBar](ATAS.Indicators.Technical.OutsideBar.md)

 [ParabolicSAR](ATAS.Indicators.Technical.ParabolicSAR.md)

 [PercentagePrice](ATAS.Indicators.Technical.PercentagePrice.md)

 [Pivots](ATAS.Indicators.Technical.Pivots.md)

 [PolarizedFractal](ATAS.Indicators.Technical.PolarizedFractal.md)

 [QQE](ATAS.Indicators.Technical.QQE.md)

 [QStick](ATAS.Indicators.Technical.QStick.md)

 [RMI](ATAS.Indicators.Technical.RMI.md)

 [RMO](ATAS.Indicators.Technical.RMO.md)

 [ROC](ATAS.Indicators.Technical.ROC.md)

 [RSI](ATAS.Indicators.Technical.RSI.md)

 [RVI](ATAS.Indicators.Technical.RVI.md)

 [RVI2](ATAS.Indicators.Technical.RVI2.md)

 [RWI](ATAS.Indicators.Technical.RWI.md)

 [Ratio](ATAS.Indicators.Technical.Ratio.md)

 [RelativeVigorIndex](ATAS.Indicators.Technical.RelativeVigorIndex.md)

 [RelativeVolume](ATAS.Indicators.Technical.RelativeVolume.md)

 [Repulse](ATAS.Indicators.Technical.Repulse.md)

 [RolloverDates](ATAS.Indicators.Technical.RolloverDates.md)

 [RoundNr](ATAS.Indicators.Technical.RoundNr.md)

 [SMA](ATAS.Indicators.Technical.SMA.md)

 [SMMA](ATAS.Indicators.Technical.SMMA.md)

 [SPVO](ATAS.Indicators.Technical.SPVO.md)

 [SWWMA](ATAS.Indicators.Technical.SWWMA.md)

 [SZMA](ATAS.Indicators.Technical.SZMA.md)

 [SampleCustomViewIndicator](ATAS.Indicators.Technical.SampleCustomViewIndicator.md)

 [SampleProperties](ATAS.Indicators.Technical.SampleProperties.md)

 [SchaffTrendCycle](ATAS.Indicators.Technical.SchaffTrendCycle.md)

 [SessionColor](ATAS.Indicators.Technical.SessionColor.md)

 [SpeedOfTape](ATAS.Indicators.Technical.SpeedOfTape.md)

 [SpreadVolume](ATAS.Indicators.Technical.SpreadVolume.md)

 [SqueezeMomentum](ATAS.Indicators.Technical.SqueezeMomentum.md)

 [StackedImbalance](ATAS.Indicators.Technical.StackedImbalance.md)

 [StarcBands](ATAS.Indicators.Technical.StarcBands.md)

 [StdDev](ATAS.Indicators.Technical.StdDev.md)

 [StdDevBands](ATAS.Indicators.Technical.StdDevBands.md)

 [StdErrBands](ATAS.Indicators.Technical.StdErrBands.md)

 [Stochastic](ATAS.Indicators.Technical.Stochastic.md)

 [StochasticDiNapoli](ATAS.Indicators.Technical.StochasticDiNapoli.md)

 [StochasticMomentum](ATAS.Indicators.Technical.StochasticMomentum.md)

 [StochasticRsi](ATAS.Indicators.Technical.StochasticRsi.md)

 [StohasticPercentile](ATAS.Indicators.Technical.StohasticPercentile.md)

 [SuperTrend](ATAS.Indicators.Technical.SuperTrend.md)

 [SwingHighLow](ATAS.Indicators.Technical.SwingHighLow.md)

 [SyntheticVix](ATAS.Indicators.Technical.SyntheticVix.md)

 [T3](ATAS.Indicators.Technical.T3.md)

 [TDSequential](ATAS.Indicators.Technical.TDSequential.md)

 [TEMA](ATAS.Indicators.Technical.TEMA.md)

 [TMA](ATAS.Indicators.Technical.TMA.md)

 [TRIX](ATAS.Indicators.Technical.TRIX.md)

 [TSI](ATAS.Indicators.Technical.TSI.md)

 [TVI](ATAS.Indicators.Technical.TVI.md)

 [TapePattern](ATAS.Indicators.Technical.TapePattern.md)

 [TradesOnChart](ATAS.Indicators.Technical.TradesOnChart.md)

 [TrueRange](ATAS.Indicators.Technical.TrueRange.md)

 [UltimateOscillator](ATAS.Indicators.Technical.UltimateOscillator.md)

 [UnfinishedAuctionMod](ATAS.Indicators.Technical.UnfinishedAuctionMod.md)

 [UpDownVolumeRatio](ATAS.Indicators.Technical.UpDownVolumeRatio.md)

 [VBRR](ATAS.Indicators.Technical.VBRR.md)

 [VPF](ATAS.Indicators.Technical.VPF.md)

 [VWAP](ATAS.Indicators.Technical.VWAP.md)

 [VWMA](ATAS.Indicators.Technical.VWMA.md)

 [VerticalGrid](ATAS.Indicators.Technical.VerticalGrid.md)

 [VerticalHorizontalFilter](ATAS.Indicators.Technical.VerticalHorizontalFilter.md)

 [VolatilityChaikins](ATAS.Indicators.Technical.VolatilityChaikins.md)

 [VolatilityHist](ATAS.Indicators.Technical.VolatilityHist.md)

 [VolatilityTrend](ATAS.Indicators.Technical.VolatilityTrend.md)

 [Volume](ATAS.Indicators.Technical.Volume.md)

 [VolumeIndex](ATAS.Indicators.Technical.VolumeIndex.md)

 [VolumePerTrade](ATAS.Indicators.Technical.VolumePerTrade.md)

 [VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md)

 [VolumeTrend](ATAS.Indicators.Technical.VolumeTrend.md)

 [VolumeZone](ATAS.Indicators.Technical.VolumeZone.md)

 [Vortex](ATAS.Indicators.Technical.Vortex.md)

 [VsaBetterVolume](ATAS.Indicators.Technical.VsaBetterVolume.md)

 [VsaWsd](ATAS.Indicators.Technical.VsaWsd.md)

 [WAD](ATAS.Indicators.Technical.WAD.md)

 [WAO](ATAS.Indicators.Technical.WAO.md)

 [WMA](ATAS.Indicators.Technical.WMA.md)

 [WPR](ATAS.Indicators.Technical.WPR.md)

 [WWMA](ATAS.Indicators.Technical.WWMA.md)

 [Watermark](ATAS.Indicators.Technical.Watermark.md)

 [Wavetrend](ATAS.Indicators.Technical.Wavetrend.md)

 [WeissWave](ATAS.Indicators.Technical.WeissWave.md)

 [WilliamsR](ATAS.Indicators.Technical.WilliamsR.md)

 [WoodiesCCI](ATAS.Indicators.Technical.WoodiesCCI.md)

 [ZLEMA](ATAS.Indicators.Technical.ZLEMA.md)

 [ZScore](ATAS.Indicators.Technical.ZScore.md)

 [Zigzag](ATAS.Indicators.Technical.Zigzag.md)

 [ChartStrategy](ATAS.Strategies.Chart.ChartStrategy.md)

**Inherited Members**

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

 [Extensions.GetDescription(BaseIndicator, bool, bool, bool, bool)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetDescription_ATAS_Indicators_BaseIndicator_System_Boolean_System_Boolean_System_Boolean_System_Boolean_)

 [Extensions.GetDescription(BaseIndicator, string, bool, bool, bool, bool)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetDescription_ATAS_Indicators_BaseIndicator_System_String_System_Boolean_System_Boolean_System_Boolean_System_Boolean_)

 [Extensions.GetIndicatorCandle(ExtendedIndicator, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetIndicatorCandle_ATAS_Indicators_ExtendedIndicator_System_Int32_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.Calculate(Indicator, int, decimal)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_Calculate_ATAS_Indicators_Indicator_System_Int32_System_Decimal_)

 [Extensions.DrawLabelOnPriceAxis(Indicator, RenderContext, string, int, RenderFont, Color, Color)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_DrawLabelOnPriceAxis_ATAS_Indicators_Indicator_OFT_Rendering_Context_RenderContext_System_String_System_Int32_OFT_Rendering_Tools_RenderFont_System_Drawing_Color_System_Drawing_Color_)

 [Extensions.IsNewIndicatorMonth(Indicator, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_IsNewIndicatorMonth_ATAS_Indicators_Indicator_System_Int32_)

 [Extensions.IsNewIndicatorSession(Indicator, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_IsNewIndicatorSession_ATAS_Indicators_Indicator_System_Int32_)

 [Extensions.IsNewIndicatorWeek(Indicator, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_IsNewIndicatorWeek_ATAS_Indicators_Indicator_System_Int32_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### Indicator(DataSeriesType)

 Initializes the indicator with a price series of the chart as the default source.

```
protected Indicator(DataSeriesType seriesType)
```

#### Parameters

**`seriesType` [DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

 The price series to take as the default source (Open, High, Low, Close, ...).

### Indicator(bool)

 Initializes the indicator.

```
protected Indicator(bool useCandles = false)
```

#### Parameters

**`useCandles` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to take the candles of the chart as the default source; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to take the
Close price series.

## Properties

### CalculationTimeFrame

 The timeframe the indicator calculates on (PLAT-4527). Default is
[Chart](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Chart) - the chart's own series. Any other value makes
the platform compute the indicator on that timeframe's series and project the values onto
the chart bars: every chart bar shows the value of the higher-timeframe candle it belongs
to, so the bars of the forming candle update live until it closes. Only shown in settings
when [SupportsCalculationTimeFrame](ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SupportsCalculationTimeFrame) is set and MTF data is
available; ignored otherwise.

Added in ATAS 8.0.15.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "TimeFrame", GroupName = "Calculation", Description = "CalculationTimeFrameDescription", Order = 15)]
public CandleSeriesTimeFrame CalculationTimeFrame { get; set; }
```

#### Property Value

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

### CalculationTimeFrameSmoothing

 When [CalculationTimeFrame](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_CalculationTimeFrame) is not the chart's, draws the projected values
as a continuous line: the value changes gradually across the chart bars of one
higher-timeframe candle and reaches the candle's value on its last bar. Off (the
default) repeats the candle's value on every bar it covers - steps.

Not in ATAS 8.0.15 yet: available from the next version.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "CalculationTimeFrameSmoothing", GroupName = "Calculation", Description = "CalculationTimeFrameSmoothingDescription", Order = 16)]
public bool CalculationTimeFrameSmoothing { get; set; }
```

#### Property Value

**bool**

### CandlesDataProvider

 Gets the candle series provider for other timeframes and instruments
(see [ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md)). Null when the host does not supply candle series.

Added in ATAS 8.0.15.

```
[Browsable(false)]
[IgnoreDataMember]
protected ICandlesDataProvider? CandlesDataProvider { get; }
```

#### Property Value

**[ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md)**

### Category

 Gets the category of the indicator from its System.ComponentModel.CategoryAttribute, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the
class has none.

```
[Browsable(false)]
[IgnoreDataMember]
public string? Category { get; }
```

#### Property Value

**string**

### ChartArea

 Gets the rectangle representing the chart area on the screen.

```
protected Rectangle ChartArea { get; }
```

#### Property Value

**Rectangle**

### ChartInfo

 Gets the chart information associated with the data provider.

```
[Browsable(false)]
[IgnoreDataMember]
public IChart? ChartInfo { get; }
```

#### Property Value

**[IChart](ATAS.Indicators.IChart.md)**

### ChartType

 Chart type

```
[Browsable(false)]
[IgnoreDataMember]
[Obsolete("Use ChartInfo.ChartType instead.")]
public string? ChartType { get; }
```

#### Property Value

**string**

### CumulativeDomAsks

 Gets the total volume of the asks in the market depth; use [MarketDepthInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_MarketDepthInfo) instead.

```
[Obsolete("Use MarketDepthInfo.CumulativeDomAsks instead.")]
protected decimal CumulativeDomAsks { get; }
```

#### Property Value

**decimal**

### CumulativeDomBids

 Gets the total volume of the bids in the market depth; use [MarketDepthInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_MarketDepthInfo) instead.

```
[Obsolete("Use MarketDepthInfo.CumulativeDomBids instead.")]
protected decimal CumulativeDomBids { get; }
```

#### Property Value

**decimal**

### DataPath

 Path to the working program folder

```
[Browsable(false)]
[IgnoreDataMember]
[Obsolete("Direct access to the platform data path is deprecated. Use IIndicatorStorage instead.")]
public string DataPath { get; }
```

#### Property Value

**string**

### FirstVisibleBarNumber

 Gets the bar number of the first visible bar on the chart.

```
protected int FirstVisibleBarNumber { get; }
```

#### Property Value

**int**

### IgnoreHistoryScale

 Gets or sets a value indicating whether the autoscale of the price panel takes only the last bar of the indicator
into account instead of every visible bar. For an indicator drawn on the price panel with its scale used.

Added in ATAS 8.0.15.

```
[Browsable(false)]
[IgnoreDataMember]
public bool IgnoreHistoryScale { get; set; }
```

#### Property Value

**bool**

### Instrument

 Instrument name

```
[Browsable(false)]
[IgnoreDataMember]
[Obsolete("Use InstrumentInfo.Instrument instead.")]
public string? Instrument { get; }
```

#### Property Value

**string**

### InstrumentInfo

 Gets the instrument information associated with the data provider.

```
[Browsable(false)]
[IgnoreDataMember]
protected IInstrumentInfo? InstrumentInfo { get; }
```

#### Property Value

**[IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)**

### InstrumentMarketDataProvider

 Gets the live market-data provider for other instruments
(see [IInstrumentMarketDataProvider](ATAS.Indicators.IInstrumentMarketDataProvider.md)). Null when the host does not supply it.

Added in ATAS 8.0.15.

```
[Browsable(false)]
[IgnoreDataMember]
protected IInstrumentMarketDataProvider? InstrumentMarketDataProvider { get; }
```

#### Property Value

**[IInstrumentMarketDataProvider](ATAS.Indicators.IInstrumentMarketDataProvider.md)**

### LastVisibleBarNumber

 Gets the bar number of the last visible bar on the chart.

```
protected int LastVisibleBarNumber { get; }
```

#### Property Value

**int**

### MarketDepthInfo

 Gets the market depth information provider associated with the data provider.

```
[Browsable(false)]
[IgnoreDataMember]
protected IMarketDepthInfoProvider? MarketDepthInfo { get; }
```

#### Property Value

**[IMarketDepthInfoProvider](ATAS.Indicators.IMarketDepthInfoProvider.md)**

### MouseLocationInfo

 Gets the information about the mouse location on the chart.

```
protected IMouseLocationInfo MouseLocationInfo { get; }
```

#### Property Value

**[IMouseLocationInfo](ATAS.Indicators.IMouseLocationInfo.md)**

### OptionsDataProvider

 Gets the options data provider for the chart's security (see [IOptionsDataProvider](ATAS.Indicators.IOptionsDataProvider.md)).
Null when the host does not supply options data.

Added in ATAS 8.0.15.

```
[Browsable(false)]
[IgnoreDataMember]
protected IOptionsDataProvider? OptionsDataProvider { get; }
```

#### Property Value

**[IOptionsDataProvider](ATAS.Indicators.IOptionsDataProvider.md)**

### PlatformSettings

 Gets the platform settings associated with the data provider.

```
[Browsable(false)]
[IgnoreDataMember]
public IPlatformSettings? PlatformSettings { get; }
```

#### Property Value

**[IPlatformSettings](ATAS.Indicators.IPlatformSettings.md)**

### StringFormat

 Price format

```
[Obsolete("Use ChartInfo.StringFormat instead.")]
protected string StringFormat { get; }
```

#### Property Value

**string**

### TickSize

 TickSize

```
[Obsolete("Use InstrumentInfo.TickSize instead.")]
protected decimal TickSize { get; }
```

#### Property Value

**decimal**

### TimeFrame

 Timeframe.

```
[Browsable(false)]
[IgnoreDataMember]
[Obsolete("Use ChartInfo.TimeFrame instead.")]
public string? TimeFrame { get; }
```

#### Property Value

**string**

### TradingManager

 Gets the trading manager associated with the data provider.

```
[Browsable(false)]
[IgnoreDataMember]
protected ITradingManager? TradingManager { get; }
```

#### Property Value

**[ITradingManager](ATAS.Indicators.ITradingManager.md)**

### TradingStatisticsProvider

 Gets the trading statistics provider associated with the data provider.

```
[Browsable(false)]
[IgnoreDataMember]
public ITradingStatisticsProvider? TradingStatisticsProvider { get; }
```

#### Property Value

**[ITradingStatisticsProvider](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md)**

### ValueAreaPercent

 Gets the value area percentage of the platform settings; use [PlatformSettings](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_PlatformSettings) instead.

```
[Browsable(false)]
[IgnoreDataMember]
[Obsolete("Use PlatformSettings.ValueAreaPercent instead.")]
public int ValueAreaPercent { get; }
```

#### Property Value

**int**

### VisibleBarsCount

 Gets the number of visible bars on the chart.

```
protected int VisibleBarsCount { get; }
```

#### Property Value

**int**

## Methods

### AddText(string, string, bool, int, decimal, Color, Color, Color, float, TextAlign, bool)

 Adds a drawing text element to the chart at the specified position.

```
protected DrawingText AddText(string tag, string text, bool isAbovePrice, int bar, decimal price, Color textColor, Color outlineColor, Color fillColor, float fontSize, DrawingText.TextAlign align, bool autoSize = false)
```

#### Parameters

**`tag` string**

 The tag associated with the text element.

**`text` string**

 The text content of the element.

**`isAbovePrice` bool**

 Specifies whether the text should be placed above the price.

**`bar` int**

 The bar number where the text will be placed.

**`price` decimal**

 The price at which the text will be placed.

**`textColor` Color**

 The color of the text.

**`outlineColor` Color**

 The color of the outline of the text.

**`fillColor` Color**

 The fill color of the text.

**`fontSize` float**

 The font size of the text.

**`align` [DrawingText](ATAS.Indicators.Drawing.DrawingText.md).[TextAlign](ATAS.Indicators.Drawing.DrawingText.TextAlign.md)**

 The alignment of the text.

**`autoSize` bool**

 Specifies whether the text size should be automatically adjusted.

#### Returns

**[DrawingText](ATAS.Indicators.Drawing.DrawingText.md)**

 The newly added [DrawingText](ATAS.Indicators.Drawing.DrawingText.md) element.

### AddText(string, string, bool, int, decimal, Color, Color, float, TextAlign, bool)

 Adds a drawing text element to the chart at the specified position.

```
protected DrawingText AddText(string tag, string text, bool isAbovePrice, int bar, decimal price, Color textColor, Color fillColor, float fontSize, DrawingText.TextAlign align, bool autoSize = false)
```

#### Parameters

**`tag` string**

 The tag associated with the text element.

**`text` string**

 The text content of the element.

**`isAbovePrice` bool**

 Specifies whether the text should be placed above the price.

**`bar` int**

 The bar number where the text will be placed.

**`price` decimal**

 The price at which the text will be placed.

**`textColor` Color**

 The color of the text.

**`fillColor` Color**

 The fill color of the text.

**`fontSize` float**

 The font size of the text.

**`align` [DrawingText](ATAS.Indicators.Drawing.DrawingText.md).[TextAlign](ATAS.Indicators.Drawing.DrawingText.TextAlign.md)**

 The alignment of the text.

**`autoSize` bool**

 Specifies whether the text size should be automatically adjusted.

#### Returns

**[DrawingText](ATAS.Indicators.Drawing.DrawingText.md)**

 The newly added [DrawingText](ATAS.Indicators.Drawing.DrawingText.md) element.

### AddText(string, string, bool, int, int, int, int, Color, Color, Color, float, TextAlign, bool)

 Adds a text label at a price given in ticks; use the overload that takes the price itself.

```
[Obsolete]
protected DrawingText AddText(string tag, string text, bool isAbovePrice, int bar, int price, int yOffset, int xOffset, Color textcolor, Color outlinecolor, Color fillcolor, float fontSize, DrawingText.TextAlign align, bool autoSize = false)
```

#### Parameters

**`tag` string**

 The unique identifier of the label.

**`text` string**

 The text.

**`isAbovePrice` bool**

 Whether the label is drawn above the price.

**`bar` int**

 The bar index.

**`price` int**

 The price in ticks (multiplied by the tick size of the instrument).

**`yOffset` int**

 The vertical offset in pixels.

**`xOffset` int**

 The horizontal offset in pixels.

**`textcolor` Color**

 The color of the text.

**`outlinecolor` Color**

 The color of the outline.

**`fillcolor` Color**

 The fill color.

**`fontSize` float**

 The font size.

**`align` [DrawingText](ATAS.Indicators.Drawing.DrawingText.md).[TextAlign](ATAS.Indicators.Drawing.DrawingText.TextAlign.md)**

 The alignment of the text.

**`autoSize` bool**

 Whether the size of the label follows the text.

#### Returns

**[DrawingText](ATAS.Indicators.Drawing.DrawingText.md)**

 The added label.

### DoActionInGuiThread(Action)

 Executes the specified action on the GUI thread.

```
protected void DoActionInGuiThread(Action action)
```

#### Parameters

**`action` Action**

 The action to execute on the GUI thread.

### GetMarketDepthSnapshot()

 Gets the current levels of the market depth; use [MarketDepthInfo](ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_MarketDepthInfo) instead.

```
[Obsolete("Use MarketDepthInfo.GetMarketDepthSnapshot() instead.")]
protected IEnumerable GetMarketDepthSnapshot()
```

#### Returns

**IEnumerable**

 The levels, or an empty sequence when the market depth is not available.

### IsNewMonth(int)

 Function returns new month flag.

```
protected bool IsNewMonth(int bar)
```

#### Parameters

**`bar` int**

 Bar number

#### Returns

**bool**

### IsNewSession(int)

 Function returns new session flag.

```
protected bool IsNewSession(int bar)
```

#### Parameters

**`bar` int**

 Bar number

#### Returns

**bool**

### IsNewWeek(int)

 Function returns new week flag.

```
protected bool IsNewWeek(int bar)
```

#### Parameters

**`bar` int**

 Bar number

#### Returns

**bool**

### OnApplyDefaultColors()

 Invoked to apply default colors to the drawing elements.

```
protected override void OnApplyDefaultColors()
```

#### Remarks

 This method can be overridden in derived classes to customize or set default color values for the drawing elements.
When this method is called, it is an opportunity for the derived class to apply its own default color scheme
to the drawing elements used in the specific implementation.

### OnDataProviderChanged(IIndicatorDataProvider?, IIndicatorDataProvider?)

 Added in ATAS 8.0.15.

```
protected override void OnDataProviderChanged(IIndicatorDataProvider? oldDataProvider, IIndicatorDataProvider? newDataProvider)
```

#### Parameters

**`oldDataProvider` [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 The old [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md) value.

**`newDataProvider` [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 The new [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md) value.

### OnSupportsCalculationTimeFrameChanged()

 Not in ATAS 8.0.15 yet: available from the next version.

```
protected override void OnSupportsCalculationTimeFrameChanged()
```

### OnValuationChanged()

 Called when an exchange rate, the money display currency or the instrument model changed
([Changed](ATAS.Indicators.IVolumeValuation.md#ATAS_Indicators_IVolumeValuation_Changed) of [Valuation](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_Valuation)).
Indicators that show volumes in money recalculate or redraw them here. May be called on any thread.

Not in ATAS 8.0.15 yet: available from the next version.

```
protected virtual void OnValuationChanged()
```

### RefreshData()

 Refreshes the data of the indicator. Override this method to update the indicator's data when necessary.

```
public virtual void RefreshData()
```
