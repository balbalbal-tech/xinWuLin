# Script registry instance boundary

This is a finite **static contract and reproducible byte audit**, not a production registry implementation. The membership query is closed as a read-only function of an already-existing valid tree. Normal creation of that tree's actual KLua values also changes a live runtime state and invokes constructors/reset/lifetime helpers. Those dependencies are not replaced with a HashSet, catalogue rows, forced flags, arbitrary booleans, callbacks that return success, or empty destructor implementations.

No production source is changed. No original GS, native library, Lua runtime or script is initialized or executed. Existing FixedNpcEntry continues to stop on a nonempty script at `PendingRegistryLookupAt6ce5b0`; the supplied ScriptStartup catalogue is still a catalogue of candidates.

## 1. What makes membership true

`0x6f654c` takes a wrapper receiver and a C-string pointer. A null pointer or zero first byte returns int0 before dereferencing the wrapper receiver. For a nonempty path it reads receiver+0 as the host pointer and calls `0xf6841c`. It does not create a host when that pointer is null; there is no null-host admission on that positive path.

`0xf6841c` computes `0xf5680b(path)`, finds the uint32 key in the host's tree at host+8, compares its iterator with end, and returns int0/1. It reads neither the stored KLua pointer nor any source script bytes. A key with a null payload would still satisfy this membership check; subsequent object lookup can fail. An existing valid key, a nonnull KLua object, a loaded script, and an executable function are separate facts.

The exact read-only lookup closure is:

- end: `f68942 -> f68c00 -> f68ffc`
- find: `f689d6 -> f68cba`; root at map+0x10, end node at map+8
- lower bound: `f6905e`; node key at+0x20, left at+0x10, right at+0x18
- comparison: `45d3a8` uses uint32 `SETB`; it is unsigned, including high-bit keys
- final exact-key decision: `f68cba` compares the lower-bound candidate with end, then tests query<candidate; equality alone survives
- iterator inequality: `f6895c`; equality: `f68dc6`
- accessor closure: `f69016`, `f690f0`, `f6975a`, `f69786`, `f69798`, `f69bc4`, `f68f52`, `f68f64`

All stores in this proved caller chain are to local frames or stack iterator outputs. There is no insertion, allocator, script loader, virtual object method or registry mutation in the lookup closure. It presumes a valid existing tree; corrupted native pointers/cycles are not silently interpreted as an empty registry. No managed registry instance or synthetic hit API is supplied by this slice.

