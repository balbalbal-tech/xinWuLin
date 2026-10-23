# Explicit missing-NpcSorts reader identity tests

This is a pure C# source/configuration test, using the existing `Jianxia2.BusinessHost.Tests` friend assembly and actual reader, planner admission guard, preparation, normal Load, and Revalidate APIs. It never opens a listener/save, executes the original GS binary, allocates native entities, or starts a game.

## Inputs and execution

Provide five absolute arguments, in order:

1. The pinned 624-map `SourcePopulationAuditInput` spec used by the preceding source-reader audit. It must reference the original authenticated package, four exact loose base files and the immutable source population manifest. This test deliberately requires no map overlays in that particular fixture.
2. The real generated GS100 `launch.json` with complete expected pins.
3. The original GS100 preparation envelope with derived plan pins omitted.
4. The real GS100 mobile-map navigation file.
5. A new cloud output directory, which must not exist. All mutations and generated bundles stay under this new directory.

Build this project with .NET 8, using an independent checkout/build copy because some referenced projects override artifact output paths. Run the resulting `Jianxia2.BusinessHost.Tests.dll` with those five arguments. Original source files are not included here and must not be replaced by guessed fingerprints. Inputs 2 and 3 require the real visual/evidence/runtime-binding files at their configured paths; do not transplant GS100 projection or visuals to the other maps.

## Guarantees checked

- All original 624 source entries are read: 585 normal catalogs remain equivalent; 35 existing-Main/missing-NpcSorts catalogs use the explicit bounded fallback; the four other parse failures remain failures.
- Each of the 35 gets a deterministic new inventory domain only when its actual catalog consumed the fallback. Old inventory and new inventory differ. Missing, unknown, forged or dropped markers and legacy planner usage fail closed. Old population comparison still rejects marked catalogs.
- Complete GS100 preparation, normal loading and revalidation use real pins. Merely declaring the mode when the field exists preserves actual profile null and old public/fixed identities. Removing the declaration from a newly-created test config after loading is rejected by Revalidate even though the public identities would otherwise be equal.
- Unknown mode, Plan1, non-explicit source mode, and a tampered inventory pin are rejected. Null map serialization omits the new property.
- The synthetic GS100 full pipeline also rejects dropped mode, a dropped-marker inventory pin, old/cross-plan pins and legacy population comparison. All synthetic source bytes stay in the new test-output directory, not in the repository.
- Original parser tests still distinguish missing from empty/invalid/duplicate data and prove fixed-region scanning remains independent.

The 35-map tests exercise actual source reads and the real compatibility admission/identity APIs, not complete runtime planning: they do not invent the missing visual/navigation bindings. These results do not make those maps playable. Complete preparation/Load/Revalidate uses two GS100 cases: the untouched original input with the field present, plus an explicitly synthetic test copy removing only that key. The latter exercises a non-null marker through dynamic/fixed planning, generated launch, normal Load, and Revalidate; it is not evidence that original GS100 lacks the key. It retains the already-evidenced GS100 model/navigation data and does not transplant them to another map.

## Runtime opt-in

`readerCompatibilityMode` accepts only `GS-native-existing-main-missing-npcsorts-zero-v1` or null/omission. A non-null declaration requires `planVersion: 2` and `inputPinMode: explicit-source-v2`. The existing reader remains strict. Actual use of the fallback produces `source-map-reader-v2` identity with the profile and every original source file digest; unused declarations retain the exact legacy `source-map-v1` identity sequence. A full launch still requires matching expected inventory and plan pins. No supplied production configuration or the immutable 624-map data is enabled or rewritten by this patch.
