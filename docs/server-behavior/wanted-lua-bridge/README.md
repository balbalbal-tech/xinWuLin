# Wanted scalar ABI acceptance

Validated on 2026-10-06 against the new `WantedLuaVm` / `wanted_lua.c` bridge and
official Lua 5.5.1. The final managed suite passed all 16 groups and 493 assertions
with zero compiler warnings or errors. The separately instrumented native suite
passed 35,748 checks across 7,059 protected runs and 250 repeated VM lifetimes.
AddressSanitizer and UndefinedBehaviorSanitizer produced no diagnostics.

The [test source and reproduction commands](../../../tests/WantedLuaBridge/README.md)
cover scalar types and raw GBK bytes, 16-argument/result and 32768-byte frame
boundaries, malformed/truncated replies, exception containment (including a
throwing `Message` getter), lifecycle guards, entry/API allowlists, text-only
loading, and instruction/memory limits. The C suite builds both production
bridges and the official runtime from a fresh archive extraction verified against
the pinned release hash. No original GS code is linked or executed.

The first managed run found an entry-validation defect: a name containing
`WantedTargetMain\0Unauthorized` reached the allowed function after UTF-8
marshalling truncated the suffix. The production owner added rejection before
P/Invoke. The final regression confirms rejection and zero host dispatches.

[Machine-readable results](test-results.json) preserve the checked production and
test source hashes, successful groups, counters, and known limits. The native
source did not change after its sanitizer run; the managed suite was rebuilt and
rerun after the entry fix. Full build/run logs remain in the local runtime test
output directory; generated binaries and extracted runtime sources are not part
of this report.

LeakSanitizer was disabled for container compatibility, so this is not a leak
detection result. Native handle ownership remains a trusted boundary: the managed
wrapper rejects disposal while active, and the native harness closes only after
calls return. These tests establish the new bridge boundary, not quest gameplay,
persistence, combat, client acceptance, or equivalence to the original GS VM.
