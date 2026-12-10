<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Pricing.html, scaricata il 2026-11-12 -->

# Namespace ATAS.DataFeedsCore.Pricing

### Classes

**[BlackScholesPricer](ATAS.DataFeedsCore.Pricing.BlackScholesPricer.md)**

 Closed-form Black-Scholes-Merton pricer for European options with an implied volatility solver.
Single implementation shared by the options board greeks, the options PnL calculator
and custom indicators (via the public indicator API).
Time to expiration is fractional (intraday), so 0DTE options keep a decreasing positive
time value during their last trading session.
Passing `dividendYield == rate` gives zero cost-of-carry (Black-76), the correct
convention for options on futures.

Added in ATAS 8.0.15.

### Structs

**[BlackScholesPricer.GreeksResult](ATAS.DataFeedsCore.Pricing.BlackScholesPricer.GreeksResult.md)**

 Price and greeks of an option calculated by [CalculateGreeks(OptionTypes, double, double, double, double, double, double)](ATAS.DataFeedsCore.Pricing.BlackScholesPricer.md#ATAS_DataFeedsCore_Pricing_BlackScholesPricer_CalculateGreeks_ATAS_DataFeedsCore_OptionTypes_System_Double_System_Double_System_Double_System_Double_System_Double_System_Double_).

Added in ATAS 8.0.15.
