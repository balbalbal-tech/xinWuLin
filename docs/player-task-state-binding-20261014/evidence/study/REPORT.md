# Player task state, owner binding and access configuration

Static-only bounded recovery. No original GS execution, SDK/build, Git write, Host change, task-system implementation or mission/script graph expansion. ELF identity: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Main reuse is fixed at `ba3ee95f840c21762610032d084eac8ac1a353b2`, not a moving branch. `PINS.json`, `ASM_RANGES.json` and `MAIN_REUSE.json` identify the evidence.

## Result

The constructor/reset/bind path and configuration table-building rules are finite and recoverable. They do not establish an already-loaded Player or eliminate the real mission providers. Three distinctions are essential:

1. Fresh task storage is source-zeroed, but later persisted input writes through the real setter. Fresh zero is not a live-state default.
2. The task member's constructor clears its owner, while the enclosing Player constructor subsequently binds it explicitly. Resetting task values does not clear that owner.
3. Configuration construction zeroes the table; configuration loading first fills it with `0xFF`, even if opening the input then fails. A constructed-zero singleton is not equivalent to configured state.

No actual `taskid_status.txt` was found in the enumerated restored local project directories or six recovery ZIP indexes. This establishes neither a live GS file-open failure nor any key's runtime access code. See `TABLE_SEARCH.json` for exact scope. Unknown input must remain unavailable rather than being converted to an observed null-open/zero table.

## 1. Exact task base and initialization

Use `M = P + 0x68f8` for this task member. In Player constructor `0x4d9010`, instructions `0x4d9217..0x4d9224` add exactly `0x68f8` and call `0x7e6104`. The neighboring member at `P+0x47120` calls `0x51eba8`; it is a different object and owner slot.

`0x7e6104(M)` calls `0x7e612a(M)`, then writes `BYTE[M+0x40800]=0` again. `0x7e612a(M)` calls `0x7e6154(M)`, then writes `QWORD[M+0x40808]=0` at `0x7e6146`.

`0x7e6154(M)` performs this exact ordered prefix:

- `0x7e6171`: memset `[M, M+0x40000)` to zero. This is 65,536 DWORD task slots, matching getter `0x7e61e2` and setter `0x7e6212` indexing.
- `0x7e618d`: memset `[M+0x40000, M+0x40800)` to zero, a separate 0x800-byte auxiliary region.
- `0x7e6196`: byte `M+0x40800 = 0`.
- `0x7e61a1`: byte `M+0x40801 = 1`.
- `0x7e61ac`: DWORD `M+0x40804 = 0`.

This reset has no owner load or owner store. Offsets `M+0x40802..0x40803` are not initialized by the inspected constructor/reset sequence. Do not claim the entire represented 0x40810-byte extent is zeroed or infer a native allocation size from that extent. `0x7e61b8` separately clears only the 0x800-byte auxiliary region.

### Explicit enclosing-owner bind

At `0x4d950a` and `0x4d950e` the enclosing Player constructor loads the same saved P into RAX and RDX; `0x4d9512` writes `QWORD[P+0x47100]=P`. Since `0x68f8+0x40808=0x47100`, this is the task's owner bind.

This store occurs after the task constructor and further member constructors. It is not part of `0x7e6104`, and must not be installed eagerly by a task constructor adapter. The current main Player construction prefix stops at `0x4d93c0` and therefore does not reach this bind. Do not promote the recovered prefix to a completed/bound Player.

The distinct save-queue member at `P+0x47120` has owner offset `+0x40010`, or absolute `P+0x87130`. That owner is not the task owner. The existing setter's live owner rereads must use `M+0x40808` and the same identity that the explicit bind established.

## 2. Persisted-state boundary: why fresh zeros do not close the provider

`0x522654` is a concrete task-input consumer reached at `0x51f0f2`. It resolves Player from its object's `+0x40010`, then addresses `P+0x68f8`. On initial progress value zero, `0x52268f` invokes `0x7e6154`, preserving the already-bound task owner. The input DWORD at buffer+0x16 selects an offset containing a count followed by 8-byte key/value records. Processing is chunked by ten records. The bounded body is preserved for provenance, not offered as a complete safe input parser.

At `0x522793`, accepted records call `0x7e6c44(M,key,value,0)` rather than directly filling a task array. This wrapper obtains the current config singleton, reads its access code using checked getter `0x7ed03c`, and invokes `0x7e6212` with that code. The setter rereads config and still reaches mission callbacks when applicable, despite needSync=0. Persisted input therefore cannot generally be replaced by bulk raw writes. The input consumer also has later correction/notification/title work; those are an explicit stopping boundary.

For precision: the outer record filter rejects signed key>65535 but permits negative keys to reach `0x7e6c44`. Checked config getter `0x7ed03c` returns -1 for key<0 or>65535; setter `0x7e6212` then rejects the invalid key before task access. A special input normalization zeros nonzero value for key0x6b3. This evidence does not authorize inventing a load-completed state, transport framing, or database source.

## 3. Configuration identity and lifetime

