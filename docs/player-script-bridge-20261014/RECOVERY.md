# Finite script bridge and live byte hash

## Source and scope

This isolated component implements three complete bodies:4b1c86(295 bytes),
6f648c(191 bytes) andf5680b(172 bytes), totaling658 contiguous verified ELF bytes.
Seven exact NUL-terminated literals total225 bytes. The sealed source REPORT is
cf06fa4d025918466eef0634430d06bc0513ab7699901460a7f355697b0f654d and PINS is
3c10183f72116e055ad913bfae4f05d9a8bacd16efb64ded68287197668080c2.
The original GS ELF is read as static data only and never executed.

The body does not implement manager lookupf68302, resource/loadf68186, loaded
script virtual+20, executor4b1dae or diagnosticf6029c. Each reached operation is
mandatory and synchronous, preserving its arguments, result and exception prefix.
No default empty cache, successful missing script, no-op log or Lua-status mapping
is supplied. Runtime text/strlen, date, native sender, mission and remaining
lifecycle operations also remain mandatory through the genuine parent chain.

## Exact bridge flow

Execute4b1c86 validates P, path pointer, first path byte, function pointer and first
function byte in that short-circuit order. It does not validate GF/this or eagerly
decode full strings. Invalid input reaches level3 diagnostic with exact format
0x135dfb0 and original nonnull pointers, substituting literal0x135de3f only for
null pointers. Only after normal diagnostic return does the bridge return0.

Valid input freshly reads GOT0x1e8d2a0 to obtain the Lua object, then invokes the
actual lookup wrapper. The resulting pointer is discarded, including normal0.
The outer bridge independently hashes the original path again after all lookup
side effects. Mandatory4b1dae receives original GF/P/function/raw R8D/R9D and the
second captured raw32 hash. Any nonzero result, including negative, is returned
unchanged. Result0 reaches level3 diagnostic with format0x135dff8 and the captured
second hash/path/function, then returns0. Read/provider failures propagate without
rollback, retry, success substitution or timer-stamp completion.

## Exact lookup and committed LastID

Lookup6f648c independently checks path pointer and its first byte. Null/empty
returns0 without hashing or manager access. It computes firstHash, reads the Lua
object's first QWORD, and calls mandatory lookup. A nonzero hit skips load and
virtual validation entirely. A miss rereads the manager QWORD before load. A
normal load0 returns0. Nonzero load reads the script object's vtable, then its
QWORD+20 target, and invokes the captured target without a new null guard. Only
normal validation0 fails; negative and positive results both mean nonzero.

A hit or successfully validated load freshly reads LastID GOT0x1e8de60, writes
firstHash through that address as one DWORD, then returns the captured script
pointer. This store precedes the outer second hash and remains committed if that
hash, dispatch or later diagnostic fails. Live manager/LastID/path state is not
initialized by this component. All memory comes from the exact same existing
New_PlayerSegmentMemory as the task/config, timer, notification and segment chain.

## Live hash observations and explicit NEW limits

HashF5680b has no invented null guard,259-byte cap, string decoding or stable-byte
snapshot. Empty observed input returns0x12345678. Every nonzero condition byte is
followed by a second fresh byte read at the same address for the body. A body byte
that changed to0 is processed and advances the index; it is not a second terminator
check. ASCII uppercase becomes lowercase and slash becomes backslash. High bytes
contribute as signed8 values, without Unicode/culture conversion.

All DWORD arithmetic wraps: sum=hash+(index+1)*signedByte; unsigned sum>=8000000b
subtracts that constant once; hash=-17*sum; index increments raw32. The return is
hash XOR12345678. The address uses sign-extension of the wrapping index32. Address
addition/subtraction is checked as an explicit NEW managed finite-address policy.

Every caller must supply a NEW per-hash body-iteration budget. Each separate hash
pass starts its own budget. A condition NUL returns normally even with budget0.
Otherwise, if exhausted, the wrapper throws after that condition read and before
the body second read. Prior observations/stores/provider effects remain. This is
an explicit operational safety limit, not a recovered native length restriction.
The source's full32 index representation is retained; the finite tests do not
claim to traverse billions of bytes or exercise the entire wrapping-index domain.

Existing Pak.FilenameHash has a useful bounded immutable1..259-byte domain, but
cannot replace these empty/live/long-input observations. This component leaves
that existing module unchanged and implements its own source-shaped hash.

## Parent composition and resources

New_PlayerScriptCallAdapter discards every normal bridge integer because the real
4e6e18/4e6ea8 timer callers do not observe it. Normal0 still writes original full64
T. An exception prevents that post-call stamp and subsequent reached work, while
retaining prior LastID and callback effects. New_PlayerScriptBridgeComposition
uses genuine frozen business, notification and segment components with the exact
same owned task/config objects and external backing. Original saved P/T/NPC,
queue/mission effects, date order, checker integration and outer gates remain.

Exact mate.lua is1145 original GBK/CRLF bytes, Git blob
e4a340d80497adb7b3ebe883d40f9dcb31965d5a, SHA256
9429b0237658b8bb0332cf80fb74d5b2c59e9137af3690e1adef976aa3d28cc7.
It is a static source fixture only. Its Include/Import graph, constant/API bindings
and Lua marshaling are not implemented. Packaging records original bytes as
base64 with an exact decode/identity map so UTF8-only publication cannot transcode
this input. The standin original blob exists but its raw bytes remain unavailable;
the lossy preview is explicitly unadmitted and is never executed or repaired.

ModernLua's status0 is not established as native4b1dae result0. Existing entry
whitelists and host APIs do not yet supply these timer entries. No VM, Lua script,
Host, mobile opcode mapping, filesystem/Pak loader or generic script system is
introduced here. Independent review and publication approval remain separate.

## Verification design

The isolated test executable exercises 120 cases per configuration. Its hash
oracle uses arbitrary-precision modular arithmetic independently of production
uint arithmetic, including all 255 nonzero single bytes, signed-byte vectors,
ASCII normalization, randomized stable input, empty strings, and lengths beyond
259. Mutable-memory traces distinguish each condition/body read and each hash
pass. The finite test suite does not claim to execute the full 32-bit index cycle.

Tests also cover every mandatory provider failure, committed LastID prefixes,
exact pointer/raw argument capture, both original timer wrappers, WorkA, and the
actual Lifetime/checker composition. Test fixtures provide explicit observations;
they do not implement or admit a production manager, script loader, VM or logger.
Semantic mutations are temporary changes within this isolated candidate only;
the source is restored before the final Debug/Release build and PDB audit.
See retained logs, BUILD_INPUTS.json and PDB_CLOSURE.json for measured final results.
