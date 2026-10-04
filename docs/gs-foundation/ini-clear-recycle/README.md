# Owned KIni parsed storage, Clear and mode1 four-slot reuse

This isolated feature owns actual parsed bytes and nodes, traverses and clears them, and recycles the **same KIniFile instance** in four actual cells. It does not replace a parser with a new immutable parser at Release. The original momentum file builds17 sections and152 keys in one65,536-byte arena payload, using21,124 bytes. The allocation including its header is65,568 bytes. These results come from the package and executed parser, independently checked against its raw-line allocation ledger.

Player+871a8, its attempt byte, process-global publication and the full native file-open/load wrapper remain uncomposed. The original rule that a returned open-null attempt still sets the byte is unchanged and not implemented by this slice. There is no parallel Player context, imported ready flag or successful empty Release callback.

## API and same-instance ownership

`Recovered_KIniRecycle` constructs the supported mode1 profile with four null slots. `Recovered_AcquireAtF59378()` returns a `Recovered_KIniLease`. The lease implements `Recovered_IIniRead`, executes the existing string/integer/pair getters against the actual resource-owned body, and exposes:

- `Recovered_LoadPlainAtF56db8(bytes)`: clear the same body, allocate/copy its working input and parse into its actual arena
- `Recovered_ClearAtF572d0()`: source-order parsed-state traversal and bulk clear, keeping the body leased
- `Observe()`: bounded current state, source cursor, block size/count/offset, instance identity and diagnostic operation counts
- `Dispose()`: source Release's Clear before return to the real cache

The identity is diagnostic, not a readiness token and cannot be supplied to construct or admit another instance. Four cached objects are not four snapshots. Acquisition returns a cached body without reconstructing, clearing or resetting it. CLR lease wrappers are NEW generation-checked borrows; the underlying KIniFile object is reused. A returned lease never revives when the body is acquired again. No public API exposes that body directly. GetString results remain independent defensive copies and legitimately outlive Clear/Release.

The old public KIniFile(byte[]) path stays unchanged. Its storage does not silently acquire new cleanup semantics. Only the new private resource construction path owns an arena. Future General/Specified composition must deliberately accept the new reader interface; neither module is changed here.

Callers must serialize pool operations and exclusive use of a leased body. This is an explicit managed usage precondition, not recovery of native process synchronization. The actual cell operation is `Interlocked.Exchange`; deterministic tests exercise races between the original peek and exchange. There is no claim that the HashSet/lease bookkeeping is a general concurrent object pool.

## Source contract and actual parsed representation

KIniFile vtable1c265c0/AP1c265d0 binds slot+8=f5703c, +10=f59222 and +100=f56d7c. The fresh native instance request is0xa8; this is not asserted as a CLR sizeof.

`f56c32` installs base/derived symbolic vptr identities, constructs the arena, zeros the56-byte section-head region and initializes cursor+40. The compact managed body represents the accessed fields; it does not invent native pointers or materialize unneeded native padding. Constructor bytes at+44..+47 are not proved written. Symbolic vptr state is never callable.

`f56db8` begins with Clear, then obtains the file length and allocates length+4. This API starts from supplied plain bytes, so native file vptr calls, short-read and file-open results are not fabricated. NEW input validation excludes embedded NUL and files larger than the already established8MiB plain-byte bound before entering this source subset. An exclusion is not a returned native load failure.

The actual working buffer is copied into owned arena backing. `f57056` scans to CR/LF or length, writes NUL, then re-reads that overwritten delimiter. The apparent CRLF branch is therefore not taken in this source body; the next LF becomes an empty line. The final unterminated line is processed, and its cursor ends at length+1. Extra buffer bytes remain unproved unless actually written.

`f57192` resets cursor at parse entry, preserves the `[MAIN]` default, accepts only the proved leading-key characters and copies section names with63-data-byte truncation. Missing '=' on an accepted key line is explicitly rejected at the unsafe original boundary, retaining earlier parsed entries. No unrelated text encoding or trimming is introduced.

