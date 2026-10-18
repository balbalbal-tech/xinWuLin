# Tumo original configuration reader

Reads the exact original GS2359 / 2363 / 2362 L1 scripts and existing skillfunctions.lua in a private, bounded modern Lua5.5 VM. This is a NEW execution adapter for original data. No legacy application or engine binary is executed.

The existing bridge's OnDeath ABI name is only a query transport here. It provides three fixed scalar arguments and one bounded result; all other host operations are denied. The adapter observes each original category's -1 terminator and returns immutable raw records. It does not run damage, sub-skill selection, state effects, movement, RNG, persistence or a cast. Root MP cost is read as1; an absent child cost stays null rather than assumed0.

The original GS values are root A..E400, sub A..E500, MP1, sub probability30/factor20, and state persist8/template6. The source mobile1038 Lua is a different version with A..E1611/2014; none of those presentation-era damage constants enters this reader. The helper's missing-factor defaults come from its original GetSkillLevelData function, not copied C# arithmetic.

The three GB18030 byte streams come from the already recovered script.zip and each Git blob OID equals the fixed gs5988037 official source identity. The connector separately returns UTF8-transcoded text; that transport is not mislabelled as original GB18030 bytes. Exact source/size hashes remain intentional **server-rule** provenance. No client appearance hash gate is added.

The reader is not wired to mobile or legacy CombatTest. The proposed later default-off/fresh demo will require a real戒刀 instance and MP1 prepare/commit, and will show the original1038 action without damage. Those are outside this source batch.

## Validation

First focused validation completed on 2026-10-18 in the isolated integration input root. Actual MSBuild evaluation contains 3 Compile items (the fixture, real production reader, existing LuaVm) and 4 exact original Lua data items, plus its project. These 8 input bytes and the existing native bridge were checked before and after execution. The first build exited naturally with 0 warnings and 0 errors (2.37s); the first run exited naturally with all 8 bounded checks passing. No source or fixture correction was needed.

The checks cover all three raw configurations, source/level rejection, missing cost, exact server-rule identity, private-VM isolation and immutable results/input bytes. Build/run logs, natural exit files, actual evaluation and input hashes are retained in the local validation receipt. No Host/TCP/Godot, damage/state execution or GUI result is claimed.
