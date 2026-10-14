# Finite pre-checker business wrappers and shared Write64 binding

## Scope and source closure

This candidate implements full functions4e6e18 and4e6ea8 (144 bytes each) and
4e6c82 (209 bytes), totaling497 source bytes. Six complete instruction windows
including caller context and strlen PLT total624 bytes; four NUL-terminated
literal strings total76 bytes. The source REPORT SHA256 is
`150b53a05b5a05279b7b59acd99896737a19143904a3c01abcbf7b2b4f91a894`; PINS SHA256 is
`c06cc627c8132d8c91f7d5819449becd6ea30d44581e411503c5b923dbb62cd6`.
`SOURCE_PINS.json` and the retained verifier compare actual original ELF LOAD
bytes, complete FDE ranges, literals and existing source identities. Original GS
is never executed.

The wrappers' own flow is complete. Script call4b1c86, runtime strlen44b3d8 and
703d6c remain mandatory synchronous external operations. Their deeper bodies,
actual scripts, live string loading and text delivery are not implemented here.
Three date calls, native sender, task/mission providers and remaining lifecycle
boundaries also stay mandatory. No Host, fresh clock, sampler, database fill or
full disconnect behavior is supplied.

## Full64 timestamp wrappers

`Timer4e6e18(P,T)` observes P+a0; `Timer4e6ea8(P,T)` observes P+a8. The original
saved P and full64 Region T are preserved.

1. An observed first stamp zero causes one exact Write64 of all T bits, then a
   normal return. T0 stays0; no additional initialized flag is invented. Unknown
   bytes are not zero and fail at the reached read.
2. Otherwise the stamp is read again, independently. The wrapper uses signed64
   comparison of wrapping64(T-secondStamp). There is no second-zero guard,
   monotonic-time normalization, unsigned comparison, clamp or checked subtraction.
3. Only difference>4 or>59 reaches the respective call. It reads the actual fresh
   g_GlobalFunction object address, without adding2950, and invokes mandatory
   4b1c86 with original P and exact literal/register arguments:
   - a0: script0x1363cad, function0x1363ca2, raw R8D5/R9D0.
   - a8: script0x1363c7c, function0x1363ccb, raw R8D60/R9D0.
4. Any normal call return is followed by Write64 of original T. The caller does
   not observe a callee return value; the void boundary deliberately discards that
   unused result rather than inventing a success condition. A future bridge's
   normal integer0 must still allow this write. Provider stamp changes are
   overwritten only after normal return. Exceptions preserve committed provider
   effects and prevent the wrapper's post-call stamp store.

The pinned literals are `\script\item\standin_doll.lua`, `UpdateTime`,
`\script\global\mate.lua`, and `UpdateLove`. Literal identity does not establish
available script files, script execution, or semantic names/types beyond the raw
argument positions. An arbitrarily overdue wrapper calls once with5 or60, without
catch-up loops. No global24 substitution or clock resampling occurs.

## Raw32 counter and runtime string flow

`Counter4e6c82(P)` reads fresh global/frame+1c and applies signed remainder%18.
Off-gate paths read no Player counter. Zero and negative multiples are eligible.
It then reads P+3a0, writes low32(value-1), and independently rereads the counter.
An observed second value0 causes only the raw DWORD link store P+2fc=FFFFFFFF and
returns normally. The computed decrement local is not reused for this decision.
Otherwise a third fresh counter read tests equality600.

Only observed third600 reaches runtime string work: first g_strTable GOT+14100
is passed to mandatory strlen, whose full64 size_t result is captured and then
truncated to low32 for ECX. A second independent GOT+14100 becomes RDX; a third
independent GOT+2b500 becomes RSI. Original P+c is freshly read last for raw EDI.
Mandatory703d6c receives those captured values and addresses. Length0 is an
observed result that still calls703d6c, not a missing-provider substitute.

The outgoing string may have a different observed base from the measured string.
The live text contents/initialization/charset are not invented. Exceptions from
string reads, strlen, late index reads or703d6c retain the earlier decrement;
there is no post-call store, retry or rollback. A raw link-1 store is not a socket
close, queue removal, completed disconnect or an enclosing Player-function exit.

