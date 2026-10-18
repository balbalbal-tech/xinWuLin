# Selected practice-creature information

The mobile combat selection previously maintained the original ground marker, while the HUD had no live name/HP panel for that selected creature. Remote players already have their own SecondHeadForm consumer and are unchanged.

This is explicitly NEW finite-profile UI. It reuses the retained `$myBossSlider` bar, `$BossNamelab` and `$boxmpLbl` from MainWindow for the selected practice creature. The original jian2Code `UpdataWorldBossINFO` only opens this bar for its special/Boss predicates; this batch does not claim that original eligibility or an all-creature consumer has been restored. The original fixed source bar width is 738. Placement and separating name from health text are NEW desktop layout.

The current mobile combat selection's existing owner, scope, exact entry, creation and death identities are rechecked before reading `scope.Project`. Name, Health64 and MaximumHealth64 are used without a fallback; missing name/health, death, known zero HP and invalid ranges hide the whole information bar. No level, prediction, template HP or inferred percentage is shown. A ratio is produced only from both known valid values. The current clear-selection path also hides the panel; a same-UID replacement is not auto-selected.

The active mobile HUD uses the separate UGUI MainWindow (117 nodes) and does not contain the legacy Boss bar. The implementation therefore owns an independent exclusive-texture LegacyMainWindow view, retains only the Boss bar and fences that view to the current mobile HUD identity. It does not borrow or alter another Boss UI instance. This is limited to the current mobile combat profile and does not affect remote-player heads or remote skill target lifecycles. Existing selection behavior, Host state and damage are unchanged.

## Resources and validation

SOURCE_PINS.json records the exact existing retained JSON blob and official resource inventory. The atlas and font are already present in the repository; their absence in the partial cloud checkout is not a repository resource gap. No asset is generated or replaced.

Local validation completed on 2026-10-17 against the full integrated tree, including the previously validated writer fixture and its documentation. All 908 source/project inputs and the revised eight-file candidate matched their locked SHA-256 values before and after execution. The pure model build completed with 0 warnings and 0 errors; all 8 checks exited naturally with code 0. The full Godot C# client build completed with 0 warnings and 0 errors in 00:01:38.50. No production or fixture source was changed after the revised candidate lock. Logs and exit markers are recorded in the validation receipt.

The restored original LegacyMainWindow.json (Git blob 8cc2d99dd50e79697ba3edfe5b61e04d352442ce; SHA-256 84260ca91b007bc887bc74826312a805f388d5913a2a359b8ddcb25371bf4fc2) was checked read-only against all five source widget IDs/names. This is a static source check. Resource loading, rendered layout, actual clicks and live lifecycle packet acceptance were not exercised by this batch. The pure selection-current argument comes from the existing live identity gate. Visual acceptance remains open. No GS reverse engineering is involved. Git and Library external transfer remain paused.

## Pre-build correction

Static review of the exact active MainWindow.json blob proved that it is the UGUI form without these three widgets. The initial uncompiled candidate would not display its borrowed bar. Before any SDK run, only the independent-view UI wiring and its documentation/pins were revised; the old candidate remains as diagnostic history.
