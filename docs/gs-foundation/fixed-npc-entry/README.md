# Fixed NPC record entry prerequisite

This finite executable slice restores the positive fixed-record read prefix of original `0x6ce4aa` on an actual held 208-byte workspace and owned observed-byte cursor. It stops at the first unclosed registry or name-replacement boundary. It creates no NPC and does not run a record-creation loop, original native stream, GS, Lua, script handler or world scheduler. Existing Maps, Npcs, ScriptStartup, MemberLoading and OwnedRegionMember remain unchanged.

The important source distinction is that **uint16 script length >127 does not consume or skip any script tail**. The source reads 80 bytes, writes zero only at workspace+80 and continues toward name replacement. This differs from the existing Maps catalogue parser, whose safe complete-file policy rejects length >127.

## Exact original chain and side effects

The original fixed helper takes region `this`, the explicit raw world+8 operand, a file pointer, and section length. It returns 0 if the file pointer is null or the unsigned section length is <=11. Otherwise it requests a 12-byte header at `0x6ce510`. Its record index is initialized to signed int32 zero; the comparison at `0x6ce650..0x6ce65b` is signed `headerCount > index` (`SETG`). Nonpositive header counts return 1 without entering the loop. These outer branches already belong to MemberLoading; the new operation starts at the positively entered body `0x6ce51e`.

| Source point | Exact behavior | Closure here |
| --- | --- | --- |
| `0x6ce544` | Virtual slot0 read of 80 bytes into stack `rbp-0x100` | Complete successful-read observations only |
| `0x6ce546..0x6ce551` | Zero-extend uint16 at workspace+78; unsigned compare with127; `JA` to overlong branch | Implemented |
| `0x6ce582` | If length<=127, virtual slot0 reads exactly length bytes into workspace+80; zero length still reaches this call | Complete successful-read observations only |
| `0x6ce590` | Write NUL at workspace+80+length | Implemented; length127 writes final byte207 |
| `0x6ce5c7` | If length>127, write NUL at workspace+80; no tail read, seek or skip | Implemented, later127 bytes retain prior knowledge |
| `0x6ce5b0 -> 0x6f654c` | Validate script path against existing registry | Empty path branch closed; nonempty path stays pending |
| `0x6ce5be` | If validation returned0, clear only script's first byte | Implemented only after proved empty-path return0 |
| `0x6ce5fc -> 0x4ce256` | Paired display/template name replacement | Separate pending boundary; not called |
| `0x6ce626 -> 0x4ca85e` | AddNpc path, called with raw world operand, record, ECX1 and R8D-1 | Separate unresolved creation boundary |
| `0x6ce647 -> 0x5a9398` | Only after nonnull AddNpc result; ESI0x80000000, EDX1 | Separate unresolved actor-state operation |
| `0x6ce64c` | Increment record index after those operations | Not performed here |

The workspace is the exact observed contiguous `80+128` bytes `[rbp-0x100, rbp-0x30)`. The header starts at `rbp-0x30`, outside this workspace. No original stack zero initialization was found. Reading the declared payload copies bytes after embedded NUL too; only later C-string interpretation stops at its first zero. A payload already ending in NUL still receives the additional terminator at its declared length.

Virtual read return values are ignored by this original helper. This does not establish that an unknown native backend made a complete read. The module therefore admits only explicitly supplied stable successful complete-read observations; it does not infer partial-copy, short-read return, seek or native backend failure behavior.

### Script registry is an independent prerequisite

`0x6f654c` returns int0 for null or empty input without dereferencing the registry pointer. At this specific call site the workspace pointer is nonnull, so the module closes only its empty-string branch. A nonempty string loads the first pointer in `g_LuaScript` then calls `0xf6841c`.

`0xf6841c` hashes the original bytes through `0xf5680b`, obtains the map end iterator, finds the uint32 hash, compares iterators, and returns a boolean existence result. It does not open, register, compile or execute a script. Its hash folds ASCII case and slash and retains signed high-byte arithmetic. Existing [script registry evidence](../../gs-server-authority/script-registry/README.md) distinguishes that registry presence from later lazy loading and handler success. Existing [ScriptStartup](../script-startup/README.md) supplies registration candidates only; its rows cannot fabricate a live registry hit.

