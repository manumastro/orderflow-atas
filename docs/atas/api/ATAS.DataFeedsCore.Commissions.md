<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Commissions.html, scaricata il 2026-11-12 -->

# Namespace ATAS.DataFeedsCore.Commissions

### Classes

**[CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md)**

 A named set of commission rules assigned to accounts through [Commission](ATAS.DataFeedsCore.TradingOptions.md#ATAS_DataFeedsCore_TradingOptions_Commission). The ATAS
trading server charges the rules of the group on the trades of the account; see [CommissionRulesGroup](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md).

**[CommissionGroupItem](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md)**

 One rule of a [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md) in its saved form: the rule type and its serialized settings.

**[CommissionRulesGroup](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md)**

 The commission rules of one account, created from its [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md) by the ATAS trading server,
which charges them on the trades of the account. Exposed as [CommissionRulesGroup](ATAS.DataFeedsCore.Portfolio.md#ATAS_DataFeedsCore_Portfolio_CommissionRulesGroup).

### Interfaces

**[ICommissionRule](ATAS.DataFeedsCore.Commissions.ICommissionRule.md)**

 A commission rule of a [CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md): computes the commission charged on an order or a trade of
an account. [CommissionRulesGroup](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md) sums the results of its rules.