`0x7e6cd4` is a lazy singleton getter. Its instance is the fixed object at `0x2aed0e0`; its C++ initialization guard is `0x2aed0c0`.

- If needed, `0x7e6d10` invokes constructor `0x7e6d76` on that fixed instance.
- Constructor `0x7e6d76` memsets exactly 0x80000 bytes to zero at `0x7e6d93`, enough for 65,536 records of eight bytes each.
- Guard release occurs after construction; the source registers destructor `0x7e6d9a`, which has no object effects.
- The getter does not load the table file. Later calls return the same instance and do not refresh contents merely because the file is missing or loading failed.
- Configuration loading is a separate call `0x4b0d3b` getter → `0x4b0d43` loader `0x7e6da4`. The return is not checked at this callsite.
- A separate global cleanup/reset sequence calls getter at `0x4b122e`, then `0x7e70b4` at `0x4b1236`, filling the same instance with FF. This does not destroy/recreate the singleton or reset its guard.

The C++ guard protects first construction, not a proved lock around subsequent table loading/resetting. Preserve the singleton identity and distinguish construction, load attempt, available table state, and unavailable provider. Do not attach a fabricated `Loaded=true` to the constructor.

## 4. Loader and access-code source

Loader `0x7e6da4` first calls reset `0x7e70b4` at `0x7e6dba`. That reset calls memset(config,0xFF,0x80000) at `0x7e70d1`. Only afterward does it construct a smart pointer and call file/table factory `0xf5a0d4(path,0,0)` at `0x7e6de3`.

The exact ASCII path at `0x1401e18` is `\settings\player\taskid_status.txt`. Strings are pinned in `source/config_strings.txt`. Factory `0xf5a0d4` may return null after open/allocation/load failure. Its failure path releases a created table and returns null. Smart-pointer test `0x4bab2e` is exactly a non-null test. At `0x7e6e08`, a null table skips all rows and returns with the already-filled FF table. It never restores constructed zero state or previous configuration.

For a non-null table:

1. `0x7e6e27` obtains height through vtable+0x28. In the recovered KTabFile table this is `0xf5a89a`, reading DWORD+0x0c.
2. Set row=3 at `0x7e6e2c`; iterate while signed row<=height (`0x7e6ff5..0x7e6ffd`). The first two rows are not data rows.
3. Read `TaskId` (string `0x1401e3b`) at `0x7e6e74`: named-integer vtable+0x48 with default=0, output pointer, final flag=1. Its return status is ignored.
4. Skip key<0 at `0x7e6e7b` or unsigned key>65535 at `0x7e6e89`. For accepted keys compute `entry = config + 8*key` at `0x7e6e8f..0x7e6e9c`.
5. Read `RecycleVersion` (default0), then `AccessCode` (string `0x1401e51`, default0) at `0x7e6f35`. Access result is stored directly as a DWORD at `entry+0` by `0x7e6f3e`. No nonzero/range/access validation is applied here.
6. Remaining reads are `ClientModify` and `ClearFlag`, both default0. They do not alter the access DWORD. Source reads ClientModify into the same temporary subsequently overwritten by ClearFlag; preserve this observed sequence rather than assuming it sets an independent bit. RecycleVersion supplies low27 bits of entry+4; ClearFlag supplies bits27..30 from its low4 bits and bit31 from nonzero.

### Named integer behavior and duplicates

The relevant address point is `0x1c269b0` (vtable symbol begins `0x1c269a0`). Vtable+0x48 resolves to `0xf5ae5c`. With final flag=1 it finds the column name using vtable+0x18, `0xf5b918`: first exact matching header in row1, using a 128-byte buffer, wins; absent column returns -1. It then reads the row/column cell into a 32-byte native buffer through `0xf5b6f0`. Only status1 calls atoi. Empty cell status-1 or out-of-range/missing status0 writes the caller's default, here0. Nonempty values use the observed native atoi boundary, not a permissive arbitrary managed parser; overflow/non-ASCII handling remains an explicit supported-domain decision.

Consequences for access state:

- A key never supplied by an accepted row remains DWORD0xffffffff, signed -1, after a load attempt/reset.
- An accepted row with missing/empty AccessCode writes0.
- A missing/empty TaskId reads0, which is accepted and may overwrite key0. Missing columns are not automatically a loader rejection.
- Duplicate accepted TaskId rows overwrite the same entry in source order: later row wins for AccessCode. Duplicate header names resolve to the first header.
- Invalid TaskId rows leave every entry unchanged for that row.
- A subsequent load clears all old rows to FF before reading any new ones. No rollback exists for partially reached row stores.
- The local return accumulator at `[rbp-0x2c]` is initialized0 at `0x7e6dcb` and never assigned again in this complete body. The normal return at `0x7e7019` is0 for both null-open and processed-row paths. Do not use this return as a truthful load-success discriminator or silently fix it while claiming recovery.

### Table resource cleanup and failure order