## Exact shared storage and existing interfaces

The leaf memory type is the existing `IExternal_PlayerBindingMemory`, including
its native-width Write64. `New_PlayerBusinessMemory` is a NEW thin binding: the
one external object must implement both that existing interface and the existing
`IExternal_PlayerSegmentStorage`. The original `New_PlayerSegmentMemory` is
constructed over that exact object and the exact finite task/config owners.
All widths must alias one per-byte-known backing; no snapshot, copied cohort,
new timer dictionary, zero initialization or second external store is supplied.

DWORD/QWORD reads and DWORD writes delegate to the original facade and its owned
regions. QWORD writes are allowed only outside owned task/config regions.
Touching/crossing either owned region fails before delegation; QWORD address
arithmetic is checked. A QWORD is not split into two DWORD writes, so a Write64
failure remains one mandatory operation rather than an invented partial pair.
These ownership/width/address restrictions are explicit NEW managed safety limits,
not native checks. Missing Write64 capability fails binding rather than upgrading
an observation-only provider into writable storage.

## Thin composition and unchanged outer flow

`New_PlayerPreCheckerBusinessComposition` internally binds the three old business
call sites to these actual leaves, then constructs the frozen notification
composition and segment runner. The timestamp/counter leaves, actual task setter,
queue, notification builders, runtime helpers and checker integration use the same
external bytes and owned objects. The prior63/102/78/80/150/111 overlays remain
unchanged and are verified in `FROZEN_INPUTS_UNCHANGED.json`.

The original caller still tests byteP+144 once, then DWORD P+b0 before the first
timer. After its normal return the second timer remains reached even if a callback
changed those guards. Both receive the same saved full64 T. A first failure stops
before the second timer; the outer flag0x10 gate remains after all WorkA work.

The counter caller retains P+6830 exactly1 and saved-NPC signed16 level>54. That
saved NPC is distinct from later runtime/checker fresh lookup. After normal counter
return, including a link-1 store, WorkB proceeds to elapsed storage and later date/
notification work. The actual unchanged outer Lifetime gate later handles the
link through its still-mandatory offline boundary. The new leaves do not grant
visit eligibility, bypass checker guards or reinterpret PC messages as mobile.

## Validation boundaries

Tests use explicitly initialized synthetic observations with strict byte-known
storage. They exercise full64/high-bit/zero/negative timestamps, fresh first/second
stamp differences, thresholds and signed overflow, exact script arguments, callback
and Write64 failure prefixes, raw counter wrap, independent second/third reads,
three independent string GOTs, low32 size_t truncation, late Player index, observed
zero length, shared narrow/wide views and rejected owned-region QWORD writes.
Integration cases reuse genuine frozen parent runners, notification packets,
Lifetime gates and real checker slot8. This proves finite composition behavior,
not script availability, live string contents, active missions or production state.

Final Debug and Release each pass73 named cases with zero failures, warnings or
build errors. All30 directed compiled mutations fail their specified semantic
assertion. The48 retained DLL/PDB bindings and175 unique source-document checksums
match;56 explicit build inputs remain unchanged after the final build. Both build
servers report successful shutdown. These are finite harness/identity checks, not
proof of73 independent live gameplay scenarios.

Final build/test/mutation counts, explicit inputs, actual retained binary/PDB
identities, source-document checksums and fixed-main dependency readbacks are
retained with this report. Independent review and parent publication approval
remain separate from author sealing.

Historical mutation test-DLL identities are recorded individually in negatives.json.
The wrong-script-literal mutation has test DLL SHA256 beginning9e3c23fc, while
the final Debug test DLL and the other29 mutation logs begin eeb2fa9f. Changing
a public const can change referencing metadata; all30 compiled logs independently
record the same73 test names and their targeted failure. Historical DLL/PDB files
are not retained, so these records are not a claim that every mutant binary equals
the final binary or that historical artifacts can be re-audited as retained outputs.
