# Definition witness recovery

Only three byte-exact original GS inputs from public 2dfd68d3f3bca035baff9d801ee1ea66f6d53f3a are restored here: raw/maps__map_list.ini, raw/maps__worldset_1.ini and raw/servercfg.ini (48712 bytes total). Current SourceRuntimeMapBindings.Load consumes these plus effective-map-catalog.json; that derived input belongs to the separate default-input recovery. This slice does not supply a Host, runtime activation, raw regions or world projection.

The current production definition compiler and models were compiled unchanged. The old SourceMapDefinitions test compiled but failed its historical reject-any-byte-change assertion. Its failure remains saved; the old 5231/46 pass is not claimed. Commit 9acaf9cb6 intentionally accepts valid input variants while recording observed witnesses and preserving identities for the published full model semantics.

The explicitly separate CurrentContract test passes 22 checks including 9 structural rejections. It checks original 693 maps, 255 stems, 318 selections, the real current binding identity, permitted whitespace/BOM with observed hash changes, a valid semantic change with a different identity, empty/budget/duplicate/missing-map/cross-source rejection, and immutable result snapshots. No production configuration or pins were changed to make tests pass.

The original raw witness set reproduces the current binding plan identity f2495470ad8562181f91a73e151835ddf6d5c55a4e37509405dc586b4d5768e0. The changed semantic fixture intentionally does not match that identity and is not activated. Host startup and migration execution have not been tested by this isolated component run.
