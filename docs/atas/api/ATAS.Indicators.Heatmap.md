<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.html, scaricata il 2026-11-12 -->

# Namespace ATAS.Indicators.Heatmap

### Classes

**[HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator.md)**

 Author-facing entry points for the heatmap indicator API. The non-generic
`HeatmapIndicator` coexists with the generic
[HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md) base class — different arities
disambiguate them at the type system level.

Added in ATAS 8.0.15.

**[HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)**

 Payload for [RaiseAlertAsync(HeatmapIndicatorAlert, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RaiseAlertAsync_ATAS_Indicators_Heatmap_HeatmapIndicatorAlert_System_Threading_CancellationToken_). Colors are
renderer-neutral hex strings (#AARRGGBB / #RRGGBB) like the rest of the heatmap
indicator payloads; null colors fall back to the alert window defaults.

Added in ATAS 8.0.15.

**[HeatmapIndicatorAttribute](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md)**

 Marks a class as a heatmap indicator type and supplies discovery metadata.
Apply to a concrete class that derives from [HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md)
(or implements [IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md) directly).

Added in ATAS 8.0.15.

**[HeatmapIndicatorColors](ATAS.Indicators.Heatmap.HeatmapIndicatorColors.md)**

 Small colour helpers for heatmap indicator settings and visual overrides.
They keep indicator assemblies from duplicating platform-internal colour
parsing code.

Added in ATAS 8.0.15.

**[HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md)**

 Fluent builder that produces an immutable [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)
alongside the typed visual / series handles required by the state builder.
Single-shot: each builder yields exactly one descriptor via [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done);
further mutation throws.

Added in ATAS 8.0.15.

**[HeatmapIndicatorFallbackReWarmGuard](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md)**

 State holder for indicators whose calculation is anchored at the real data
start (e.g. CVD `FromDataStart`, VWAP `FromDataStart`) and may
receive a fallback-range warm-up before the host knows the real data start.
Encapsulates the latch protocol so the indicator does not have to track
three flags and an inline check by hand.

Usage:

- Construct once per instance, typically as a readonly field.
- Call [Reset()](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_Reset) from `ResetAsync`.
- Call [OnWarmedUp(HeatmapIndicatorWarmupRequest)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_OnWarmedUp_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_) from `WarmUpAsync` with the
incoming request — the guard captures [IsFallbackRange](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_IsFallbackRange)
and re-arms the latch.
- Call [ShouldRequestReWarm(HeatmapTickBatch)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_ShouldRequestReWarm_OFT_Rendering_Heatmap_HeatmapTickBatch_) from `ProcessTicksAsync`
after processing the batch; if it returns `true`, await
[RequestReWarmAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestReWarmAsync_System_String_System_Threading_CancellationToken_).

The guard latches per warm-up cycle: [ShouldRequestReWarm(HeatmapTickBatch)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_ShouldRequestReWarm_OFT_Rendering_Heatmap_HeatmapTickBatch_)
returns `true` at most once between two [OnWarmedUp(HeatmapIndicatorWarmupRequest)](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md#ATAS_Indicators_Heatmap_HeatmapIndicatorFallbackReWarmGuard_OnWarmedUp_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_) calls,
so repeated tick batches do not re-trigger. A fresh warm-up re-arms the
latch for the next fallback episode.

Threading: per-instance, lock-free. The platform serialises calls on a
single indicator instance, which is also the only valid caller of this
guard.

Added in ATAS 8.0.15.

**[HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)**

 Strongly typed handle for a series within a visual. Returned from
[Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, Func, HeatmapIndicatorVisualStyle?, string?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md#ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_Series__1_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_OFT_Rendering_Heatmap_HeatmapIndicatorValueKind_System_Func___0_System_Decimal__OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_System_String_System_String_);
the constructor is internal so authors cannot fabricate one.
`TValue` is the indicator-internal sample type — what
the indicator's calculation produces. The handle also carries the
projection that converts the typed sample to a renderer-facing
decimal; the lease applies the projection inline on every
Append so the chunked storage holds decimal samples ready for the renderer.

Added in ATAS 8.0.15.

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 Strongly typed handle for a visual added to a descriptor via
[HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md). The handle captures the
owning descriptor's identity so the state builder can reject handles
from a different descriptor at runtime, and the constructor is internal
so authors cannot fabricate handles by hand.

Added in ATAS 8.0.15.

**[HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md)**

 Strongly typed base for indicator authors. Bridges to the non-generic
[IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md) with a single explicit cast, so derived
classes work against typed settings.

Added in ATAS 8.0.15.

**[HeatmapLeaseMisuseException](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.md)**

 Thrown when an indicator misuses the visual-state lease API. Distinct
from a plain System.InvalidOperationException so call sites can
catch lease misuse separately from generic invalid-operation errors,
and tests can assert on [Reason](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.md#ATAS_Indicators_Heatmap_HeatmapLeaseMisuseException_Reason) instead of message text.

Added in ATAS 8.0.15.

**[HeatmapMboDataSnapshot](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md)**

 Immutable raw MBO store snapshot shared by all indicator instances.
Records are detached from the provider before publication.

Added in ATAS 8.0.15.

**[HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

 Payload for [OnHistoricalDataLoadedAsync(HeatmapWorkingRangeUpdate, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapHistoricalDataLoadedConsumer.md#ATAS_Indicators_Heatmap_IHeatmapHistoricalDataLoadedConsumer_OnHistoricalDataLoadedAsync_ATAS_Indicators_Heatmap_HeatmapWorkingRangeUpdate_System_Threading_CancellationToken_).
The host fired the load; the indicator decides whether to react.

Added in ATAS 8.0.15.

### Structs

**[HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**

 A rectangular slice of the heatmap timeline currently visible to the
user. Carried by [Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport).
[PixelWidth](ATAS.Indicators.Heatmap.HeatmapViewport.md#ATAS_Indicators_Heatmap_HeatmapViewport_PixelWidth) is the rendered horizontal extent in physical
pixels (DPI-corrected) — useful for choosing decimation step.

Added in ATAS 8.0.15.

### Interfaces

**[IHeatmapDisposableIndicator](ATAS.Indicators.Heatmap.IHeatmapDisposableIndicator.md)**

 Optional capability: receive a deterministic disposal signal. The
supervisor invokes [DisposeAsync(CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapDisposableIndicator.md#ATAS_Indicators_Heatmap_IHeatmapDisposableIndicator_DisposeAsync_System_Threading_CancellationToken_) on the instance's own
consumer task — serialised against any other in-flight call, observing
the per-call timeout — when the instance is removed via
`HeatmapIndicatorsController.RemoveInstanceAsync` or when the
controller itself is disposed.

Added in ATAS 8.0.15.

**[IHeatmapHistoricalDataLoadedConsumer](ATAS.Indicators.Heatmap.IHeatmapHistoricalDataLoadedConsumer.md)**

 Optional capability: receive a notification when the host's working
data range expanded backward (e.g. user panned into history that
triggered a load). Implement only if the indicator needs to rebuild
or refill calculation state across newly-loaded historical samples.
Typical reaction: take a lease, `Clear()`, refill from new
historical range, dispose lease — the front stays visible across
the rebuild.

Added in ATAS 8.0.15.

**[IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md)**

 Non-generic runtime contract used by the platform, catalogue, and
controller. Indicator authors should derive from
[HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md) instead of implementing this
interface directly.

New here? Read `Indicators/Heatmap/README.md` first — it contains a
five-minute quickstart, the lifecycle reference, the threading
contract, and pointers to working reference indicators. The full
architecture is documented in `docs/Heatmap/HeatmapIndicatorsDesign.md`.

Added in ATAS 8.0.15.

**[IHeatmapIndicatorContext](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md)**

 Live runtime context exposed to a heatmap indicator. Unlike the v1
`HeatmapIndicatorContext` record (snapshot at reset), this is a
read-only interface whose properties reflect the host's current state
at every read. Indicators query it on demand — there are no
"context changed" events because the most volatile field
([Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport)) updates every render frame and a cross-thread
notification per change would dominate the cost.

Stable across the indicator's lifetime: [InstrumentId](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_InstrumentId),
[TickSize](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_TickSize), [LotSize](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_LotSize), [TimeZone](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_TimeZone),
[TradingSessionId](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_TradingSessionId). A change in any of these triggers a
platform-initiated reset before the context reports the new value.

Updates as data flows: [DataStartTimeNanos](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_DataStartTimeNanos) moves backward
when historical data loads (a separate
`OnHistoricalDataLoadedAsync` notification fires for indicators
that need to react), [DataEndTimeNanos](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_DataEndTimeNanos) tracks the latest
loaded timestamp (null in live mode = wall-clock now).

Updates per frame in live mode: [Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport). Indicators
MUST treat the viewport as a hint (e.g. for decimation decisions);
it MUST NOT be used for correctness — there is no guarantee the
viewport read inside one callback matches the one the renderer
drew with.

Added in ATAS 8.0.15.

**[IHeatmapIndicatorRuntime](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md)**

 Runtime handle the platform passes to indicators at warm-up / reset
time. Lets the indicator drive its own re-warm or full state reset
from any of its async methods. The handle is rebound on every reset,
so indicators MUST NOT retain a runtime reference across
[OnStateResetNotificationAsync(IHeatmapIndicatorContext, IHeatmapIndicatorRuntime, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_OnStateResetNotificationAsync_ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_System_Threading_CancellationToken_) calls.

Added in ATAS 8.0.15.

**[IHeatmapMboConsumer](ATAS.Indicators.Heatmap.IHeatmapMboConsumer.md)**

 Optional capability for indicators that aggregate Market-By-Order
analytics. The platform supplies one shared raw snapshot to every active
consumer; each instance applies its own settings and publishes its own
visual payload.

Added in ATAS 8.0.15.

**[IHeatmapMboDataSource](ATAS.Indicators.Heatmap.IHeatmapMboDataSource.md)**

 Shared, ref-counted MBO source exposed by the active heatmap context.
Subscribing does not imply one provider subscription per callback: the
platform multiplexes all subscriptions over one instrument MBO-core lease.

Added in ATAS 8.0.15.

**[IHeatmapMboDataSubscription](ATAS.Indicators.Heatmap.IHeatmapMboDataSubscription.md)**

 Consumer lease returned by [Subscribe(Action)](ATAS.Indicators.Heatmap.IHeatmapMboDataSource.md#ATAS_Indicators_Heatmap_IHeatmapMboDataSource_Subscribe_System_Action_ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot__).
Disposing the last lease lets the platform tear down its MBO-core
subscription and heartbeat.

Added in ATAS 8.0.15.

**[IHeatmapPanelHeightSettings](ATAS.Indicators.Heatmap.IHeatmapPanelHeightSettings.md)**

 Marker contract for heatmap indicator settings DTOs that expose a
user-resizable sub-panel height. Implementing this interface opts the
indicator into mouse-driven panel resize propagation: when the user
drags the sub-panel divider in the renderer the host writes the new
value back here, persists the settings, and re-configures the runner,
so the height survives the settings round-trip.

Added in ATAS 8.0.15.

**[IHeatmapProfileConsumer](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md)**

 Optional capability: receive market-profile snapshots (POC, value area, OHLC) for the profile periods the
instance declares in [GetRequiredProfilePeriods()](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md#ATAS_Indicators_Heatmap_IHeatmapProfileConsumer_GetRequiredProfilePeriods).

Added in ATAS 8.0.15.

**[IHeatmapSeriesLease](ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.md)**

 Per-series mutation surface inside the lease. Append, replace, clear,
and trim operations are buffered to the back-stage and become visible
to the renderer on lease disposal.

Added in ATAS 8.0.15.

**[IHeatmapSeriesStateNode](ATAS.Indicators.Heatmap.IHeatmapSeriesStateNode.md)**

 Read-only handle to a series within an [IHeatmapVisualStateNode](ATAS.Indicators.Heatmap.IHeatmapVisualStateNode.md).
The renderer iterates committed samples through this interface; mutation
goes through the lease ([Series(HeatmapIndicatorSeriesHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualLease_Series__1_ATAS_Indicators_Heatmap_HeatmapIndicatorSeriesHandle___0__)).

Added in ATAS 8.0.15.

**[IHeatmapTimerConsumer](ATAS.Indicators.Heatmap.IHeatmapTimerConsumer.md)**

 Optional capability: receive periodic timer ticks. Most indicators do
not need this; only opt in if the indicator must do work on a wall clock
rather than in response to incoming data — for example, to expire stale
state at session boundaries when no trade tick has arrived to wake the
indicator up.

Added in ATAS 8.0.15.

**[IHeatmapTradeTickConsumer](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md)**

 Optional capability: receive live trades in batches through [ProcessTicksAsync(HeatmapTickBatch, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md#ATAS_Indicators_Heatmap_IHeatmapTradeTickConsumer_ProcessTicksAsync_OFT_Rendering_Heatmap_HeatmapTickBatch_System_Threading_CancellationToken_).
Most heatmap indicators implement it.

Added in ATAS 8.0.15.

**[IHeatmapVisualLease](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md)**

 Per-visual mutation surface inside the lease. Style and presentation
are mutable properties on the lease; series content is mutated through
[Series(HeatmapIndicatorSeriesHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualLease_Series__1_ATAS_Indicators_Heatmap_HeatmapIndicatorSeriesHandle___0__).

Added in ATAS 8.0.15.

**[IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md)**

 Persistent visual state owned by a single indicator instance and read
by the renderer at frame rate. Created by the platform from the
indicator's [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md) and bound to the
indicator via [State](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_State); the same
reference is valid for the entire lifetime of the runner. Resets
(instrument switch, explicit `RequestStateResetAsync`) clear the
content of every series but do NOT replace the state instance.

Mutation goes through [BeginUpdate()](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_BeginUpdate); reads from the renderer
are wait-free over the front-committed portion of every series. The
detailed contract — including the front/back buffer model, the
chunked append-only storage, lease exclusivity, and the version
counter — is documented in `docs/Heatmap/HeatmapIndicatorsDesign.md`.

Added in ATAS 8.0.15.

**[IHeatmapVisualStateLease](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md)**

 The exclusive write lease on an [IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md).
Acquired via [BeginUpdate()](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_BeginUpdate); disposing
commits the back-stage to the front. A lease can only be used inside
the calling stack frame — passing it across `await` points or to
background tasks is a misuse pattern (the platform serialises every
indicator callback on a single task, so all legitimate writes happen
from inside one of those callbacks).

Added in ATAS 8.0.15.

**[IHeatmapVisualStateNode](ATAS.Indicators.Heatmap.IHeatmapVisualStateNode.md)**

 Read-only handle to a visual within an [IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md).
Carries the descriptor metadata plus the list of series; mutation goes
through the lease ([Visual(HeatmapIndicatorVisualHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualStateLease_Visual_ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_)).

Added in ATAS 8.0.15.

**[IHeatmapWarmupIndicator](ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.md)**

 Optional capability: build the indicator's history before the live data starts. Implement it when the
indicator must show values for the period already loaded in the heatmap, not only from the moment it was added.

Added in ATAS 8.0.15.

### Enums

**[HeatmapLeaseMisuseReason](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseReason.md)**

 Why a [HeatmapLeaseMisuseException](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.md) was thrown. Lets callers
distinguish misuse classes without parsing the message text.

Added in ATAS 8.0.15.
