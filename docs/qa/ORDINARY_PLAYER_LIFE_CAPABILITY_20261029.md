# Ordinary life: durable level-capability gate

One production-line change: `CheckLevelWorld` rejects durable `PlayerLife.Hp == 0` before trusting the caller's `Alive` flag. Both preparation and confirmation share this gate. Field/Generic null-life profiles keep their existing semantics. No save migration, extra writer, or new launcher.

**Actual Store 13/13 PASS, 8.421 seconds; both builds 0 warnings/errors.** All owned process groups ended, locks released, cleanup errors empty. The test:

- Earns 70 through actual source Quest1201 model Accept/Talk/Submit commits, not an XP grant or edited save.
- Commits four real ordinary attacks and a monster death; prepares a legitimate level capability with sufficient balance.
- Applies lethal player damage; proves the old capability retires and a new preparation with stale caller `Alive=true` is rejected without changing the root.
- Reads the same journal/checkpoint after damage; ticks an actual monster respawn while the player remains dead.
- Commits a real new map entry, revives once, then spends the legitimate 10 XP using a new capability; cold reopen retains 70 earned / 10 spent and life 2 / health revision 3 / HP100.

Read-only postreview rehashed 143 runtime files, 38 inputs and the complete 18-commit root/map chain. Actual Store DLL SHA-256: `2fb2951bb520a77005a1ffabe636c216e0aa7e64e10ef16c4c936236e029d50a`.

The first fixture compile failed CS8604 after a throwing non-null Check. Only `cap!` was added at that already-guarded call; the product and all 13 assertions were unchanged. That failure remains preserved.

This is controlled-geometry Store evidence, not native navigation, Host packet/cap retirement, client UI, original GS HP formula, or source dialogue-page ACK evidence. Real counterattack/Main acceptance remains separate. The 100 HP rule is still explicitly NEW.

Developer reproduction: run `tests/OrdinaryPlayerLifeCapabilitySmoke/OrdinaryPlayerLifeCapabilitySmoke.csproj` with absolute repository-root and fresh private-output-directory arguments. Expected ordered labels are in `ordered-checks.json`, then `ORDINARY_LIFE_CAPABILITY_CHECKS=13`. Never use a player save. The C# source is byte-identical to the actual run; the relative ProjectReference packaging has not separately been rebuilt. Normal game entry remains the two existing BAT files.
