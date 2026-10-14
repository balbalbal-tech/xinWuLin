# Native frame notifier 64e55c: implementation boundary

Design recorded before implementation. Source study subsequently passed independent review; implementation and isolated SDK validation are documented in REPORT.md.

## Source and dependency identity

Source: worldset-sampler-placement-study/REPORT.md SHA256 c6349400c0e20c6edcc534567e70fd3bc54334d3315021199fb2a249dc5ebc66; full95B FDE64e55c..64e5bb. ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

DEPENDENCY_IDENTITIES.json and remote receipts pin six official source/project files at main6878b0d09b2ee02ed761c7eb71114d15914faf07, each Git blob verified. Minimal project closure: PlayerTaskSetter → PlayerPreCheckerCallbacks → IntrusiveLists. Use existing IExternal_PlayerCallbackMemory and IExternal_PlayerTaskNativeSender directly. Do not duplicate their interface definitions or use the broad Notification/Segment composition.

## Planned surface

New server/GS/WorldSetFrameNotifier/Recovered_WorldSetFrameNotifier.cs and project. Instance constructor requires memory and sender. Method Notify64e55c(ulong sourceThis, int capturedLink, uint unusedCallerFrame) returns void. The source saves this and caller frame but never uses them. They remain public parameters, with no added sourceThis/null/frame eligibility restriction. uint represents raw32 caller argument; link retains signed32 interface and raw bits. No wrapper outer enumeration included.

Exact sequence: allocate five-byte local span; set byte0=0x60; read global GOT then frame DWORD+1c; write LE32 packet+1; read global GOT then sender+130b20 probe; if zero return. Otherwise read global GOT again then sender+130b20 again; invoke second captured target, capturedLink, exact5B packet. Total GOT reads are three, of which two belong to sender resolution. Second target0 still reaches mandatory Invoke. No address/target fallback, link guard, retry, success result, swallowing exceptions or rollback. Checked opaque address addition and constructor nonnull requirements are explicitly NEW managed limits, matching existing components. Sender span is synchronous borrowed data and must not be retained.

## Test matrix

- Independent golden `60 44 33 22 11`, five bytes exactly; caller frame mismatch and arbitrary sourceThis do not affect it.
- raw frames0/1/0x80000000/0xffffffff and links0/-1/int.MinValue/int.MaxValue preserve all bits.
- Three distinct GOT bases prove no cached base; first and second sender addresses/values differ; frame is captured before sender callbacks mutate memory.
- Probe0: frame still read, no second GOT or invocation; unused sender mappings may be absent.
- Nonzero probe and second0: Invoke called with0; strict test sender throws, no hidden skip.
- Exact ordered log of GOT/frame/GOT/probe/GOT/target/Invoke; payload write indirectly demonstrated by immutable captured frame despite later mutations.
- Unknown frame or pointer reads throw at that read, preserve earlier provider side effects and prevent later operations.
- Inject exception at each of the six memory-read events and sender event, verify exact observed prefix and no writes/retries.
- Sender normal return has no delivery meaning. Constructor guards and opaque-address overflow are explicitly NEW, separately tested.

No Host/network live admission, timer, WorldLoop cleanup change, mobile6/7 mapping, HP candidate change or original ELF execution. SDK ownership requires separate root allocation after study approval. Test output will name standalone native notification contract only.
