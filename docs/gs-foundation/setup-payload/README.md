# Mode-0 setup payload: actual owned memory, bounded field consumer

This module produces the source mode-0 **42-byte payload in a real privately owned KG_Buffer**, using the exact two uint32 state advances and ten source-written bytes. The three regions that the verified same-ELF consumer does not read receive explicitly NEW deterministic zeros. Successful outputs own their actual buffer reference and expose only copied observations and disposal.

The first-use epoch-seconds scalar is an explicit constructor input. No real clock is sampled and no original process state is claimed observed. There is no socket, send, in-place headroom mutation, security wrapper, Async initialization, authentication or setup-success token. A 44-byte header/payload copy exists only in the test project.

## Original evidence and compatibility limit

The complete independently verified [source contract](source-contract/PROPOSAL.md), its primary byte evidence, static verifier, pure mathematical tests and 101,791-assertion result are included unchanged in `source-contract/`. The recorded import hashes prove they are the five files from the original frozen contract deliverable. That document is the historical read-only proposal; this README states the actual implemented subset.

Pinned input: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Source witnesses cover producer `0x4a75cb`, generator `0x4a6f74`, setup `0x4a77fe`, send helper `0x4a7244`, and matching consumer `0x4a793c`. The initial accept selector is mode 0; mode -1 and other branches are not exposed or selected as fallback.

The concrete same-ELF KG_SocketConnector path creates KG_SocketStream, whose identify callbacks initially are null. It temporarily selects a two-byte length field and returns a 42-byte payload to the setup consumer. That consumer requires length 42, byte0=0x20 and byte1=0; it then reads DWORDs at offsets 17 and 8. Its wrapper constructor receives only the underlying stream, two scalar states and selectors. The packet is released on the common exit. The other 32 payload bytes do not affect this bounded field consumer.

This is the compatibility basis for the selected NEW zero policy. It does not recover historical heap bytes, identify universal structure padding, or prove compatibility with Unity, another client/version, or arbitrary stream subclasses. The original KSG payload decoder remains unresolved; reversing these setup-state fields does not invoke or replace it.

## Exact scalar and byte behavior

At its first use the native helper stores low32(time(NULL)), then every call computes:

`x = (x * 0x343fd + 0x269ec3) mod 2^32`

It returns the full DWORD, with no 15-bit rand truncation. This module lazily consumes the **provided scalar** after its first successful KG_Buffer allocation. It advances twice for each payload. A future runtime binding to actual first-use time and the original process-global sharing order remains an integration dependency. Isolated producer instances and serialization of a complete production operation are explicitly NEW ownership/concurrency choices; historical races are not emulated.

Let `S(x)` exchange only x's outer bytes while preserving the middle bytes. The producer stores `E(x) = ((~S(x) + 0x2e6d2399) mod 2^32) XOR 0x2e6d23cf`.

| Payload interval | Actual final content |
|---|---|
| `[0,1)` | Source literal 0x20 |
| `[1,2)` | Source literal 0 |
| `[2,8)` | NEW deterministic zeros, 6 bytes |
| `[8,12)` | Little-endian encoded second state, source incoming state |
| `[12,17)` | NEW deterministic zeros, 5 bytes |
| `[17,21)` | Little-endian encoded first state, source outgoing state |
| `[21,42)` | NEW deterministic zeros, 21 bytes |

The actual operation order is buffer allocation, first-use scalar consumption when needed, first recurrence, second recurrence, byte0 write, byte1 write, first-state write at17, second-state write at8, the three NEW zero fills, then private output ownership publication. A controlled NEW test fixture poisons only the 32 unread bytes before zero filling, proving that the explicit fills clear exactly those regions and preserve all ten original field bytes.

The bounded consumer checks exact length/markers, applies the inverse arithmetic and returns peer outgoing=incoming-source and peer incoming=outgoing-source. It projects scalar fields only. Arbitrary changed state words can project to different values; passing these structural checks is not authentication or a payload integrity assertion.

## Real buffer lifetime and NEW policies

