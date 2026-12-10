<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ConnectionRefusalReason.html, scaricata il 2026-11-12 -->

# Enum ConnectionRefusalReason

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Why the counterparty refused the connection in a way that a retry cannot fix.
An error carrying one of these (see [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md)) stops the automatic
reconnection of [BaseConnector](ATAS.DataFeedsCore.BaseConnector-3.md): the user has to act first.

Added in ATAS 8.0.15.

```
public enum ConnectionRefusalReason
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`CredentialsRejected = 0`**

 The credentials were rejected: wrong login or password, disabled account, revoked or expired API key.
The user has to fix the connection settings and connect again.

**`SessionTakenOver = 1`**

 The counterparty closed this session because another login with the same credentials took it over,
or refused the login because such a session is already open. Reconnecting would only fight that session.
