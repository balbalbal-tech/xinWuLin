# Wanted item reward: finite original API and inventory evidence

## Result for integration

The missing fifth AddItem argument is now resolved by original native bytes: its default is **1**. The five wanted rewards all reach the same normalized native parameter shape `(G,D,P,1,1,0,0,0,0,0,0,0,0,0,0)`, while their observable Lua call arities remain 13/13/13/4/4. An explicit nil fifth argument would instead convert to 0; omission and explicit nil are not generally interchangeable.

All five ordinary item records are now recovered and byte-verified. Each has original **weight 0** and **maximum stack quantity 9999**. The source's requirement for 100 spare weight remains in force even though these items weigh zero. GetFreeItemRoom counts actual nonpositive inventory-grid cells; stack count is not its definition.

The native return pair is now bounded more precisely. The Lua entry always pushes `(nativeReturn, lastIndexOut)`. The player wrapper can produce 0, 1 or 2, and **2 is not proof of delivery**: a count-one call whose item-allocation primitive returns zero can reach `(2,0)`. A positive index is also not proof of current inventory ownership because the wrapper retains an index across cleanup or callback boundaries. Preserve the pair as evidence; do not use it as a made-up transaction-success predicate.

This closes the data and argument gaps sufficiently to implement an actual, explicitly new host-owned inventory path for these five IDs. It does not establish the complete native item engine, placement/merge behavior, delivery, persistence, or whole wanted turn-in success. The concrete next implementation and stopping points are below.

No GS executable was run. No production files, builds, GitHub state, NPC configuration/parser, legacy VM internals, or world database authority were changed or used. All new output is in this directory.

## Inputs and reproducibility

