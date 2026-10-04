# Actual first-use time and one persistent mode0 setup owner

The new `NewLinuxProcessMode0Setup.Recovered_SetupMode0(Socket, ref outputs)` entry uses the existing real setup sender with one private producer for the lifetime of the loaded module. The producer calls the installed system `time(NULL)` only when its first actual KG_Buffer allocation has succeeded. It then retains the complete 32-bit state sequence across connections and send failures. Nine own loopback setup calls per normal test run exercised the service; eight delivered 44 bytes and one observed an actual send-shutdown failure.

The existing explicit-scalar producer and sender APIs retain their behavior. No original GS, recovered vendor-native library, Lua, external peer, credential or world database is executed/read. This component adds no accept, epoll, initialized Async stream, authentication or server-readiness authority.

## Source order and actual storage

Pinned ELF SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; original source pin: `5988037fa7f800370581c30c23d3b12a37655a9c`.

Mode0 calls the buffer factory with 42 at `0x4a7667`, checks allocation, calls GetData at `0x4a7690`, checks its nonnull result, then calls the generator at `0x4a76a1` and `0x4a76a9`. The first generator uses the C++ initialization guard, calls `time(NULL)` at `0x4a6fa0`, stores EAX at `0x4a6fa5`, and releases the guard. Every generation then calculates and stores the full DWORD `state * 0x343fd + 0x269ec3` modulo 2^32. There is no 15-bit rand extraction. A returned time value of -1 is narrowed to 0xffffffff and used without a special failure branch.

The existing managed allocator returns a live reference only after creating its actual 50-byte backing, storing its data/reference ownership and publishing both sizes as 42. That privately owned data cannot be null or replaced through this producer's public API. Thus successful allocation already establishes the managed equivalent of valid data storage before Next; this change creates no copy merely to pretend that a GetData call ran. Tests observe the actual live buffer/backing at the clock-call point.

Next obtains a returned signed64 clock value, narrows it with unchecked uint32 conversion, marks the observation consumed, then performs the first and second real recurrence. Original ten-byte writes, approved NEW zeroing of only the unread ranges, headroom write, output commit, actual poll/send and temporary Release retain their order. Allocation/budget rejection consumes no clock. A NEW managed clock exception releases the actual temporary buffer and leaves the observation unconsumed. Failure after a returned observation or recurrence preserves the completed prefix; send failure retains its already committed output pair.

## Binding and process lifetime

The supported system is unchanged: Linux x64 little-endian with the inspected existing Debian glibc 2.41 at `/lib/x86_64-linux-gnu/libc.so.6`, SHA-256 `9792e3cbb541c8f44c7acf5f14f4022ea62998ecc787d326bed4d8b6547dfd92`. A libc update explicitly rejects this strict profile.

`EnsureTimeExport` resolves time on the already owned pinned-library handle. It creates no second library owner and changes no resolver policy. Existing resolver conflict/init failure still refuses before producer construction, freeing only a newly added failed binding reference. If time export lookup itself fails, the successful existing poll/send library owner remains valid for its process lifetime; it must not be freed underneath cached native calls. The service's Lazy caches initialization failure as an explicit NEW host policy.

The inspected time export is an IFUNC. Resolving it may execute the installed system's implementation-selection resolver, but does not call the selected time function to obtain an epoch value. Actual epoch sampling uses the private Cdecl `long time(nint.Zero)` import only inside first Next. Local declarations prove signed64 time_t in this x64 profile. The implementation may use vDSO; the feature reports actual time-binding return observations, not a proved kernel syscall count.

The service holds one private Lazy producer, using its existing NEW 32-output budget and serialized locks. It exposes no constructor, producer reference, arbitrary provider, seed, reset or Dispose/recreate operation. Temporary buffers are really released after every setup call, while bounded CLR owner metadata and the sequence persist until module/process lifetime ends. This is one owner per normal loaded module instance, not an assertion of coordination across separate AssemblyLoadContexts. Existing explicit-scalar producers remain intentionally independent.

NEW same-thread guards reject provider reentry into Produce, setup borrowing, Release and Dispose before mutation. The concrete production provider is fixed to the real time binding; alternate/throwing providers are internal friend-test fixtures only. Exceptions reset the observation-active guard and release locks, allowing subsequent correctly ordered attempts. The source's post-initialization recurrence was not itself locked; this implementation supports serialized use and does not reproduce historical native races.