`f578d6` compares the original uint hash identities, appends actual linked nodes and performs these allocation requests in order:

- new section:56-byte node, then NUL-terminated section name
- new key:32-byte node, then NUL-terminated key and value
- existing key: nominal Free of old value, then a new value allocation and pointer replacement

Nodes have actual arena allocations and hash bytes; names/values really live in those blocks. Managed links are the typed counterpart of source pointer fields, not invented integer addresses. Unwritten node padding and unused capacity retain unknownness in a compact bit mask, separate from CLR physical zeros. Allocator tests poison incoming backing and verify that source copies leave uninitialized padding alone. The knownness bitmap uses one bit per backing byte. CLR nodes and lease objects are separate from the source byte layout.

## Arena and actual clear ordering

The arena constructor `f60cec` zeros ten slots, used/capacity/count and sets blockSize65536. `f60d7a` first raises blockSize to max(previous,request), then checks remaining space. Allocation advances the bump offset without adding alignment. `f60e20` permits at most10 blocks. New block publication precedes allocation-offset advancement. In particular, a later allocation refusal does not roll back the earlier blockSize write.

The complete `f60e12` body is proved empty. A duplicate value remains owned and physically present until bulk clear. The implementation still traverses actual section/key objects and reaches the nominal calls; its diagnostic invocation count is NEW metadata, not substituted execution.

`f572d0` saves next links and visits each key name, value and key node, then the section name and node. After that traversal it writes section head=null and calls `f60ec8`. Bulk clear performs, in index order:

1. block release `f609e3`
2. source slot=null
3. after all blocks, used=0, capacity=0, count=0

Cursor+40 and arena blockSize+5c are retained. A reused instance therefore preserves its prior cursor until a new Parse explicitly resets it, and a prior large request affects its next block allocation. Reinitializing the parser at Release would be wrong.

Block allocation/free adapters implement actual private allocation ownership, cookie and typed list links. `f60942` requests payload+32, initializes header size/cookie499602d2 and registers the node; `f609e3` checks the cookie, unlinks and frees. The NEW managed adapter holds real byte arrays, a real private tracking list and actual accounting. Release physically clears and drops those arrays. Original native free does not prove scrubbing. Retained test captures confirm the NEW clear; public leases never retain backing directly.

Native1354b00/1355000/13543c0 allocator bodies, process-global4901400 tracking initialization, f5efd3 diagnostics and C++ unwind44b828 remain explicit provider boundaries. No native library is run, and no unknown hook returns fake success. A bad-cookie branch refuses before the unresolved native diagnostic instead of pretending the original branch completed. This is outside the valid owned-allocation domain.

## Four-slot cache and full-cache destruction

`f59338` establishes mode1 and four null cells. `f59378` scans0..3; after a nonnull peek it exchanges the slot with null, continuing if another operation had taken the value. No cached-body constructor is called. With no cached body, the managed allocation adapter creates the real new body corresponding to the0xa8 request and constructor.

`f59222` first executes Clear, then `f59450` scans for a null cache cell. An exchange can return a displaced body if the peek became stale. That displaced body is carried forward to the next cell, not discarded or replaced by compare-exchange behavior.

A default-mode1 carry remaining after four slots enters deleting destructor f56d7c:

- derived symbolic vptr store
- f56cd4 calls Clear again
- f60d38 calls arena Clear again
- f592c0 installs the base symbolic identity
- managed object-resource destruction corresponding to the delete boundary

The extra Clears are executed and tested even when the first Release already emptied the arena. Pool destruction f5952c follows slot order and clears a slot after its object's deleting path. The managed instance itself is ultimately CLR-managed; destroyed backing is not kept alive as an alleged native release.

