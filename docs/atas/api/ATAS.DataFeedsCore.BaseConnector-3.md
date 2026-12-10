<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.BaseConnector-3.html, scaricata il 2026-11-12 -->

# Class BaseConnector

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 [BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md) with
[ISecurityPositionManager](ATAS.DataFeedsCore.ISecurityPositionManager.md) as the position manager type: the base class of most connectors.

```
public abstract class BaseConnector : BaseConnector, IDataFeedConnector, ILoggerSource, ISupportChangePosition, IMarketDataPublisher where TMessage : class where TPortfolioKey : notnull where TSecurityKey : notnull
```

#### Type Parameters

**`TMessage`**

 The type of the messages processed by the connector's queue.

**`TPortfolioKey`**

 The connector's key of a portfolio.

**`TSecurityKey`**

 The connector's key of a security.

**Inheritance**

 object

 BaseLoggerSource

 [BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md)<TMessage, TPortfolioKey, TSecurityKey, [ISecurityPositionManager](ATAS.DataFeedsCore.ISecurityPositionManager.md)>

 BaseConnector<TMessage, TPortfolioKey, TSecurityKey>

**Implements**

 [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)

 [ILoggerSource](Utils.Common.Logging.ILoggerSource.md)

 [ISupportChangePosition](ATAS.DataFeedsCore.ISupportChangePosition.md)

 [IMarketDataPublisher](ATAS.DataFeedsCore.IMarketDataPublisher.md)

**Derived**

 [AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.CanSubscribeMarketData(IDataFeedConnector)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_CanSubscribeMarketData_ATAS_DataFeedsCore_IDataFeedConnector_)

 [Extensions.CreateOrderToClosePosition(IDataFeedConnector, Position, decimal?, bool)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_CreateOrderToClosePosition_ATAS_DataFeedsCore_IDataFeedConnector_ATAS_DataFeedsCore_Position_System_Nullable_System_Decimal__System_Boolean_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### BaseConnector()

 Initializes the connector; the id generator starts from the milliseconds elapsed since local midnight.

```
protected BaseConnector()
```

### BaseConnector(long)

 Initializes the connector with the initial value of its id generator.

```
protected BaseConnector(long initialId)
```

#### Parameters

**`initialId` long**

 The initial value of `IdGenerator`.