`Recovered_Mode0SetupProducer(suppliedFirstUseEpochSeconds, liveOutputLimit)` admits 1..32 live outputs. Its private, unchanged KG_Buffer allocator owns exactly one reference per output, with 42 payload plus eight headroom bytes: at most 1,600 backing bytes for 32 outputs. CLR object/collection overhead, observation copies and caller-retained copies are outside that backing-byte accounting.

`Recovered_ProduceMode0()` returns a sealed `Recovered_Mode0SetupPayload`. The result privately holds its actual KG_Buffer reference and generated state pair. `SourceStateOutputs`, `ReportedPayloadBytes` and `NewCopyPayload()` validate live owner membership; copied values/arrays cannot mutate the producer or its buffer. Disposal releases the actual reference once. The owner refuses stale/foreign objects and clears all held references on NEW owner disposal. No public mutable buffer, raw pointer, writable headroom or mode-selection API exists.

Budget refusal precedes allocation and generator consumption. A failure after actual allocation releases the temporary buffer. Any clock scalar or recurrence prefix already consumed remains consumed. That includes explicitly NEW injected failure points after the first advance, after the second, after field writes and before publication; no fictional RNG rollback is added. The extra managed output-token allocation/publication failures are NEW, not claims about native return codes or an observed OOM.

The fixed-capacity friend-only observation recorder has no callbacks and cannot interrupt production when full. Its synthetic poison and injection facilities are never presented as original clock/heap observations. Each producer operation is serialized with one NEW managed lock; each isolated instance has its own generator state, not a claim that the historical process-global generator was globally reconstructed.

## Boundaries deliberately still open

Original setup writes u16LE(44) into the final two reserved headroom bytes before sending all 44 bytes. The current KG_Buffer API does not expose mutable headroom. This feature does not write it. The test-only detached 44-byte projection verifies the layout while the real buffer still reports 42 bytes and owns 50 backing bytes.

Item 5 of the preserved source-contract proposal mentioned a possible production `NewCopyWireProjection` API. That was an early option; the final module has no such API. The 44-byte copied projection is confined to test code.

Original full-send behavior requires real readiness/send progress, retries only its proved EINTR branches, and succeeds only after every byte is consumed. Setup releases its temporary buffer on every exit; producer outputs already written before a later send failure are not rolled back. Those source facts are preserved in the contract, but no send function is implemented here. Existing raw sockets are not accepted as proof of setup completion, and the fresh Async object is unchanged.

## Validation and reproduction

Using the approved .NET 8 environment:

```sh
bash tests/GsFoundation.SetupPayload/run-tests.sh
python3 -B tests/GsFoundation.SetupPayload/run_mutations.py
```

The driver verifies all four unchanged KG_Buffer source/test dependency hashes and all five original contract artifact hashes. It runs Debug/Release producer tests and the unchanged KG_Buffer regression. It does not duplicate or regenerate the already independently verified source-contract suite. The included contract verifier remains separately reproducible with its explicit `--elf` and `--reader` arguments.

The producer suite passes 8 scenarios / 79,796 assertions, including actual 32-output ownership, exact source order, byte/marker checks and tested length refusals, every value at each of the 32 unread positions, 37 failure cases, 800 concurrent outputs, copied-output isolation and disposal. The one-slot after-map-insertion failure case proves recovery of both actual buffer ownership and the active-output slot. The unchanged KG_Buffer suite passes 9 scenarios / 200,343 assertions. Final mutant and isolated source-snapshot results accompany the validation JSON.

The C# recurrence enumeration covers inputs 0..65,535, with separate explicit clock-scalar boundary cases; it is not exhaustive uint32-input coverage. Concurrent tests share a producer across 800 production operations, while each worker observes/releases its own result. They do not test adversarial reads/releases of the same result or owner disposal racing construction/observation. The single-operation lock implementation and those untested interleavings are separate from the measured coverage.

All delivery files are new; existing source edits are zero. Runtime dependency is the unchanged TransportBuffer project only. No native executable/library, original GS/Lua, actual clock/global state, credential, paused branch, socket or external service was used. Parent integration owns clean full-server acceptance and publication.
