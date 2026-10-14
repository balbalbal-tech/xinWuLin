# Mobile movement codecs candidate

Independent net8 library `Jianxia2.MobileMovementProtocol`. Wire shapes come from `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. This is payload encoding/decoding and a non-mutating delivery guard only. It contains no GS timing, movement solver, queue, authority/reconciliation threshold, prediction loop, transport LZ4 or game host integration.

## Dependency

References the sibling `shared/MobileWorldProtocol/MobileWorldProtocol.csproj` and its common `ObjGuid`, vectors, `Packet`, reader/writer and `ProtocolLimits`. No duplicate types are defined. When validating separate candidate trees, pass `-p:MobileWorldProtocolProject=/absolute/path/to/shared/MobileWorldProtocol/MobileWorldProtocol.csproj`; normal combined layout needs no override.

## Closed schemas

- Direction-specific 47–53; player path47/48/49 and manual52/53 remain distinct.
- 54 proof fragments,56 speed sync,57 ack,6/7 movement clock.
- 63 face,64 explicit relocate.
- 215–221 Unit path/change/turn, with both218 variants.

`Models.cs` names every serialized field. Identity prefix is nullable in the common direction-dependent model, but Encode requires it on S2C and forbids it on C2S. KeepServerMoving is required only on C2S49 and forbidden on S2C49. NetworkTransform includes both inner and outer enterState and signed pathCount. Path indices retain global-index semantics. No coordinate conversion occurs.

## Source provenance and proof limits

The adjacent documentation contains the closed source contract and a source manifest. Source files were read from the pinned GitHub tree; original blob IDs were verified, then independent Python struct-pack fixtures were transcribed from the sender/consumer field order. The 29 fixtures cover28 direction variants plus both218 branches. Full field-value assertions precede byte equality. They are synthetic source-derived fixtures, not captured client/server traffic.

The Python fixture generator does not use the C# implementation. C# tests additionally cover all meaningful truncation boundaries (54's complete shorter fragment lists are valid), trailing bytes, direction and identity differences, count limits, signed counts, bool normalization, raw float bit patterns, and dispatch context.

No original client or GS is executed. Passing these tests is not end-to-end interop.

## Explicit defensive differences

The original client can ignore unread packet tails, unknown218 changes, negative NetworkTransform count and packets for missing objects. This codec rejects trailing bytes, unknown218 discriminants and negative counts. The configurable common maximum collection size4096 is a NEW safety limit, not historical-server evidence. The ordinary-payload maximum is65531. Collections are bounded against remaining bytes before allocation.

The source bool reader accepts any nonzero byte; that is retained, while output canonicalizes to0/1. Floating-point bits, including NaN/infinity/negative-zero, remain wire data; validation as finite geometry must occur outside this codec. A successful decode does not authorize or validate movement.

Empty path47 is structurally representable (the source C2S producer uses max remaining count), so the pure codec accepts it. The delivery guard refuses an empty S2C path before the original smoothing consumer can index it. S2C48/216 requires an installed global index window in the guard. As an explicit NEW consumer-safety restriction, start/installed path windows must be nonempty and have exclusive end no greater than uint.MaxValue; actual delivered indices cannot reach uint.MaxValue because the source increments uint indices and evaluates1+index. Illegal object-kind enum values are rejected. The adapter must calculate its own observer progress index if its server route differs from the client's route.

## Owner / observer context

`MovementDeliveryGuard.Assess` is a pure predicate; it never sends or mutates state.

- Default `FirstNavigationObserverOnly` accepts only compatible real-player TID11 observer47/48/49. It refuses Hero self echoes because they replace/index/stop the existing local path, rather than acting as a proved ownerACK.
- `SourceConsumerCompatibility` additionally checks available consumers.52/53/50 require non-Hero `RemotePlayerComponent`; Hero configuration does not create it.
- Generic64 can target Hero with the broader source-consumer profile. That only proves a relocation consumer exists, not an error threshold, automatic correction or an acknowledgement. Callers remain responsible for a GS-proven explicit relocation event.
-56/57 and6/7 are session-scoped, so they are intentionally not accepted by an object-delivery guard.
- No C2S connection-to-actor binding is performed here. The host must bind the authenticated session and must not treat client position as authoritative.

The first gameplay slice remains the separately documented observer-only navigation/explicit-stop adaptation. Natural arrival/keepDist parity and owner convergence are not claimed or implemented.

## Verification commands (run only after SDK ownership is assigned)

`python3 tests/MobileMovementProtocol.SourceFixtures/generate_source_fixtures.py`

`dotnet run --project tests/MobileMovementProtocol.SourceFixtures -p:MobileWorldProtocolProject=/absolute/path/to/shared/MobileWorldProtocol/MobileWorldProtocol.csproj`

No packages beyond the .NET8 SDK are needed. See `VERIFICATION_STATUS.json` for what was actually run; do not infer a C# pass from Python fixture generation.