This module has no API taking an arbitrary boolean/delegate to complete the registry call. Nonempty paths end at `PendingRegistryLookupAt6ce5b0`, with `OriginalScriptValidationReturn=null`. Empty paths close the original return0, then the caller's exact first-byte clear, and end at `PendingNameReplacementAt6ce5fc`. Overlong paths skip the validation call entirely, so their original validation return also stays null.

### Replacement and creation remain distinct

The previously recovered [Npcs contract](../npc-definition/README.md) already supplies paired-name replacement/table parsing. At `0x6ce5fc`, RSI points at display bytes+32, RDX at template bytes+0, with both capacities32. `0x4ce256` compares both stored/query hashes and exact strings, chooses the first match, copies replacements and writes their capacity-1 terminators. Reusing that data contract does not prove its application to a running native record or that a registry lookup happened earlier. No table parser is duplicated here.

`0x4ca85e` reads original signed32 positions+64/+68, computes the template key through `0x4b306a(mode0)`, and reaches `0x4cb242` at `0x4ca8d2`. It does not consume raw uint16+72/+74/+76 in this fixed branch. Those values remain unnamed.

The wrapper `0x4cb242` uses the explicit world operand as a sign-extended index of the first `g_SubWorldSet` pointer's array, stride0xc70, then invokes coordinate conversion `0x6d9ade` at `0x4cb2a5`. It next invokes `0x4ca9f6` at `0x4cb2dd`. This proves an array-index use; it does not bind the operand to `MapDescriptor.MapId`, prove the array exists or make a negative/out-of-range native pointer safe. `0x4ca9f6` first calls pool/manager acquisition `0x4d5220`, and the positive path later reaches actor/template initialization `0x5ad3f6`. These operations and full KNpc construction/reset remain other prerequisites, not success stubs.

After a nonnull result, `0x4ca85e` writes actor+0x98/+0x9c positions, +0xa0 from the supplied R8D-1, copies display name to+0xac, hashes it to+0xcc, initializes/copies the script field at+0x1058, and writes its terminator indexed by the original uint16 length. That final source behavior has a wider unsafe domain than its `strncpy(...,79)` copy and is not emulated by this record-read prefix. The fixed-loop post-call `0x5a9398` is not a harmless marker: it consults actor state, updates flags at+0x1448, and has additional dependent work. It cannot be omitted while claiming an NPC spawned.

No exact native method symbols for these stripped entries are claimed. Address-named operations are used. The original dynamic symbols establish `g_LuaScript`, `g_GlobalVariable`, `g_SubWorldSet`, `KSortScript` destructor and KLua vtable names; a nearest-symbol caption printed by objdump does not identify a stripped method.

## Executable API and held state

Namespace: `Jianxia2.Server.GS.FixedNpcEntry`; project `server/GS/FixedNpcEntry/GsFoundation.FixedNpcEntry.csproj`.

- `Recovered_FixedNpcRecordWorkspace.NewUnknownPrior()` creates held storage whose bytes all report unknown, regardless of CLR backing zeros
- `NewExplicitPrior(208 bytes)` owns a full caller-supplied observation; input/output copies do not alias
- `ReadByte` and `CopyObservations` return nullable value plus evidence; unknown bytes cannot be read as zero
- `TryCopyKnownRange` and bounded `TryCopyKnownCString` fail on unknown bytes or an absent terminator; they do not extend into unrepresented memory
- `New_ObservedNpcRecordCursor(bytes, explicitPosition, observationId)` owns a stable input copy and SHA256, bounded to8MiB. The position is explicit and may be an independently observed record offset
- `Recovered_BeginAt6ce51e(cursor, workspace, worldField08Operand, observedHeaderCount, observedLoopIndex)` admits the normal signed positive loop condition, with explicit index in0..count-1. It does not read/construct a world or silently derive the raw operand from a map ID
- `Recovered_Advance` executes one source prefix stage; `Recovered_RunToBoundary` reaches only a registry/name-replacement/insufficient-observation stop. Neither increments the source loop index

