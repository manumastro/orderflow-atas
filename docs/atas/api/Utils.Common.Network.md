<!-- Fonte: https://docs.atas.net/api/Utils.Common.Network.html, scaricata il 2026-11-12 -->

# Namespace Utils.Common.Network

### Classes

**[MovingAverage](Utils.Common.Network.MovingAverage.md)**

 Moving average calculator. Calculates average value of all given items
Safe to use in cross-thread environment

**[ReconnectionTimer](Utils.Common.Network.ReconnectionTimer.md)**

 Repeats connect attempts on a timer after a connection loss, with an interval that grows with the number of attempts
([Periods](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Periods)). Each [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) call allows one attempt: the owner calls [Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) again after
a failed attempt, and a tick that finds the connection established calls [Stop()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Stop).
[Start()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Start) and [Stop()](Utils.Common.Network.ReconnectionTimer.md#Utils_Common_Network_ReconnectionTimer_Stop) are thread-safe; the timer callbacks, including the connect delegate,
run on thread-pool threads.

### Interfaces

**[ITimeSyncManager](Utils.Common.Network.ITimeSyncManager.md)**

 Measures the offset between the clock of a server (or an NTP server) and the local clock and keeps it up to date.
A connector initializes it on connect, starts the periodic refresh while connected and stops it on disconnect.
