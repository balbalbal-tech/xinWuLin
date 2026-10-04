# Actual mode0 setup headroom

This slice writes the source two-byte total-length header into the **same privately owned KG_Buffer backing** already produced by the mode0 producer. It implements the memory operation at `0x4a78ca..0x4a78dc`: `data - 2`, local `size + 2`, then a little-endian WORD store. For the supported 42-byte payload the actual last two of eight headroom bytes become `2c 00`.

It performs no network operation and produces no setup-completion authority. Full send, the source common-exit Release sequence, accepted-descriptor integration, Async initialization and an actual first-use clock/process-global binding remain separate dependencies. Existing explicit ownership disposal is exercised here; it is not presented as execution of the original setup routine.

## Supported API and byte ownership

`Recovered_KgBufferAllocator.Recovered_WriteMode0SetupHeader(reference)` requires a live reference belonging to that allocator and requires **both** independently stored size fields to equal 42. Under the existing allocator lock it writes only backing offsets 6 and 7. These NEW fixed-domain guards reject other source modes/sizes instead of implementing generic native truncation.

`Recovered_Mode0SetupProducer.Recovered_WriteMode0SetupHeader(payload)` validates the existing opaque output and forwards using its private actual reference. It retains the established producer-lock then allocator-lock order. No mutable array, span, native pointer, arbitrary prefix writer or ownership-transfer token is exposed publicly. A friend-test method copies the actual headroom for observation.

The operation creates no second buffer and changes no payload byte, requested size, reported size, reference count, allocation counter or backing budget. It consumes no time scalar or generator step. Repeating the same fixed header write is idempotent. Existing public payload copies remain detached and 42 bytes long.

The six preceding headroom bytes are untouched. The previously approved allocator's initialized content remains explicitly NEW; this does not recover historical malloc contents. The producer's selected NEW zeros in payload ranges `[2,8)`, `[12,17)`, `[21,42)` remain unchanged. All generated state fields and source write order remain unchanged.

## Exact shared scope and historical evidence

The shared production delta is exactly these two existing files:

- `server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs`
- `server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs`

Four existing test files receive bounded additions: the `Program.cs` and `run_mutations.py` in each of `tests/GsFoundation.TransportBuffer` and `tests/GsFoundation.SetupPayload`. The mutation programs now write their newly generated results only under this new headroom evidence directory. The old result files and manifests are not overwritten or re-signed.

`baseline.json` pins complete before SHA-256 values for all six changed files and five unchanged build dependencies. Their complete own-source contents are preserved under `before/`. `exact-delta.json` records reversible replacements and resulting hashes. `verify_scope.py` reconstructs both directions and verifies the unchanged dependencies. No runtime, ELF, binary archive or assets are included in the payload.

The target head observed at capture was `ebc72e7b945e0588849ee6af724858bb168ff12a`; the producer was published at `daabe6f1d1e647e3e741326179313bd62ddc616b`. The actual buffer/producer before hashes match their previously reviewed sources. This staging did not modify the target checkout or any earlier frozen staging.

The prior SetupPayload dependency verifier intentionally pins its historical buffer hash; it is not silently updated to bless this delta. Use this slice's aggregate verifier for the changed composition. That verifier checks the prior complete source snapshots independently and compiles their exact tests against both prior and current production sources.

## Validation

Three independent source snapshots were built and executed in both Debug and Release:

- Before production plus exact before tests: TransportBuffer 9 scenarios / 200,343 assertions; SetupPayload 8 / 79,796
- Current production plus exact before tests: identical counts and outcomes
- Current production plus current tests: TransportBuffer 11 / 200,380; SetupPayload 11 / 79,851

Every build completed with zero warnings and zero errors. Snapshots record every copied source hash and do not use a target runtime or copied assembly. The third profile is a fresh snapshot of all current source needed for these tests.

The new tests poison their own headroom, prove physical backing identity and preservation of every payload byte, hold two actual references, release one without clearing, and inspect the actual full backing after final release. Invalid capacities include 0, 1, 32, 41, 43 and 65,536. Foreign, null, stale and disposed references are refused before modification. Producer tests prove no clock/RNG or budget change, disposal after a caller-controlled NEW exception, and headers on 32 actual concurrent live outputs.

All 38 compiled mutation cases are retained: 18 buffer and 20 producer/consumer, including the seven new header mutants. New mutants omit forwarding, alter offset/length, omit the high-byte write, remove the fixed-size restriction, consume another RNG step or release the private buffer early. None is counted as killed merely because it failed to compile.

Static evidence verifies six exact instruction spans and the full bounded setup-function hash in the pinned source ELF. The existing ELF reader is itself hash-pinned and reads the file as data only. The original GS, native libraries from the recovery inputs, and Lua were not executed; no sockets were opened.

Coverage boundaries: valid construction initializes the two size fields equally, so the wrong-size runtime tests do not independently distinguish removal of either single guard operand. No private size corruption was introduced. The explicitly thrown exception after a header write tests caller-controlled `finally Dispose`, not a newly implemented production failure path. Concurrent tests cover writes to 32 live outputs under the existing lock; they do not add a claim of adversarial owner-disposal/read races.

## Reproduction

Use the official .NET 8 tool environment. Set `DOTNET` to its executable and `GS_ELF` to the authorized pinned ELF. From an integrated checkout, run:

```sh
bash tests/GsFoundation.SetupHeadroom/run-tests.sh
```

In isolated staging, additionally set `GS_ELF_READER` to the existing `tools/gs_network/verify_elf.py` in the target checkout. Its expected SHA-256 is `d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4`. This is a read-only source-parser dependency, not an executable GS component.

Linux libc poll/send, SIGPIPE observation, synchronous actual-backing borrowing, descriptor lifetime, original failure-output preservation across a real send, and lazy actual-clock binding are deliberately deferred to their separately reviewed slices. No public success callback, mode -1 fallback or detached wire copy substitutes for those operations.