Smart-pointer constructor `0x4baafe` stores null. Assignment `0x4baace` calls release helper `0x4bba54` before storing its new pointer; at this loader's initial assignment the old pointer is null. Release helper checks the pointer, reloads the object/vtable and invokes vtable+8 at `0x4bba87`, then clears the held pointer at `0x4bba8d` only after the release returns normally. Null pointers cause no external release call. In the pinned KTabFile vtable, slot+8 is `0xf5ba40`; its deeper recycle implementation is not recovered here.

Loader normal cleanup at `0x7e7014` and exception cleanup at `0x7e7030` both call `0x4bab14`→`0x4bba54`. The exception path then resumes unwinding at `0x7e703e`. Reached field failures leave previously committed FF/row writes; cleanup is still reached. Do not drop the unused ClientModify read, suppress table release, null the handle before its external release, retry partial loads automatically, or invent exception rollback. Throwing during unwind cleanup requires an explicit managed-domain policy rather than claiming equivalent native double-exception behavior.

Getter `0x7ed06c`, used by `0x7e6212`, simply reads signed DWORD `config+8*key` with no bounds checks of its own. Its caller has already checked 0..65535. Checked getter `0x7ed03c`, used by the persisted-write wrapper, adds the invalid-key -1 return. These two leaves are not interchangeable if exposed outside their existing callers.

## 5. Main-module reuse, with actual limits

Exact verified main blobs and locally saved snapshots appear in `MAIN_REUSE.json`:

- `PlayerCohort6838/Recovered_Player6838Members.cs`, blob `f9cff04f9e5d99c86690da95a2c68edad53e284f`: already implements `Recovered_ConstructAt7e6104()` with real owned raw data and auxiliary backing, source-knownness, the repeated byte40800 write, and null owner. `Player6838Facts.cs`, blob `20666373733cb702016f42ee845b067bb15286fd`, pins the same source writes.
- This cohort's public bytes API is observation/copy only. Backing borrow is internal test machinery; there is no public runtime Write32, owner-bind, or reset API. An external adapter alone cannot reuse its live mutable backing through the current public surface. Copying observations into another array would create a second store, not bridge the same identity. A reviewed new runtime bridge could operate on the actual owned backing, or a separately owned provider can be explicit about being a distinct composition. No reflection/internal-test backdoor is justified.
- `PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs`, blob `a0ae26c1c4bf9d0e9b885b47110726688d1ff330`, and source-facts blob `82abc850eb8a80da81db1e87c17a722fc3056cfe`: already hold that task constructor at ordinal27. The latest fixed49 prefix stops before `0x4d93c0`, before the bind `0x4d9512`; it is not a bound live Player provider.
- `Configuration/KTabFile.cs`, blob `ad000faf1e9f3fa41556e0db3e42429af3be7b7b`: reusable confirmed-plaintext table view, row count, first-header lookup, and strict integer observations. A narrow by-name adapter can compose FindColumn then GetInteger with default0, retaining per-call lookup/order and the existing defined integer domain. The class deliberately does not implement original conditional pre-transformation or establish that supplied bytes are the runtime task file. Its optional NEW ASCII-equals-tail compatibility route must not silently be selected as original atoi evidence.
- `PlayerChild3a8/Recovered_PlayerChild3a8.cs`, blob `a2122cf5b35d141321fb59c3c31a4f68731e1b62`: construction/partial observation only. It does not prove that the 36 live mapped mission slots are empty, implement `0x74401a` live mapping, or supply mission dispatch.

The fixed-main GS directory inventory contains121 named modules, with no module named Task/Mission; the specific inspected code above and local setter candidate have no config singleton/loader/runtime storage bridge. This is bounded inventory/code evidence, not a repository-wide proof that no related code exists.

## 6. Minimal next component and explicit frontier

A finite next component can recover source-ordered construction/reset and an explicit bind operation; share one storage identity with the frozen setter's memory provider; and represent the singleton/config table lifecycle with an explicit source table/file provider. The initial provider must distinguish known construction from explicit load attempt and preserve FF/null-open/progressive overwrite semantics. A failed or unknown external resource lookup must not be silently promoted to native null-open evidence. Managed address bounds, ownership/lifetime invalidation, and parser refusals should be labeled NEW safety rules.

Still external: verified original task configuration bytes and load transformation/VFS route; persisted Player input and its wider loading lifecycle; live mission slot mapping/object pool/callback registries; event-center, diagnostics and native sender reached by the setter. The task constructor/reset/store does not close these. Do not bind owner=P merely to suppress an unavailable owner provider, treat a missing mission provider as36 empty slots, run callbacks as no-ops, or call a synthetic configured snapshot live GS observation.

Suggested finite tests, derived from source rather than executed here: poisoned task backing zeroes exactly the two ranges; untouched padding; repeated flag00 write; constructor owner null then explicit bind; reset preserves bound owner; sibling save owner never aliased; config constructor zero vs load resetFF; null-open retainsFF; rows3..height; invalid keys; missing TaskId→0; missing AccessCode→0; absent key→-1; duplicate keys last-wins/header first-wins; repeat load clears old rows; exact named-read order/status defaults; getter/checked-getter invalid domains; loader normal0 return; store visibility to existing setter; unavailable providers and destroyed identities fail explicitly. No SDK/runtime tests were run in this study.
