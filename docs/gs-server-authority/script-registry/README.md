# GS script registry and startup source contract

## Main findings: source profiles differ

**`settings/script_init.txt` has different active settings in the pinned loose repository and original settings package.** Do not merge these two profiles or infer that a row is active from its filename alone.

| Source profile | Original bytes / identity | Row 3 | Row 4 |
|---|---|---|---|
| Pinned loose file | 156 bytes; Git blob `0850b8135836d26a8ae7d8907ce295dc7d352851`; SHA256 `1451eca5343a5ec271ac054ebd0e9612361825c199685e177087b2d39859ee72` | `\script\missions\yp\pop_ex.lua`, `Init`, **0** | `\script\function\zk_update\zk_main.lua`, `Init`, **0** |
| `settings_s.pak` member `0x61fe3dab` | 155 bytes; SHA256 `5cff54e112ce8bd35648e7c003bb46f22a1c124b438d9a4d43b27496872e9bb8` | same path/function, **1** | same path/function, **1** |

The loose bytes were recovered from connector text only by a reversible Latin-1 encoding and then matched against the **original Git blob and 156-byte size**. The connector's UTF-8 display string is not used as the original file. Exact raw bytes are backed up in `inputs/gs-script-registry-source/settings/script_init.txt`; both tiny original table profiles are included in `evidence/script-init-profiles.json`. The package member's Git-style content identity is computed metadata, not a claim that it is the pinned loose Git object.

Four additional conclusions follow from original machine code:

1. There is a real loose-file registration route even when `script_s.pak` is unavailable: startup recursively enumerates the rooted `\script` directory, then separately handles `\settings\static_script`. This is an original `chdir/opendir/readdir` call chain, not an inference from seeing directories in a repository.
2. `\data\settings_s.pak.txt` supplies a static-script **name list** when available. The exact pinned Git path returned 404, and the queried member ID is absent from the two supplied original KAPK archives. The code still proceeds to recursive loose static-directory scanning if the list does not open. This says nothing about unknown external deployment files or packages.
3. Registry entry, file availability, successful Lua loading, and successful handler execution are different states. Registration creates a KLua object and stores its name/hash; actual file reading and initial Lua processing are lazy. The region check only tests registry membership.
4. The hardcoded `script_data_center_init` startup attempt is a separate entry after script_init processing. The two loose Enable=0 rows neither disable that attempt nor prove old_sys/autoexec succeeded. The dependent Lua and event path remains conditional on registration, source opening, included files, host bindings and successful initialization.

No original GS, Lua, or unknown library was executed. No servercfg deployment values, credentials, keys or worlddb-derived data were read or included. Existing code and frozen reports in target were not changed. This stage is a source contract, not a Lua interpreter or gameplay implementation.

## Provenance and original names

All GS sources are fixed at [`5988037fa7f800370581c30c23d3b12a37655a9c`](https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c). The original executable blob is `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`; the previously independently decoded ELF is 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

`KSortScript`, `KLua`, `KEventCenter`, `KMis`, `g_LuaScript`, and the `LoadScript` Lua API name have original symbol/table evidence. Other labels here such as registry, bulk scan, lazy loader or startup stage are semantic aliases; their addresses identify the actual code. In particular objdump's nearest exported `Decrypt`/`KMemList` captions do not identify these stripped functions.

`evidence/elf-witness.json` contains 31 bounded code ranges, 42 rel32 calls, 14 literal strings, three KLua vtable slots and the exact GameScriptFuns name/function pair for LoadScript. `source-provenance.json` has six exact Lua file identities and fourteen bounded package path observations; `source-excerpts.json` keeps only the relevant startup lines.

## 1. Startup order and name registration

The recognized initialization path at `0x4b0a58` calls `0x4aff4f`:

```text
0x4aff5b -> 0xd6d6fc     initialize event-center data and datacenter path hash
0x4aff6a -> 0x6f596c     destroy/reset previous g_LuaScript registry object
0x4aff79 -> 0x6f5906     allocate/recreate the registry/Lua-host object
0x4aff9f -> 0x6f59b4     bulk name registration
0x4affac -> 0xd78bd6     process settings/script_init.txt
0x4affda -> 0xd6f3e4     independently attempt script_data_center_init
```

The event-center initializer `0xd6d6fc` computes/stores the datacenter path hash; it does not itself execute the datacenter Lua file. The later dispatch uses the same `g_LuaScript` registry, not a separate, implicitly ready script registry.

### Two bulk discovery routes

`0x6f59b4` calls `0x6f5d44("\script")`, then `0x6f5de2("\settings\static_script", "\data\settings_s.pak.txt")`.

**Manifest route (`0x6f5de2`):**