- Original source commit: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`
- Original unpacked ELF: 26,589,960 bytes; SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Registered table authority: `balbalbal-tech/xinWuLin@bab31f21e19f84fff887ca24a2725df02c8ebb85`, `docs/gs-static-recovery/evidence/script-table-catalog.json`, Git blob `8b11be4ffcc6bd0dcb840a3060335209301ba6ff`
- `registered-api-selection.json` retains only the five relevant registrations. Their raw pointer pairs and name strings were independently compared against the ELF.
- `evidence-manifest.json` records the original source hashes and finite native address ranges. `capture_evidence.py` regenerates extracts and checks identities without loading or executing GS code.
- `reward-item-records.json` contains every raw field in the five source rows, exact line/byte offsets, line hashes, draw intervals, Lua arguments including nil entries, and normalized native arguments.

The three newly used originals are:

| Source | Bytes | Git blob |
|---|---:|---|
| `settings/item/other.txt` | 1917130 | `9e3571b29c42198aedd71b76e5984ca1b6be45d5` |
| `settings/item/usable.txt` | 115583 | `55597aab9f4d748a925bdc056cccb6c22c6d3dcb` |
| `script/lib/globalcallback.lua` | 231 | `89a030c78b4b361efeb0ea27e13fc0a2b40ace10` |

The generic GitHub contents read supplied other.txt as decoded text after the file-specific tool returned an empty body for this large file. Re-encoding **GB18030**, preserving CRLF, reconstructs its exact original Git blob and byte count. GBK alone cannot encode a private-use character elsewhere in the file. This is verified reconstruction, not treating a changed text encoding as original bytes. usable.txt and globalcallback.lua reconstructed through GBK and matched their respective blobs. Full originals are retained under `originals/`; source URLs are in the manifest.

## Exact source call and native argument contract

The existing source proof is retained: `tAllAward[17]` directly selects a literal row, Clause2/Clause3 calls gf_AddItemEx, all five names are supplied, and the YouXiaLing identity branch is false. Therefore this path does not call GetItemName. No constructor defaulting was added. The following calls are distinct at the Lua boundary:

| Draw | Name | GDP | Lua call |
|---|---|---|---|
| 1–4400 | 陨铁 | 2,2,8 | 13 arguments: GDP,1,1, then eight nils |
| 4401–8400 | 陨铁碎片 | 2,2,7 | same 13-argument shape |
| 8401–9400 | 九转回魂丹 | 1,0,32 | same 13-argument shape |
| 9401–9500 | 陨铁精石 | 2,1,1009 | 4 arguments: GDP,1 |
| 9501–10000 | 杀手令 | 2,1,195 | same 4-argument shape |

`g_ItemScriptFuncs` has VA `0x1e96da0`, 16-byte entries. Entry 39 at `0x1e97010` contains name pointer `0x145c06a` (AddItem) and function pointer **0x999968**. The other relevant functions are GetFreeItemRoom `0x99a6b6`, GetCurItemWeight `0x99a73a`, GetMaxItemWeight `0x99a7be`, and registered-but-unused-here GetItemName `0x99a2a8`.

AddItem's complete 853-byte entry ends at `0x999cbd`:

1. `0x9999de` obtains the argument count. Counts 4 through 15 follow the ordinary path. Lower counts log and return initialized zero outputs; larger counts log and clamp the conversion loop to 15. The wanted calls are both accepted without this diagnostic.
2. `0x999a25–0x999a45` zeroes 15 integer slots, then sets slot 5 to 1.
3. `0x999a4e–0x999a85` processes only the actual supplied argument count. Each call uses numeric getter **0xf8569a**, then `cvttsd2si`. This is the same getter already established in the supplied SetTask nil proof; this audit relies on that prior nil→numeric-zero premise and does not reopen VM internals. Consequently omitted slot5 retains 1, supplied slot5=1 retains 1, supplied nil slots6–13 become 0, and unsupplied slots14–15 retain 0.
4. `0x999a87–0x999b33` initializes a 0x44-byte native descriptor. In byte offsets, arguments map to `1→0x00, 2→0x04, 3→0x08, 4→0x0c, 5→0x10, 6→0x20, 7→0x14, 8→0x24, 9→0x18, 10→0x28, 11→0x1c, 12→0x2c, 13→0x30, 14→0x34, 15→0x38`; offsets0x3c/0x40 stay zero. Only GDP/count/status are nonzero for these calls.
5. `0x999b33–0x999c16` constructs the logging context from CALL_SCRIPT_NAME and CALL_FUNCTION_NAME, falling back to NoScript/NoFunc. These are not caller reward arguments.
6. `0x999c20–0x999c7e` resolves the current player, requiring index 1..1799 and a non-null player object, and calls **0x4ead6e** with descriptor, context and index-out pointer. Missing player context skips this call and leaves `(0,0)`.
7. `0x999c84–0x999cbc` pushes the player wrapper's integer return and integer index-out, then returns **2 Lua values**. The entry does not turn them into a boolean, throw because the return is zero, or suppress index-out on failure.

## Finite player-wrapper output and side-effect boundary

The complete directly called wrapper is `0x4ead6e–0x4ebae8` (3450 bytes). Downstream item engine callees remain opaque except for tiny count/flag helpers and the direct template-key prefix needed here.

- It initially zeroes last-index, count/progress locals and a local ground-drop-permission byte. Missing descriptor/context, unresolved player actor, or count<=0 reaches return0 with index-out equal to the current last-index (initially0).
- Descriptor offset0x10 is split by unsigned divide/modulo100 at `0x4eaec5–0x4eaf10`; value1 gives high part0 and low part1. `0x4eb31f–0x4eb33d` therefore sets flag mask1. The inspected setter at0x74cee6 sets/clears the requested mask in item+0x624. Its semantic name is not established here; do not label it “bound” from guesswork. Later flag/config writes remain part of the native wrapper, not a generic caller-supplied rarity model.
- `0x4eaf2b–0x4eaf74` calls template construction0x77aea6 with GDP and descriptor0x38=0. Its direct prefix uses the exact GDP key through0x78c5c2. The special remapping for GDP(2,14,*) or (1,6,*) does not apply to any wanted reward. A default-template fallback exists when its map lookup does not find a key; this audit does not make that fallback an acceptable host default.
- Count=1 bypasses the multi-count room/weight block at `0x4eb382`. Batch-size local stays1. The helper at0x4a2a40 selects the maximum of two integers, and `0x4eb4d5` advances progress by1 **before** the item-allocation call at0x4eb522.
- The allocation primitive is0x7788f8. Its result is placed in a temporary index; if nonzero, `0x4eb537` copies it to last-index and0x4f3e80 resolves its object.
- If allocation returns0, or subsequent object resolution yields null, the wrapper follows internal code3 to the loop check. For this count-one call, progress already equals requested count, so it writes last-index and returns **2** at0x4ebaa3–0x4ebab4. In the zero-allocation case last-index remains0: the conditional output is `(2,0)`. This is a branch proof, not a claim that allocation fails for a particular valid live record.
- With a resolved item, the wrapper invokes native placement0x762d5e first with destination-code2 (`0x4eb71a`), and if its return<=0 tries code0 (`0x4eb758`). A positive return follows the corresponding callback/notification suffix, and for count-one returns **1,last-index** at0x4ebab6–0x4ebac7. Destination labels, merge semantics, slot selection, downstream exceptions and durable ownership are not established merely by these numeric codes.
- If both placement calls return<=0, the local ground-drop-permission byte is still0 in this wrapper. The code calls cleanup0x779e18 then returns **0,last-index**. It does **not** clear last-index before returning. Do not interpret this stale output as an owned inventory item. The other ground-drop branch exists in the body but is not enabled by this initialized local on the inspected path; no wanted ground-drop feature should be inferred.
- Positive-placement suffixes call AddItemCallBack with last-index and player index before the return. The exact source function in `script/lib/globalcallback.lua` lines3–5 has an empty body: its VET_OnValueableItemAdd call is commented. The file's line1 Include of `valueablelog.lua` was not executed or recursively proven. Thus the bounded callback body contributes no authored effects; full file-load behavior and native dispatch-error policy remain unknown.
- The wrapper invokes native runtime logging and notification functions along the path. Their internals, packets, script-dispatch error handling, rollback, and persistence are outside this finite proof. “Returned1” is an API result, not evidence that all external observers or durable storage accepted an item.

After AddItem returns normally, gf_AddItemEx returns its pair unchanged. None of its result logging/message bodies are active. Clause3 then performs the real `SetTask(tonumber(nil),0)` call even for return0 or2; there is no native-return success guard in the source. Only actual host error/termination stops that continuation.

## Minimal original ordinary records

Only two item files are required for the five names/GDP/weight/stack definitions:

| GDP | Original name | File:line | Weight | Price | Stack maximum |
|---|---|---|---:|---:|---:|
| 2,2,8 | 陨铁 | other.txt:2432 | 0 | 0 | 9999 |
| 2,2,7 | 陨铁碎片 | other.txt:2431 | 0 | 0 | 9999 |
| 1,0,32 | 九转回魂丹 | usable.txt:84 | 0 | 100 | 9999 |
| 2,1,1009 | 陨铁精石 | other.txt:656 | 0 | 0 | 9999 |
| 2,1,195 | 杀手令 | other.txt:203 | 0 | 1 | 9999 |

Every GDP match is unique in its respective complete verified file. Columns1..7 are name, genre, detail, particular, weight, price and maximum stack quantity. The raw row and all later fields are retained rather than inventing interpretations for blanks. No native item-use action is enabled by this metadata extraction.

The native loader actually references these source files:0x78a0c2/0x78a0cc passes `\\settings\\item\\usable.txt` to0x78a288, and0x78a0d5/0x78a0df does the same for `other.txt`. Its bounded column prefix reads column1 into a 32-byte name area, columns2/3 as the low bytes of GDP and column4 as its low16bits, column5 into template+0xac, column6 into+0xa8 and column7 into+0xb0. The later general loader is not reconstructed here; parse-failure and cross-file duplicate override semantics remain outside scope. The native GetItemName body is unnecessary on the selected source path.

`stone.txt` was checked as a candidate and contains none of these GDPs; its name does not make it the authority for 陨铁. `other1.txt`, client/world database values and generic item defaults are not inputs to this result.

## Inventory queries needed by the real turn-in path

The three registered query wrappers all resolve the same current player domain. They return a single numeric zero if the actor cannot be resolved; a new authenticated host should reject invalid ownership during admission, rather than hiding missing host state behind that fallback.

- GetFreeItemRoom routes player+0x428 to0x744c7c. A null grid pointer returns0. Otherwise it walks exactly `(grid+0x0c)*(grid+0x10)` 32-bit cells and counts cells whose signed value<=0. This does not inspect item stack caps, deduce free room from the number of distinct GDPs, or establish each template's cell footprint.
- GetCurItemWeight routes player+0x3a8 to0x4d4972, which returns its signed32-bit field+0x14, i.e. player+0x3bc. This is a maintained inventory total; reconstructing it from incomplete item records would be a new unsupported default.
- GetMaxItemWeight resolves the player's actor index from player+0x178, then calls0x4d483a on actor+0x1c0 with attribute number0x17. The strength/level/attribute formula and live maximum are not supplied by the five item rows.

The source calls room first, then maximum weight, then current weight. A room result<1 short-circuits both weight calls. Remaining weight99 fails and100 passes; the threshold is independent of the selected record's zero weight. There is no valid “one item weighs100” approximation.

## Concrete finite implementation to build next

The useful deliverable is an effectful host path, not another reward projection. A finite next slice is possible now, with the following explicit boundary:

1. Add a host-owned inventory state and whitelist importer for these exact five records. Keep real instance IDs, quantities, actual occupied cells, source GDP/name/weight/stack cap, and a known inventory total/capacity. Preserve raw unsupported metadata. Reject unknown templates and absent/corrupt inventory state; never map a missing original row to a fabricated default. Grid dimensions, instance allocation, and storage schema are **new-host design choices**, not recovered original defaults.
2. Wire the real wanted Task_Finish/ClauseRandom path to an ordered host dispatcher. Execute the original draw once at its actual source position. Preserve the Lua call vector/arity in the receipt, then apply the proven native normalization at AddItem. Keep the current officer/session/quest ownership checks and generation/quest-instance identity.
3. The C# inventory method must mutate actual player inventory and return an actual method outcome/index, with a read-back assertion for the created/updated record. Native merge/placement fidelity is not established, so the first supported host path should be explicitly scoped to a valid free-cell placement using the new host's documented inventory rules. Do not advertise original-native stack-merging or failure equivalence. Either implement those new rules and mark them as such, or stop at the unsupported native placement boundary. A constant return1 or a fake item record is not an implementation.
4. Query room/max/current from this real host state at each source call. No eager future reads or draw consumption across Earn, reputation, or item errors. Retain the source's room/weight early-return behavior and the fact that Task_Finish ignores KillerAward's ordinary return0.
5. Feed the actual method result back using the same two-number API shape, without treating that shape as proof of full native failure equivalence or as a transaction-success test. Continue to the proven task0 write and its ordered mission/event/client notification boundary only if AddItem's host call returns normally. Supply real old task0 state, loaded AccessCode0, and actual mission context. The existing `wanted-task-write-boundary/REPORT.md` closes nil→task0 storage; omitting this call or assuming absent task0=0 remains incorrect.
6. Persist each accepted operation's stable identity, selected draw, observed effect prefix, item result/index and completion/stop state with the actual changed state. A duplicate replays that receipt; it does not repeat Earn, draw or item creation. An uncertain save/result is an explicit unfinished outcome. The receipt and persistence policy are new host behavior; do not claim recovered GS crash semantics.
7. Integrate the inventory display/receipt into the actual turn-in route, then demonstrate one successful whitelisted reward under real state. After task0 notifications return, continue the original name formatting and the quest lane's exact reset/daily/points/item-delete suffix. Do not label the entire turn-in done while any of those actual handlers is still a test stub or unsupported API.

If real grid/capacity/max-weight/task0/mission state is not yet available, the immediate safe stopgap is a capability error at operation admission with no accepted turn-in, explaining the missing state internally. Once an operation is accepted and executing, stop only at the actual failing/unsupported host call and retain its prior effects. Admission is a new host capability check, not a substituted source branch.

Required verification for that implementation: both arities normalize correctly; omission5→1 differs from explicit nil5→0; all five source records/hash identities match; room0 avoids weight reads; 99/100 boundaries hold despite zero-weight records; exact draw endpoints select the five rows; item creation is observed in real inventory with a stable index and quantity; native raw-return0/2 does not suppress the task0 call; errors retain only the effect prefix reached; duplicate/reload/save-failure cannot issue a second reward; task0 callbacks preserve real old value and unchanged-value notifications; downstream quest completion is asserted only after the actual suffix.

## Remaining precise unknowns and stopping condition

- Full original inventory allocation/placement/merge algorithms and the native meaning of all status/attribute bits
- Actual runtime grid dimensions/occupied cells/current weight/max-weight attribute state for a given player
- Original item-engine attribute generation, callback Include graph, native callback/log/notification error handling, and wire delivery
- Full template-loader malformed-data handling, later cross-file overrides, and runtime source deployment state
- Original storage/crash/replay semantics; durable new-host integration is still required
- Complete Task_Finish integration, task0 notification implementation, and the later quest reset/daily/point/delete handlers

These are named integration boundaries, not reasons to reverse the entire item or combat engine. This audit stops after the registered API, exact argument normalization/outputs, query accessors, minimal record proof and feasible new-host plan. It does not authorize or claim production implementation.
