# Search companion independent semantic audit — Phase15

**Finding:** no ordinary-domain mismatch was found between the frozen companion
and the four original FDEs in this review. This is not a complete equivalence
proof, native execution, or permission to supply guessed environment behavior.
The frozen companion and its published tests were not edited.

This audit does **not** import the author's ScriptedSearch, Program, case labels
or test assertions. It compiles exact copies of the two inspected library inputs
with a separately written, stateful fixture. Its inputs/callback effects are
hypothetical, not original runtime data or asserted native callee behavior.

Result: **24 independent pure scenarios /75 explicit checks PASS**. The audit
records every observed storage/native call in `counterexamples.json`. It checks
all19 original conditional jumps and20 direct call sites from four FDEs/1,186
bytes, and separately inventories the important read/store order. The native
branch entries are static reviews with input references, not measured coverage.

## 65535 is a signed DWORD initial best, not ushort conversion

The decisive original instructions are:

| PC | Bytes | Operation |
|---|---|---|
|642340|`c700ffff0000`|`mov DWORD PTR [rax],0xffff` initializes outBest|
|6424fd|`3b459c`|32-bit compare distance against vision|
|642500|`7d31`|signed JGE rejects distance >= vision|
|642508|`3b45e8`|32-bit compare best against distance|
|64250b|`7e26`|signed JLE rejects best <= distance|

No ushort truncation appears. The initial65535 upper bound is strict, but applies
to the signed wrapped result, not to a widened/saturated geometric distance.
Subtraction, bitwise absolute and addition all retain wrap32 behavior. In
particular, AbsWrap(INT_MIN)==INT_MIN and INT_MAX+INT_MAX wraps to -2.

## Reproducible omitted/incorrect-rewrite counterexamples

These are small independently specified arithmetic, address-selection and policy
countermodels, not a full mutated-program test suite or an emulator of GS.

| Input / observation | Frozen core and original instructions | Deliberately wrong rewrite |
|---|---|---|
|d65536, vision100000|Reject; best remains65535|ushort(d)==0 incorrectly wins|
|d65535, vision100000|Reject equality with initial best|`<= best` admits candidate|
|dx=dy=INT_MAX, vision0|Wrapped d=-2 wins|Unsigned comparison rejects|
|selfX=INT_MAX, otherX=INT_MIN, vision10|Subtract wraps to -1, abs1 wins|Widen subtraction first produces4294967295 and rejects|
|otherX=INT_MIN, self0|Wrapped absolute remains negative and can win|Math.Abs(int) throws|
|d10, vision10|Reject equality|`<= vision` admits|
|Two node/region distances7|Earlier traversal wins|`<= best` replaces it with later traversal|
|Near B flagged80000; farther C unflagged|Raw search B; outer wrapper returns0; no retry|Prefiltering B or retrying C returns C's index|
|Relation callback changes self point after own list began|Own list keeps captured point; next list refreshes|Recenter per-node or cache for entire search changes winner|
|Relation callback changes current node's next link|Next read afterward sees the changed link|Prefetched next visits a different actor|
|First neighbor1, second neighbor3; distinct valid base handles|Uses the second neighbor with first captured destination base|Caching the first neighbor selects a different valid region|

The new neighbor witness uses valid, positive, distinct indices/base mappings.
The prior author's nonnegative→negative fixture can check an API call shape but
does not prove that a real native negative array index addresses valid storage.
That old fixture is preserved, not reinterpreted as a live memory-validity proof.

The stateful fixture's relation callbacks intentionally mutate declared test state
to distinguish captures from rereads. This does not claim that a particular live
relation call actually mutates position, links, or actor world/region fields.
Real native callees and their true side effects remain unimplemented obligations.

## Native branch and observation-order review

`native-audit.json` contains all19 Jccs, their exact bytes/FDEs, independent review
meaning and focused input references. Important order constraints rechecked from
the original code, separately from the author's expected traces:

| Part | Required order and return behavior |
|---|---|
|641c32 wrapper|Forward vision with mask8/excludedUID0/bypass0; return raw actor result|
|641ab4 world|Root pointer loads, actor+74, signed index*0xc70; cache world pointer once|
|Own list|World+18, actor+7c, signed region index*0x1f88, region+8 list, list search|
|Neighbor guard|Fresh world+18, fresh actor+7c, first neighbor; only signed negative skips|
|Admitted neighbor|World+18 destination base, world+18 index-source base, fresh actor+7c, second neighbor, destination+index; no second sign check|
|Regional merge|Search own then slots0..7; strict smaller list distance replaces; ties retain prior result|
|6422fe start|Store outBest65535 before Position(self), then First(list); self position retained for this list only|
|Candidate prefix|Node+18, fresh pool lookup, UID, then actor+15c|
|Relation branch|If actor+15c==13: Index(candidate), Index(actor), RelationByIndex(...,0); otherwise pointer relation|
|Filters|Relation mask, optional gate, Action5, Action6, AttributeC2 bit0, candidate Position; rejection skips subsequent filters|
|Distance/update|Wrap32 subtraction/abs/add, signed strict vision, signed strict best; write outBest then replace local winner|
|Advance|Next(current node) after all callbacks/rejections; no zero-distance early return|
|e0a656 wrapper|Vision read, one complete raw search, nullable-winner check, only winner's80000 flag, then Index if valid; returns0 otherwise|