Hashing is the already recovered raw-byte function: ASCII case folding, `/` to `\`, signed high bytes, original uint32 wrapping and final XOR. No code-page transcoding or secondary filename equality test is introduced. `hash-vectors.json` includes a distinct pair of synthetic normalized names with the same hash, plus slash/case and legacy high-byte fixtures. These are arithmetic tests only; no synthetic names are registered.

## 2. Real registration producer and collision behavior

The normal direct producer is `0xf68186`:

1. Reject null/empty path with null return
2. Hash path and find key in host+8
3. If key exists, return its old payload at node+0x28 immediately. Do not recompare names, allocate, reset or reload. Even an existing null payload is returned rather than recreated
4. If absent, call `0xf651e4(host+0)` at `0xf68226`
5. For a nonnull object call KLua slot+0x48, then slot+0x10
6. Call `0xf67d0c(object, hash)` to insert into the object's reference set
7. Obtain the host map entry with `0xf689fc` and publish the object pointer at `0xf68297`

Thus the original first registration for a hash wins until a separate replacement path is requested. Matching hashes are not merely a performance shortcut followed by a string check. Publishing a real object is the last part of the observed sequence, after its runtime-associated construction and reset.

`0xf651e4` requests 0x150 bytes and calls `0xf65000`. The exact `_ZTV4KLua` symbol establishes the concrete virtual targets: slot+0x48 is `f6875c` (name copy to object+0x0c); slot+0x10 is `f67678`; slot+0x20 is the later lazy loader `f653f0`; deleting destructor slot+8 is `f651be`. Original names for the stripped methods are not invented.

The KLua constructor writes its concrete vtable, raw +8=0, +0x10c=0, +0x110=incoming runtime pointer, +0x118=0, +0x11c=0, constructs its set at+0x120 and clears only the first name byte. On a nonnull runtime pointer it then sets +8=1 and calls:

- `f86a67(runtime, &object+0x118, &savedSelection)`; grows/updates an actual 24-byte-entry context array and allocates a table-like object
- `f8fef3(runtime)`; grows a separate128-byte-row table whose normal body structurally matches the upstream tag allocator and returns an index stored at object+0x10c
- `f86ce1(runtime, savedSelection, null)`; restores the observed current context selection

These are actual allocation/state effects. They are not established by possession of a filename or a manifest row. The null-runtime constructor branch invokes a diagnostic path, so forcing a null pointer is not an admissible substitute for successful normal initialization.

The subsequent `f67678` reset tests object+0x110 and **signed** object+0x118>0 before calling `f86d37` to clear its runtime context, then sets raw +8=1 and clears the object's reference set. The set insertion `f67d0c` follows. A generic dictionary insert would omit these prior effects and their failure/lifetime boundaries.

The examined normal registration chain does not invoke KLua's source-load slot+0x20 or the later buffer/initial-script path. It nevertheless depends on a live runtime's allocation/reference machinery; this audit does not certify every transitive error, GC, allocator or hook path as harmless. No script compilation/execution is performed by this recovery tool. The later lazy route `f68302` checks the separate raw object+0x11c flag through `f68748`, invokes slot+0x20 when it is zero, and can return null while the registry key remains present. Raw +8 reset state is not interchangeable with +0x11c.

## 3. Receiver creation, the 10000 parameter, and lifetime

The fixed binary's global-construction call at `0x4b9b66..0x4b9b75` supplies integer 10000 to `0x6f58c4(g_LuaScript, value)`. The wrapper stores it at+8, then `6f5906` allocates a 0x50-byte host and passes that integer to `f67e58`. The host constructor initializes its map and other raw fields, stores the argument at host+0x48, and **unconditionally** calls `f67f46`.

`f67f46` passes that integer to `f8e590`, stores the returned runtime pointer at host+0, and, when nonnull, proceeds through four library-initialization entry points (`f96bd0`, `f993bb`, `f9bd8f`, `f99c36`) before creating the separate host+0x38 KLua object and resetting it. These calls have not been replaced or declared complete.

The bounded initializer evidence at `f8e38b` treats zero as1024 and otherwise adds20 before passing the adjusted value onward at `f8e518`. This is not a boolean VM-disable flag. On the observed10000 path the adjusted value is10020. The normal application startup later resets/recreates the host at `4aff6a/4aff79`, binds further APIs at `4aff88/4aff90`, then reaches bulk discovery at `4aff9f`; a candidate list cannot stand in for those steps. The constructor value is the proved fixed call argument, not a claim that all possible warm process mutations are known.

Normal cleanup is also substantive. `f67fe8` iterates map values, calls each nonnull object's deleting virtual destructor, clears the tree, resets host+0x4c, deletes the separate host+0x38 object, then calls runtime close `f8e773` before clearing host+0. KLua destruction calls `f67804` and clears/destroys its reference set. The replacement route `f684a0` deletes an existing object and erases its key **before** re-entering registration; it is not a rollback-preserving transaction if later work fails. Native exception paths and allocator failures have not been translated into fake successful cleanup.

## 4. Version and official-source comparison

The ELF contains the exact Lua 4.0 copyright/version string at0x157f080, plain `Lua 4.0` at0x157fcf9 and0x15805a0, and `_VERSION` at0x15805a8. Its dynamic symbols include `lua_dofile`, `lua_dostring`, `lua_setcallhook`, `lua_setlinehook`, `lua_settraphook`, `luaO_nilobject` and `luaO_typenames`. Those are exact binary facts, independently checked against the symbol table.

The official [Lua 4.0 manual, section5.1](https://www.lua.org/manual/4.0/manual.html#5.1) describes the one integer argument to `lua_open` as stack capacity and the zero default as1024. This supports the stack-size interpretation of the proved ELF argument flow; it does not establish binary compatibility.

The official web source under `/source/4.0/` is explicitly labelled **4.0.1**, not the ELF's4.0 string. Its [lua.h](https://www.lua.org/source/4.0/lua.h.html) retains the integer state-creation signature. Its [lstate.c](https://www.lua.org/source/4.0/lstate.c.html) has the matching zero/default versus nonzero/+20 setup and protected initialization pattern. The ELF additionally initializes context-array fields and performs related allocations; matching that common prefix does not close the added path or identify every stripped helper as an unchanged upstream function.

The examined official [luadebug.h](https://www.lua.org/source/4.0/luadebug.h.html) and [ldebug.c](https://www.lua.org/source/4.0/ldebug.c.html) expose call/line hook setters; they do not expose `lua_settraphook`. The corresponding official [lstate.h](https://www.lua.org/source/4.0/lstate.h.html) has those two hook fields. The ELF has three proved setters with field offsets+0xb8/+0xc0/+0xc8, each returning the old pointer after storing the new one. This is evidence of interface/state-layout additions relative to the examined upstream sources. It does not identify a complete fork revision, licensing history, numeric ABI, opcode format or drop-in library replacement.

The official [ltm.c](https://www.lua.org/source/4.0/ltm.c.html) supplies an additional structural match: its tag allocator grows the method table, increments accounted storage and the tag index, initializes the new row and returns that index. ELF `f8fef3` follows that order with128-byte rows; `f8fdda` clears15 method-pointer positions plus the final slot. The matching error literal is also recorded. This is a source-level correspondence, not an exported `lua_newtag` symbol. The24-byte context array at raw state+0xe0 is a distinct structure and is not relabelled as this tag table.

Only official pages were read. No runtime/library/source archive was downloaded, built or executed. `official-reference.json` records the inspected URLs, exact reference-version caveat and limited findings; offline byte tests verify the ELF facts, while the upstream comparison remains a documented manual source review.

## 5. Next finite implementation boundary

A usable registry must preserve an actual host, valid index tree, KLua object identity, raw name bytes, runtime context/reference identity and the relevant cleanup order. No closed normal producer for all of that state is available yet. This slice therefore adds no production registry class and no API that could upgrade catalogue candidates into runtime membership hits.

The smallest next source-backed state operation is `f86ce1`, already fully visible here: for explicit signed count at runtime+0xd4 and current selection at+0xd8, reject an index<0 or index>=count with return-1 and no writes; otherwise optionally output the old selection, then store the requested selection and return0. A future held-state leaf can restore those exact writes with explicit prior observations, but must not label that two-word block a fully created Lua state or make registry entries from it.

A subsequent limited static comparison can align upstream state/table/reference allocation concepts against the ELF's extra24-byte context array and the separate128-byte tag-table rows, treating each extra field/callee as a separately proved dependency. A separate producer step would then close KLua construction/reset/reference insertion, map publication and cleanup before exposing membership to FixedNpcEntry. Any managed ownership/allocation bound must be labelled NEW. The broader VM, opcode execution, host API table, scripts and quests are outside this commit.

## Reproduction

The fixed ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Run the transparent Python verifier from the repository root:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
bash tests/GsFoundation.ScriptRegistryInstance/run-tests.sh
```

In isolated staging add `GS_FOUNDATION_REPO=/path/to/read-only/target`. The runner verifies dependency hashes, machine-code spans, direct-call targets, vtable slots, dynamic symbols, version strings and bounded semantic/arithmetic facts. It regenerates byte evidence with objdump into runtime and compares the deterministic results. Synthetic hash cases demonstrate equality/collision semantics without constructing a registry. All outputs remain under `runtime/gs-foundation/script-registry-instance`; no C# build or runtime-instance pass is claimed.

The whitelist contains only this contract, compact evidence and its verifier/collector/runner. Full ELF/PAK files, original scripts, entire VM source, large call graphs and unrelated configuration are excluded.