The existing sender continues to require actual self-SigIgn evidence, flags0 and exclusive caller-owned IPv4 loopback sockets. This feature does not alter signal dispositions, listener configuration or Socket ownership. Its actual tests use blocking own-peer fixtures, not the earlier nonblocking AcceptAsync probe.

## Exact shared scope

Baseline: `1a452dd8415213dba2c82a8d664ca7ba4ba878ec`, containing the accepted send feature `2adc906514bbc9d4b111fe73bc9c6e94ad3301f6`.

Only two existing production files change:

- `server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs`: restricted internal lazy clock path, same-thread guard and internal test observations; public scalar path preserved
- `server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs`: resolve time through the existing held handle

The Linux service/clock file, new test project, validation scripts and these evidence files are new. Sixteen complete before files and hashes are retained in `before/` and `baseline.json`; fourteen dependencies, including all three original test sources/projects and the main project, remain byte-identical. `exact-delta.json` reversibly reconstructs both changed files. Historical manifests and frozen directories are not modified or re-signed. The portable project gains no native import; time remains in the existing isolated Linux assembly.

## Finite validation and limits

Independent before-source/before-test and current-source/before-test snapshots pass Debug and Release with the exact original results: TransportBuffer 11 scenarios /200,380 assertions; SetupPayload 11 /79,851; SetupSend 8 /147. The sender's two isolated binding-failure modes also retain eight assertions each in both source snapshots and configurations.

New tests pass **7 scenarios /186 assertions** in both configurations. Each normal run contains 16 separately labelled synthetic clock/failure cases, two actual time-return observations (one allocation-witness fixture and one production service first use), nine own loopback pairs and nine actual service setup calls. Five serial calls include a real shutdown-send failure (peer byte count is unobserved/null on that failure branch); a later new connection continues the sequence. Four concurrent calls use the same warm service owner, return the next four contiguous state pairs and do not resample. This does not claim coverage of every cold-Lazy initialization schedule or concurrent socket/signal mutation.

The synthetic cases include -1, signed64 extremes, values beyond 32 bits, pre/post-allocation faults, post-clock/post-recurrence faults, publication recovery with a one-output budget, provider throw and retry, rejected same-thread reentry, actual poisoned-backing scrub on failure, and cross-thread reacquisition. Synthetic failures do not assert that libc time actually failed or that the OS generated those fault conditions. The isolated real resolver-conflict process passes seven assertions per configuration and observes zero returned clock values, no producer publication and no send.

Twelve compiled own-code mutants must fail executable assertions: early construction sampling, repeated sampling, negative clamping, incorrect high32 narrowing, invented rand mask, omitted seed commit, generator rollback, leaked temporary, per-connection producer replacement, reentrant disposal, epoch sampling during export binding, and missing time-export expectation. Compilation errors/timeouts are not counted as kills.

Static verification checks seven instruction spans, two bounded function hashes, six direct calls, three import bindings, five installed header hashes and the pinned libc identity. A clean default server build from latest committed main `5f57162dd6e56dcc9af276fb341c61e7194b3366` passes zero warnings/errors. Its 156 main Compile items still exclude the three existing isolated directories, all three dependency DLLs are present, and main unsafe stays disabled. Historical Program is never started.

## Reproduction

Use an independent writable acceptance copy because the runners write their new evidence. Source the official .NET tool environment, set `GS_ELF` to the authorized ELF and optionally `GS_ELF_READER` to the SHA-pinned `tools/gs_network/verify_elf.py`, then run `bash tests/GsFoundation.SetupClock.LinuxX64/run-tests.sh`.

For the clean default server build use `python3 -B tests/GsFoundation.SetupClock.LinuxX64/verify_clean_server.py --target <repository>`. It copies only committed own C#/project inputs and source-lock metadata plus reviewed source overlays into a fresh empty runtime directory, never assets or original binaries, and never executes the server.

Original accept/candidate ownership, acceptor container/epoll ownership and initialized Async cleanup remain the next separately reviewed dependencies. This service entry is a callable setup operation, not completed network startup.
