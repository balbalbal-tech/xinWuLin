# Cached raw global+24 for bounded mobile Host

Source evidence is reused from docs/worldset-time24-20261014/source-study/REPORT.md and its pinned original ELF ranges (ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf). The existing production Recovered_WorldSetTime24 leaf is reused unchanged. No original ELF execution and no newly claimed full WorldSet recovery.

## Exact recovered operation

WorldSet6e8251 freshly reads global+1C. Only `(frame & 15)==0` calls time(NULL)6e8267, saves the full signed64 result, freshly resolves the destination global and stores the low32 to+24 at6e827d. It neither increments+24 nor measures milliseconds. Returned-1 storesffffffff; normal repeated or backward wall seconds are not repaired. Exceptions propagate without substituting zero. Existing raw32 consumers must retain their signed wrapping arithmetic.

The original raw24 write is after accepted Core and WorldSet pre-services, before per-world traversal. Its following localtime uses the saved full64 result, not sign/zero-extension of raw24. Region Player time is a separate later sample. Startup srand time and Core.Frame must not populate raw24.

## NEW bounded scheduling, not completed WorldSet

NewMobileRegionCoreStage calls the write-only leaf through one persistent New_CachedWorldSetTime24 owner before its bounded per-map visits, once per actual accepted Core invocation. The leaf itself owns frame&15 qualification; there is no separate wall timer, invented16/18-second schedule, repeated-frame dedup or per-Player time call. The current TimeProvider.GetUtcNow().ToUnixTimeSeconds is the explicitly named NEW time(NULL) scalar binding. It is separate from the monotonic elapsed clock and accepted Frame.

This adapter intentionally does NOT claim source completion of earlier WorldSet services, normal return through localtime/system-time task/EventCenter callbacks, full WorldSet readiness, or complete Player runner qualification. The cached full64 sample is retained for diagnostics/future real continuation; it is not silently passed through no-op callbacks. These missing source stages remain separate work. The only recovered prefix run here is the existing conditional raw24 producer, under the declared NEW mobile scheduling boundary.

The owner starts unobserved. Although ELF initial image .bss zero-fill is proven, full live startup/transitive alias initialization is not. ReadCurrentRaw24 and Host ReadMobileGlobalTime24 throw worldset_time24_not_yet_sampled until the first actual successful sample. No fabricated0, fresh UTC per read, frame conversion or startup seed is returned. A gate-skipped frame preserves that unobserved state or the previous actual sample. The owner persists for the Host lifetime across all maps, and consumers read its cached raw32 independently whenever their source code reaches a read.

No Tag2 consumer is automatically enabled by this change. The separate BindPlayerSaveQueue(Func<uint>) entry can explicitly receive ReadMobileGlobalTime24 after the caller establishes its own admission prerequisites; a read before the first actual sample must still refuse. No persistence completion, save write, queue drain or task update is inferred from a successful time sample.

## Failure and lifetime

Provider failure before the write retains any previous cache/full sample and propagates; the NEW host does not turn unavailable time into0 or-1. Owner rejects recursive sampling; caller owns serialization. Host reads and sample execution are under its existing gate. Reading after Host disposal is rejected. Source destination mapping is an explicit opaque facade over this actual persistent owner, not a native address claim.

The newly recovered baseline reset remains unchanged: global Frame is never cleared, so time24's frame&15 cadence continues over baseline resets. Chat interval58*18=1044 and ordinary sample cursor logic are unchanged.

## Validation scope

MobileWorldSetTime24 uses the actual Host, actual Core accepted stages and existing source leaf with a controlled TimeProvider. It covers unobserved startup, actual frames1..15, first sample16, cache held17..31 without wall observation, next sample32 with backward/-1 seconds, full64 versus low32 and actual provider failure at48. Additional direct owner checks cover repeated reached frame sampling and failed-provider prefix preservation. It starts the Host listener but makes no TCP client connections and does not claim live Tag2/save execution or SystemTimeTask script dispatch.

Final driver48053 naturally exited0. Debug build:0 warnings/0 errors;14 actual Host/cache checks passed. Final overlay code/project bytes match the actual build source. No interrupted or cancelled run is counted as success.
