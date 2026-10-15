# Mobile Region stage inside Core

This is bounded NEW Host scheduling integration, not a frame-number bug fix or complete original WorldSet restoration.

Original fixed GS ELF (ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf): 67b4bf..67b4d3 increments global frame before MsgLoop at67b668 and MainLoop at67b698. Existing managed Core also increments once before those calls. The old Host visited regions after Breathe returned using that same result.Frame; there was no demonstrated off-by-one frame. The whole poll already held the Host gate.

NewMobileRegionCoreStage now performs the exact existing per-map Visits inside ICoreWorldSet.MainLoop using the actual Core FrameContext. AcceptedCoreFrame.FromCoreStage retains that context without synthesizing a successful result or changing the frame. The former post-return elapsed-clock read is removed; no present mobile heartbeat/sample consumes that context elapsed field. Core's gate, rate, frame increment and clock policy are unchanged.

MsgLoop retains the current mobile empty behavior explicitly. Original WorldSet prefix, raw24 sampling, Player update, service prerequisites and post-world services remain unrestored/unbound; no ready flag or placeholder-success provider is introduced. This adapter must not be used as evidence those original paths executed. Existing map visit order is still NEW bounded Host policy, not a proven original world-array order.

Accepted diagnostics increment before the Visits as before. A region exception still leaves the already-advanced frame and prior mutations; Core finally clears its reentry guard and Host loop failure policy remains effective. Core now stays in its real stepping scope during Visits. Portal durable publication and membership changes remain after successful Breathe return and after all Visits, preserving the existing Host gate and deferred outbound policy.

Changed production scope: Bootstrap construction/poll only; one new Host partial; one additive AcceptedCoreFrame factory. Two modified preimages freshly matched official4cd2eb23227f6a1146ab44a2dfe37958bcfe7e26. No authentication, protocol or movement values changed.

Validation: driver26764 naturally exited0. Real BusinessHost Debug build passed with zero warnings/errors; 32 actual two-account TCP/cross-map checks passed, including actual samples inside Core stepping, old observer83, member replacement and preservation of the stationary other Player. The compile/test tree reuses the prior event-switch integration closure; this is not a claim of a fresh whole-main rebuild. The two modified production preimages alone were freshly read from official4cd2.