Mode0 raw-malloc/free and mode2 Release dispatch are separately identified static branches. This constructor offers only the proved mode1 profile; unsupported modes cannot be silently mapped to1.

## NEW limits, failures and lifetime

The original limits are ten arena blocks and four cache cells. Separate approved NEW limits are16MiB aggregate backing (including each32-byte header) and32 in-use instances. Smaller positive budgets are supported, with the same hard upper bounds. The32-instance limit is not a cache capacity. The16MiB accounting covers actual backing arrays plus their32-byte headers; CLR objects and knownness bitmaps are additional overhead, so this is not a peak-CLR-memory claim. Source request sizes are never silently reduced to fit a budget.

A NEW allocation/domain refusal throws `New_IniResourceRefusal`; it is not labelled native malloc-null or return0. Already executed writes, linked entries and unlinked allocations remain real and are subsequently released by the body arena. A malformed later line preserves earlier committed entries. Release never inserts the body into the cache before actual Clear.

Injected partial Clear is terminal for source operations, because restarting traversal after a freed block could be invalid natively. A later Dispose executes separately labelled NEW emergency cleanup of remaining backing and destroys that body rather than caching it as successfully cleared. Full-cache destructor failure also receives real emergency cleanup before propagation. Pool Dispose forcibly cleans still-borrowed bodies as a NEW owner-lifetime rule, invalidates their leases, and drains cached bodies. If cached destruction fails, remaining resources are still drained and the failure is reported; no source success is claimed. Normal successful clear/publication adds no required allocation.

## Verification and exact shared bridge

Only KIniFile.cs is an existing-source change: partial/interface declaration and two owned-backend dispatch sites. The new partial's fields, constructor, resource implementation and read interface reside in `Recovered_KIniResources.cs`. The immutable constructor and old getter bodies are otherwise unchanged. KIni before SHA247aa751d87165264a44c9ae6f6c70c73dd074a9e849c95b82577a694d10dbd6, KTab78ac8cde59d278f823709b9b2ca2ff6e94db40fc969d7f5012f6a4042799e1a2, ByteContract16a1ac4e7cc88f8f8a7c4aa0cd19ee96337f0bc8a2e6e4998b5bebfd1dc5b3b0 are pinned. The exact before copy and diff are delivered. Historical strict Specified/General manifests are reconstructed with the declared old KIni and KTab bytes, never rewritten to accept current edits. Current compiled regressions run separately against this actual after state.

Tests cover original package results and an independent allocation ledger, retained cursor/blockSize, every allocation return in a duplicate-key example, Clear order and partial frees, same-body reuse, cache overflow/destructor repetition, xchg displacement and acquire races, six poisoned backing patterns, stale leases, defensive results, physical cleanup, budget refusal and source10-block refusal. Static instruction mutations and compiled behavioral mutants are distinct from contract-integrity negatives. See evidence/validation.txt for exact final counts and exit codes.

Reproduction uses the official SDK environment, .NET8 default references and the already accepted serial build mode:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_ini_clear_recycle/run_checks.py --elf "$GS_ELF" --packages "$GS_PACKAGE_DIRECTORY" --loose-npcs "$GS_LOOSE_NPCS"
python -B tools/gs_ini_clear_recycle/test_compiled_mutants.py --settings "$GS_PACKAGE_DIRECTORY/settings_s.pak" --output "$PWD/runtime/mutants-fresh"
python -B tools/gs_ini_clear_recycle/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_ini_clear_recycle/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output "$PWD/runtime/snapshot-fresh"
python -B tools/gs_ini_clear_recycle/run_history.py --output "$PWD/runtime/history-fresh" --elf "$GS_ELF" --packages "$GS_PACKAGE_DIRECTORY"
```

All builds use `-m:1`. Previously unexplained bare parallel Restore failure is not claimed fixed. Full-server integration is an independent parent check. No GS/native/Lua execution or worlddb input is used. Target and earlier frozen slices remain untouched.
