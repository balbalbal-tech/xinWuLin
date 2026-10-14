# Player checker-entry program-point fragment

This isolated module recovers only source range `0x4dc7a0..0x4dc7f8` (end exclusive) inside original Player function `0x4dc0c2`: 20 contiguous instructions, 88 bytes. The entry name `RunAt4dc7a0` is intentional. It does not run or validate earlier Player work and cannot establish that an actual Player is eligible to reach this point.

## Recovered effects

- Fresh DWORD read at `P+0x8731c`. Interpret only this first comparison as signed32; nonpositive goes directly to the checker call.
- When first read is positive, freshly read the DWORD a second time, compute low32(value-1), and immediately write it back.
- Freshly read the DWORD a third time. Zero writes exactly `0xffffffff` at `P+0x2fc` and skips checker call, with continuation at enclosing epilogue `0x4dcea0`.
- Otherwise call the mandatory synchronous checker boundary exactly once with opaque address `P+0x5cf0`; after normal return, continuation is `0x4dc7f8`.

The result enum is a NEW managed observation of these two continuations. It means neither network success, completed disconnect, nor checker advancement. A reached checker can independently early-return for negative link or missing NPC. Counter values measure reached invocations here; the producer, reset policy, time unit and business purpose remain unestablished.

## Entry and normal-domain contract

The caller explicitly supplies an already-reached Player visit at this exact program point. Earlier nonnull-NPC/flag gates and callbacks remain outside this module. A managed stable opaque Player identity represents the saved argument; no x86 register/stack execution trace is claimed. No pre-snapshot at the beginning of the outer Player update is justified.

Normal equivalence requires stable valid readable/writable object storage, serialized synchronous execution, no reentry/concurrent mutation, and normal boundary returns. Every recovered boundary is mandatory. Pointer overflow, null managed boundary arguments, malformed provider storage and boundary exceptions are NEW managed safety/observation probes. There is no invented native null-Player guard. Exceptions propagate after the already-committed prefix; there is no rollback, cleanup, finally write, retry, scheduler, clock, frame deduplication or reset.

The new raw DWORD read/write interface is separate from the unchanged shared read-only `IRecovered_CheckerRawMemory`; it neither extends nor duplicates that type. The standalone production project has no dependency on checker implementation. Test-only composition binds this mandatory call to the existing `Recovered_CheckerComposition.RunOnce`, the same actual 448-byte checker Memory, and the same live raw storage for Player counter and link. It is not production Host wiring.

## Evidence and limits

Fixed repository commit: `4d4a1a3875102093d4f13109905bfe28da091342`.
Published full ASM Git blob: `279e8f3baafea3791ad27a0eb07a2cf67af09a08`.
Fragment bytes SHA256: `99064b4614d081cb8e0b7d54465452f968343a5e2f654f11623607540a4fedc9`.
Declared original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

`verify_source.py` validates the unchanged published ASM blob, selected instruction/byte continuity and fragment identity. The original ELF was not present for a fresh binary comparison. Original GS is never executed or emulated. Instrumentation tapes and fault probes are expressly outside stable normal-domain equivalence.

No whole Player update, Region traversal, migration/lifecycle, network timeout or disconnect policy, original business callback, AOI composition, wire-protocol bridge, socket/client/UI/battle change, Host/NEW32/36 activation or external publication is included.