- Opens the manifest with the normal read-only KTabFile factory `0xf5a0d4`
- Uses rows **3 through table height**, column **4**, output capacity **256** (255 data bytes)
- Uses byte-exact `strncmp(value, static-prefix, strlen(static-prefix))`
- Matching values go directly through `0x6f60f2 -> 0xf68186` for registry insertion
- This branch does not apply the directory suffix filter, path-segment boundary checks, case folding or slash rewriting before its prefix comparison. A longer name sharing that prefix also passes the literal prefix test
- Whether manifest open succeeds or fails, normal control continues to `0x6f5f84 -> 0x6f5d44` for the loose static-directory scan

No actual complete manifest content is available in the inspected source profile; no real manifest-derived registration count is invented.

**Loose directory route (`0x6f5d44 -> 0x6f613c`):**

- Resolves the engine-rooted path with `0xf560df`, then changes `\` to `/` for the OS path
- Calls `chdir`, `opendir(".")`, `readdir`, and `closedir`
- Recurses into entries reported as directory type 4, excluding names beginning with `.` in that directory branch
- A separate legacy branch can also recurse when a backslash occurs before the first dot in an entry name; this is not generalized into a safe modern filesystem traversal policy
- Otherwise names longer than three bytes with final `.lua` or `.txt`, tested with `strcasecmp`, are registered through `0x6f5fce -> 0x6f60f2`
- `0x6f5fce` constructs the registry name from current-directory bytes relative to the configured engine-root length plus the entry name, using `%s/%s`
- Directory-open/change-directory failure returns from that scan. A registration failure prints a diagnostic and enumeration continues. No sorting step was found in this traversal

These are static reachable OS operations. A repository directory's existence is not evidence that an original running process actually enumerated it, with matching permissions, current directory, d_type values and raw filename bytes. No live registry count is asserted.

## 2. Hash identity and lazy loading

`0xf68186` rejects a null/empty registration name, computes `0xf5680b`, and queries its map. An existing hash returns the old object; no secondary filename comparison appears in this branch. A new object is created, given the name, reset and inserted. Thus first insertion for a hash wins until explicit replacement, and filesystem enumeration order is not a source-defined tie breaker.

The shared hash `0xf5680b` folds ASCII A–Z, changes `/` to `\`, uses signed high bytes with original uint32 arithmetic, and final XOR `0x12345678`. It is the same original filename hash recovered in the package module. It is not Unicode/culture lowercasing. The manifest's preceding `strncmp` filter is stricter than this normalized hash identity.

The original KLua vtable base is `0x1c26ee0`, address point `0x1c26ef0`:

| Slot | Target | Observed action |
|---:|---:|---|
| `+0x48` | `0xf6875c` | copy name into object+0x0c with strcpy |
| `+0x10` | `0xf67678` | reset/init state and reference set, no file open |
| `+0x20` | `0xf653f0` | lazy file read and Lua-buffer/initial-call path |

The registration calls the first two slots, then stores the object at the computed hash. Object+0x11c initially contains 0. The region path `0x6f654c -> 0xf6841c` only tests whether the hash exists in the registry, as described in the [NPC definition contract](../../gs-foundation/npc-definition/README.md).

Later lookup `0x6f641c -> 0xf68302` checks the state at +0x11c and invokes slot+0x20 if needed. `0xf653f0` opens the stored name with `0xf55a87(path,0,0)`, checks full read length, then calls the buffer-processing boundary `0xf65240` and initial-script-call boundary `0xf6568a`. Those paths are not executed by our tools and are not reimplemented here.

A missing file, short read or failed initial script load can make this later lookup return null **without removing the preexisting registry entry** in the examined failure branch. Consequently:

- absent registry name: region validation can clear the NPC script path
- registered name: region validation can keep the path, even if later file/handler loading fails
- successful source loading still does not prove the requested Lua function, dependencies and host APIs all succeed

The original unbounded strcpy and fixed path buffers are documented only. No memory-unsafe copy or path traversal is reproduced.

### Dynamic registration exists too

GameScriptFuns index 512 contains `LoadScript -> 0xe52d1d`. For a nonempty argument it calls `0x6f63da -> 0xf684a0`, which removes an existing matching registry entry and re-enters `0xf68186`. There is no filename-extension filter in this wrapper. It discards the registration result and returns native eax=0; that is not treated as a successful script-execution status. Actual dynamic calls from arbitrary Lua content are outside this startup-only audit.

## 3. script_init is a function-attempt table

`0xd78bd6` opens `\settings\script_init.txt` with the ordinary table loader. It reads rows 3..height. `Enable` uses the table integer getter with default 0; **any nonzero value** reaches the call, not only positive 1. `Script` has capacity 128, `FuncName` capacity 64. The helper call at `0xd78e0c -> 0x7eda09` hashes the script name and goes through `0x7eda99 -> 0x6f641c`, so it also depends on a registered/lazily loadable name.

The table does not itself enumerate the script tree or replace the earlier registry discovery. Missing script_init returns 0 locally; the caller at `0x4affac` does not test that result before attempting datacenter initialization. Likewise the per-row helper return is not checked before continuing/logging the next row. These are local observed failure paths, not a claim that all outer startup failures are nonfatal.

Normal file-source precedence is the independently proven loose-first opener. Supplying the pinned loose table therefore requests neither of the two Init functions; a package-only table source requests both. Whether either request actually runs successfully remains unobserved. No conclusions about the content or effects of those two functions are manufactured here.

## 4. Reconcile datacenter → old_sys → autoexec

This chain is independent of the two script_init rows:

1. C++ always reaches the hardcoded datacenter attempt after script_init returns normally: `0x4affda -> 0xd6f3e4 -> 0xd6f71a`
2. `0xd6f79b -> 0x6f641c` obtains the already registered datacenter name through the common registry and lazy loader. A null result logs/returns 0 before the function call
3. The independently verified datacenter source (`script_data_center.lua:11–26`) defines `script_data_center_init`, includes the framework, and calls `IsolateCenterImpl:_init`
4. The verified isolate-center source includes `script/isolate/function_list.lua`; its `_load_isolate_list` tests `enable > 0`, then sends `isolate_register_self` to the target script. This positive test is different from script_init's nonzero test
5. The pinned loose function list line 19 contains `{1, "\script\isolate\functions\old_sys\main.lua"}`. The old_sys source declares priority 1 and zero date gates. Those are source values, not a runtime success record
6. IsolateBase calls `on_add_watches()` at **step 3** (`isolate_base.lua:312–331`). The isolate center's declared maximum is three steps. Successful module registration/date bookkeeping is still needed to reach that callback
7. `old_sys/main.lua:23` adds the `event_server_start` watch for `script/global/autoexec.lua:handle_event`; that handler calls `main`, whose source calls Addsh and Addtj (`autoexec.lua:29–46`)
8. The later C++ event emission is separately visible at `0x4b0e42 -> 0xd6d774`, with the `event_server_start` literal

The first three static framework Lua files are present in settings_s.pak with exact bytes matching the pinned loose blobs. The function list, old_sys main and autoexec paths are absent from the two inspected KAPK ID sets, while their pinned loose source files are independently available and hash-verified. This does not prove an original process registered, loaded or executed them. The original loose directory route explains how they *can* become registry candidates when supplied as matching filesystem bytes.

This refines the earlier `npc-quest` audit: its source call chain remains valid conditional evidence. The new Enable=0 observation controls only its two table rows. It neither disproves datacenter/old_sys nor upgrades Addsh/Addtj into a verified current runtime effect. All included files, host bindings, registration callbacks, date/state conditions and event dispatch must succeed before the dynamic NPC side effects occur. This stage does not run them or recover all of those host behaviors.

## 5. Code-page and availability limits

Identity stays in original bytes through registry hashing, stored names and file read. These observed functions contain no filename transcoding step. That is not a program-wide assertion: other parts of the executable import encoding APIs and are outside this path's scope.

A UTF-8 repository filename, a GBK string in Lua, and a deployed OS filename are not automatically equivalent. Raw path observations are required before promising a complete registration catalogue. The loose script_init header uses legacy single-byte text; Chinese Lua excerpts use a verified reversible display encoding. Neither display choice rewrites source bytes or asserts a universal GS code page.

Only the named manifest lookup and the two supplied packages were checked for absence. Missing script_s.pak / update_s.pak in the current pinned data-tree profile was established separately by the filesystem audit; no claim is made about unseen deployment files. No original process was started to inspect its current directory, loaded registry or Lua state.

## 6. Reproducible checks and next bounded proposal

From the repository root after integration:

```sh
python -B docs/gs-server-authority/script-registry/verify_contract.py
python -B docs/gs-server-authority/script-registry/verify_contract.py \
  --elf ../analysis-inputs/SO2GameSvrD.static-derived.elf \
  --packages ../inputs/gs-packages \
  --pak-reader docs/gs-foundation/pak/gs_pak.py \
  --authority-root ../inputs/gs-authority-source-texts \
  --script-root ../inputs/gs-script-registry-source
sha256sum -c docs/gs-server-authority/script-registry/FROZEN.sha256
```

224 portable static checks; 366 with the exact original ELF, packages and raw source backups. Checks cover source hashes/blobs, profile row bytes, source line ranges, rel32 destinations, KLua slots, the actual LoadScript API table entry, hardcoded filenames and bounded package absence. They do not execute any source script or claim a live registration/handler pass.

Proposed next module, **not implemented here**: a byte-only ScriptStartupCatalog that preserves source profile/hash and lists script_init's row/Enable/Script/FuncName; separately accepts explicit directory-entry observations or the optional manifest and reports *registration candidates*. It must keep candidate, registered, source-loadable and executable states separate. Because the real manifest is absent, its filtering semantics initially have only static/synthetic validation. No Lua interpreter or guessed quest behavior is proposed as part of that catalogue.

Frozen whitelist: this directory's seven manifest-listed files plus FROZEN.sha256, eight total. Exclude collection scripts in staging runtime, full Lua sources, original archives/ELF and all unrelated configurations.
