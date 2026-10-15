# Fixed kuafu/NVN construction dependencies

Fixed GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Sixteen complete originals (139797 bytes) are pinned in KUAFU_NVN_SOURCE_PINS.json. The three user-provided files consumed here match their original Git blob byte-for-byte. Additional dependencies were accepted only after original Git-object equality. Resources retain the original mixed encodings; the adapter uses Latin1 solely as a reversible byte view.

VerifiedKuafuNvnEntries is a finite exact-path catalog. It checks original length and SHA256 before applying counted source adaptations. It never strips Include/Import, synthesizes gameplay APIs or runs callbacks. Real common dependencies, tong-feast sources, sdb, date, floyd and MkTime remain required from their actual providers. The head/battle_head Include cycle relies on the existing original insert-before-execute visited-set behavior.

Fourteen Lua4 table-for occurrences become pairs loops. Two further compatibility cases were found by actual Lua5.5 parsing:

1. NVN head contains a line beginning `--[[CREATE TABLE`; the original later commented line ends with `]]);`. The GS lexer FDE F9EE19..F9F768, at F9EF46..F9EFC2, consumes a double-minus comment until LF/EOF without recognizing a long-comment opener. Changing the one opener to `-- [[CREATE TABLE` retains these lines as original single-line comments in Lua5, rather than accidentally exposing the trailing `);`.
2. DayMatch mutates numeric-for index i in the loop body. Lua5.5 rejects this as const. GS VM FDE F9356A..F94DA6, F94A86..F94ADD, checks and increments the same loop-index numeric slot by its step. The one complete pinned loop is transformed into a scoped while loop with limit evaluated once; the original body, i=i-1, and final increment by2 remain. Creating a fresh shadow variable per iteration would incorrectly lose this mutation. Official Lua4 source provides corroborating FORLOOP semantics: https://www.lua.org/source/4.0/lvm.c.html . The actual GS disassembly is retained in evidence/.

The preliminary parser check accepted all 16 derived chunks. Parsing executes no chunk, Include, top-level API or handler. This is not the aggregate target-construction test; that is owned by the external-target fixture and must pass before publication.

The recovered NVN head executes MkTime(2016,11,14,0,0,0) at construction. Battle head constructs its actual inherited mission object. These must use existing real providers. Runtime logout and needSync/task-change/PC0x50 remain outside this construction-only leaf.

# Real construction date formats

The original GS Lua date implementation F98AD8..F98BCE calls time at F98B3F, localtime at F98B4E, then strftime at F98B8C. The complete function disassembly is retained under evidence/. Original logout dependencies actually execute mission_award_add_rate_cfg.lua:88 date("%Y%m%d") and floyd.lua:43 date("%S") during target construction. The latter supplies its real math.randomseed seed, not a replacement constant.

The finite loader now accepts these two formats and %w in addition to the existing %y%m%d. Each callback samples the existing TimeProvider once, converts through the existing TimeZoneInfo (default Local), and returns full local yyyyMMdd plus second and weekday from that same instant. Native formats %Y as eight digits, %y as the low six digits including leading zeroes, %S as two digits, and %w as one digit (Sunday zero). No 2000-century guess or UTC reinterpretation is used. Other formats remain rejected; runtime date calls are not thereby enabled.

## Native compatibility

The private callback now includes an output second and weekday and its date output is full yyyyMMdd. This is a semantic and signature ABI change. Both managed import and the sole native constructor export are renamed module_loader_create_local_ymd. Old/new mixed pairs fail symbol resolution, rather than invoking an incompatible callback. Managed construction diagnoses module_loader_native_local_ymd_required and explicitly requires rebuilding matching sources.

Fixed main a934c540 Windows build_native_windows.py (blob4fbbee81a2a28a31f34b33e03b468f53c6b73f2e) already compiles module_loader_lua.c with --with-module-loader and invokes probe_native.py --kind module-loader. The official probe (blob80cb31922f885c2887f9fd7049fd0beb99e4535d) dynamically enumerates current managed fixed_module_lua imports and resolves every symbol. It therefore rejects old DLLs with this managed source without an additional probe list edit. Windows must rebuild fixed_module_lua.dll using that option and deploy matching managed/native files together. No Windows build has been run here.

WINDOWS_PROBE_CHECK.json records actual official probe symbol extraction plus rejection of an existing old Linux native library. The aggregate fixture owns the real cross-century, timezone, seconds and target-construction execution tests. Intermediate failed construction runs remain recorded there. No logout function, Player task write, PC0x50 or gameplay handler is invoked by this change.

The config file ends in activityResetAddRate(); its %w call is conditionally construction-reachable when the supplied local date is 20150709 through 20150721. Merely observing that this call is lexically inside a function is insufficient. This branch is supported through the same sampled DateTimeOffset.DayOfWeek and must be tested with an actual historical clock, preserving its real config writes.

## Evidence and validation scope

The fixed original GS ELF SHA256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The small VM/lexer files in evidence are explicitly labelled excerpts; date is a complete function. The user-original receipt verifies all five requested inputs, including the two tong-feast files consumed by the sibling verified reader. Original source bytes are shipped in production data, not replaced with the textual evidence.

The aggregate owner supplies the final test receipt. Driver13230 completed naturally with 9 checks and captured the actual full playerlogout handle_event through Prepare. Final driver92736 completed naturally with exit0, Debug 0 warnings/0 errors and 11 checks: both current-clock and 2015-07-12 complete root Prepare passed, including Sunday-zero and seconds-07 formatting. Construction is distinct from callback execution: the captured logout handler is never invoked, no positive Player task effects run, and needSync/task-change/PC0x50 remain unresolved.