Each storage/address interface remains a projection: native address arithmetic is
not an extra gameplay callback, and implementations must not add bounds repair,
sorting, deduplication, synthetic IDs or convenience null handling. The review
does not prove arbitrary concurrent memory behavior, invalid lifetime safety,
cyclic list termination or exhaustive combinations of opaque return/effect values.

The independent suite additionally supplies data-driven pool/UID/relation/gate/
action/attribute rejections, bypass-mask4, both final-winner outcomes, and null
winner. The table references selected witnesses rather than claiming every scalar
value, pointer shape and side-effect combination is covered. Zero first-neighbor
behavior, for example, is established by the signed JS instruction here, not by
the new positive-neighbor counterexample alone.

## Genuine API projection limitation: outBest aliases actor+15c

At642340, a native caller's distance pointer is written with65535 **before any
Position/First/UID/kind operation**. If an arbitrary caller aliases that pointer
to actor+15c, the store changes the later kind13 decision. For a fixture with
pointer relation0 and index relation8:

- The C# value-result API, with original actor+15c=13, uses index relation and
  returns B.
- The self-written alias-store countermodel first writes actor+15c=65535; the
  subsequent same decision tail uses pointer relation0 and returns null.

This is an **out-of-domain native ABI difference**, not an ordinary core bug.
The actual641ab4 callers use private stack out slots: LEA at641b15 addresses
`[rbp-0x38]`, and641bc7 addresses `[rbp-0x34]`. Neither aliases actor storage.
The pure witness performs the one explicit store as a model preparation step;
it does not run/emulate native instructions. Arbitrary null/aliased output
pointers and native invalid-memory faults remain outside the managed value API.

## Preserved test-harness failure

The first audit run built successfully, then the intentionally wrong unsigned
countermodel attempted a checked negative-int→uint conversion and threw before
that case invoked the recovered core. `failed-run-record.json` preserves its
source hash, failure, exact expression and correction. The wrong model now uses
an explicit unchecked cast, as intended. No core change was made. Final build
and24/75 test run pass. This harness failure is not a native semantic mismatch.

## Next recovery target selected from exact evidence

**Prioritize ordinary relation4c8dc8 +96a358**, not the much larger special
index relation4c8f0a. This is the branch used by ordinary candidates whose
actor+15c is not13, and it is small enough to recover without guessing broad
player/party relation rules:

- `4c8dc8..4c8f09` (321 B): each side with opaque+15c==7 attempts pool replacement
  using opaque+E8; a null pool result retains the prior actor. When both selected
  actors' +D8 pointers are nonnull, call96a358; a result other than1 is returned
  directly. Otherwise use the default relation matrix.
- `96a358..96a490` (312 B): null/same-pointer branches, same pointer result4,
  lookup-based selection, deadline comparison, removal and fallback callbacks.
  Map/key/getter/erase helpers require separate interface proofs; no defaults.
- Original relocation at1e89fb0 is `R_X86_64_GLOB_DAT` to
  `g_cNpcToOthersRelation` at1e94e60; dynsym gives OBJECT size1024. The wrapper
  indexes a DWORD at row*16+column. This provides real symbol/size/stride evidence,
  not an inferred Unity relation table. **The original full matrix is not exported.**

The two bounded proposal disassemblies, byte hashes, relocation and symbol lines
are pinned in this audit. They are target evidence only; this audit adds no new
relation implementation. The table should remain a required injected source.
Special4c8f0a is4505 bytes with many additional callees; it is a separate later
scope, not something to pretend the ordinary wrapper has already recovered.

## Reproduce

Copy this audit to a writable directory. Existing .NET8 suffices for pure tests:

```text
dotnet build IndependentAudit.csproj -c Release
dotnet run --project IndependentAudit.csproj -c Release --no-build --no-restore
```

The two files under `frozen-input/` are exact copies of the published companion's
library source; tests do not write the old package or depend on its author suite.

For optional static checking, supply the separately authorized ELF and a readable
copy of the frozen companion, plus existing Python/readelf/objdump:

```text
python audit_static.py --elf PATH_TO_DERIVED_ELF --source-package PATH_TO_FROZEN_SEARCH_PACKAGE
```

This writes only this audit's native-audit.json and the two tiny next-target asm
files. No original binary is executed or downloaded. Do not run a writing audit
inside a frozen publication package. Publish only manifest-listed source/report
files, excluding bin/obj/cache and all original binary/runtime resources.