Snapshots retain their own cursor/checkpoint metadata even if the same underlying cursor/workspace is later reused in a separate explicitly observed operation. NEW version guards reject advancing a stale operation before additional writes. Workspaces can be reused: only bytes overwritten by this prefix get new values/evidence, while old script-tail knowledge remains. These guards are not native race semantics; callers must serialize use of shared cursor/workspace objects.

### Insufficient observations preserve the precise program point

If fewer than80 bytes are available, the NEW adapter stops **before** the virtual call at `0x6ce544`, preserving the entire prior workspace and cursor. If80 bytes were observed but the declared tail is unavailable, it preserves that completed record and the cursor at initial+80, then stops **before** `0x6ce582`. It consumes none of the available tail bytes, writes no tail bytes or terminator, and invents no original read return. This is `NewInsufficientReadObservation`, not an assertion about what a native short read did.

An overlong length does not require even one observed tail byte. It clears the first script byte and stops before replacement with cursor initial+80. This can leave existing supplied tail bytes at the stream's current position. The module does not treat those bytes as the next record: the source still has registry/replacement/creation/post-creation work and its own loop increment to finish.

Managed input ownership, array allocation, 8MiB bound, nonnegative observed cursor, explicit entry admission, per-object version bounds and defensive copies are NEW. Native unchecked reads/writes, integer-address aliasing, CLR-fatal errors and native read partial effects are not reproduced. The208-byte data array, 208-element Int32 enum evidence array (832 bytes of values), and one bounded input copy are payload/accountable storage only; they are not a CLR/process heap budget. There is no filesystem permission or native address represented by a cursor.

## Maps catalogue vs executable prefix

The existing `Recovered_MapInputs.ParseRegion` remains a bounded complete-file inspection parser. It validates the full directory, all fixed records, field-string termination, length<=127 and complete consumption. Those are useful safe catalogue rules. They are not substituted for source runtime control flow here: the original helper does not prevalidate all later records, rejects no >127 record at this point, and performs side effects between records.

The38 original Map100 records are tested as **38 independent record-entry observations** at offsets already produced by that frozen catalogue. The tests compare exact raw80/script bytes with the original PAK member and the separate reader, then confirm all38 nonempty paths remain pending registry lookup. Neither this count nor a template/resource join represents38 spawned NPCs or a successfully executed original AddNpc loop.

A deliberate edit changes the first original record's uint16 length to128. It changes the owned cursor's final position and clears only the script first byte, while leaving the record's length field128. The result stops at name replacement, never reports registry success or creation. The unchanged Maps catalogue would reject that edited record by its deliberately stricter safe policy.

## Verification and scope

The portable runner performs the new .NET suite, reruns the unchanged Maps suite, independently checks exact ELF ranges/rel32 branches, and applies a Python state oracle to every byte/evidence cell in boundary vectors. It independently re-extracts all38 raw records from36 original members and reproduces the edited-input branch. Exhaustive .NET cases cover all65,536 uint16 lengths; every insufficient length1..127 tail size; all short0..79 records; lengths0/127/128/65535; embedded NUL; prior-known/unknown state; repeated workspace/cursor reuse; stale operations; input ownership and admission bounds.

Original input maps_s.pak SHA256 is `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`. ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Evidence paths and machine-code bytes are recorded under `evidence`; temporary workspace paths are replaced with `<repo>`/`<input>`.

```sh
source /path/to/official-dotnet-env.sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_PAK_INPUTS=/path/to/gs-packages \
bash tests/GsFoundation.FixedNpcEntry/run-tests.sh
```

Isolated staging additionally sets `GS_FOUNDATION_REPO` to the read-only integrated repository. All tests, dependency copies and obj/bin stay under `runtime/gs-foundation/fixed-npc-entry`. The runner also checks an ordinary default-project-reference build and identical deterministic outputs. Full original packages, ELF, source tables, runtime vectors and per-record dumps are not duplicated in the frozen deliverable. No GS/native/Lua/worlddb or host file-opening action is part of the production module.
