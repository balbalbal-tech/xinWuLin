# Original 701/L2 queries through the existing modern Lua execution bridge

## Scope and explicit adapter

This continues the actual held KSkill object at the previous `0x6a6c8e` script-lookup stop. The new opt-in method is `NewContinueOriginal701Level2WithLua55()`. The original entry remains unchanged and still stops before any Lua execution until this method is deliberately called. No Host, preset, NPC template or live scene enables this path.

The execution engine is the project's existing bounded Lua **5.5.1** `business_lua` bridge and exact existing `LuaVm.cs`, linked into this small project. This is a NEW execution adaptation, not a recovery of the original GS script object, original Lua VM, or original global cache. There is no native bridge source change or native build in this batch.

The actual original 936-byte GBK `npc普通攻击.lua` and 7,016-byte `skillfunctions.lua` are each SHA-verified before execution. The former was fetched from fixed `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`. The connector normalized its returned text to UTF-8; re-encoding GBK reproduces both original SHA256 `d1268abb...` and Git blob `4960409a...` exactly. The checked-in base64 preserves those original bytes. The latter is reused from the existing original resource, SHA256 `1b5be8b9...`, Git blob `2df0ce37...`. Neither script body is rewritten.

Only these finite compatibility operations are provided:

- `Include` admits the exact original skillfunctions path and executes the original function chunk at the actual Include call. It cannot open a path, load another module, or reach a filesystem.
- `getn(t)` uses modern `#t` only for the source's dense 2-point and 15-factor tables.
- `floor(x)` uses `(x // 1) | 0`: modern floor division followed by exact integral conversion. All admitted 701/L2 values are finite and far within integer bounds. This preserves the required integer string serialization while remaining an explicitly NEW adapter.

The existing bridge's isolated `OnDeath` entry and `GetTask`/`Msg2Player` ABI are only a private argument/result transport. They are not wired to any player, task state, death event or gameplay action. The synthetic bridge context value 1 never denotes a native player identity. The callback accepts exactly three sequential argument reads and one result; every other operation is rejected. The VM is private, memory/instruction bounded, version checked, and disposed before returning.

## Original query and write sequence

At `0x6a6d65`, the original virtual `+0x38` calls `GetSkillLevelData` with format `sdd`, one result, and `(category string, index, level)`. The six 32-byte category names are at `0x13b4980`, ordered BASE, COST, MISSLE, DAMAGE, STATE, IMME. The outer loop is inclusive 0..5 (`0x6a6f6f`), each starts at index 1 (`0x6a6ceb`). The original numeric -1 terminator is checked at `0x6a6df4..0x6a6e1d`; string results follow `0x6a6ed6..0x6a6f5d`. The adapter preserves number-minus-one versus string rather than turning every result into text. An unexpected non-string result fails the bridge's native string argument check.

Only canonical 701/L2 is admitted: seven queries, six numeric -1 terminators, and one damage string. Each successful query is immediately consumed before the next query. The original script computes the factors; the previous Host practice vector is only a fixture expectation, never a production substitute.

`0x6a7396` category3 uses count at `+0x1d84 + level*4` and records at `+0x1dd8 + level*0x5a0 + index*0x48`. The original damage-name table (`0x13b5c60`, 38 names, stride32) assigns **damage_life index10**, written at record `+0x3c` (`0x6a748c`). Count increments at `0x6a74c4`; ten damage factors are written at `+0x14..+0x38` (`0x6a76e6`), then five probability factors at `+0..+0x10` (`0x6a7745`). The actual owned bytes receive these writes. Only the known complete 16-token finite result is admitted; malformed/other results are NEW refusals, not invented original parser results.

After all categories terminate, original postprocessing adds 32 to positive UseRange (`0x6a7015`, hence 96 becomes128). The separate level `+0xe0` field is decremented by6 if positive and clamped at0 if negative (`0x6a70af/0x6a7115`); its current source value remains0.

## New exact stop and lifetime

The method now stops **before `0x6a712e -> 0x69dbec`**, whose first guard reads the original global SkillManager. State is `UnsupportedOriginalLevelNormalization`. The original level loader has still not returned, `0x6aa828` has not set loaded=1, and `0x6c0645` has not installed a cache entry. No NPC `+0x14d8` child, F2C/F3C/F4C AI fields, command3 or combat scene is changed.

A VM or supported-domain failure sets a NEW fail-closed lifetime latch. Already performed writes remain observable and cannot be replayed; no successful original outcome is fabricated. The original source's broad diagnostic/error continuation is not claimed. Disposal and released-handle guards remain supported. The nonempty-tree path remains absent, because this query path writes arrays and does not insert into the owned tree.

## Validation

The first focused build completed on 2026-10-17 with **0 warnings and 0 errors** in 6.17 seconds; the new fixture then completed **8 actual checks**, natural exit0. Both first-attempt logs and natural exit files are retained. Production and fixture repairs: zero.

The fixture used the existing compiled Lua5.5.1 bridge (SHA256 `50a787f0c7d470028fcc31b5534c17ed3ba01ea3f11e88f96d075bd1af2eec4f`), the exact original scripts, and the actual seven source-ordered queries. It verified six numeric-minus-one results, the one 16-token damage string, count1, damage-name index10, all fifteen factor words in the held object, range96→128, the separate zero field, the new normalization stop, no loaded/cache success, replay rejection, independent owner isolation, and release. This is an isolated real-Lua/owned-object fixture; it does not validate NPC installation or a live scene.

All 26 actual source/project/resource inputs were SHA-checked before and after execution, and matched the integrator's exact merged tree. The native library was checked separately and was not rebuilt. `VALIDATION_RESULTS.json`, `PRE_BUILD_INPUTS.json` and the four first-attempt log/exit files preserve the input and result receipts. No older fixture result is reused.
