# Read-only monster AI source declarations

`python tools/monster_ai_declarations.py` builds a deterministic diagnostic projection for the retained 64 prototypes /6097 source entities /31 maps. `--entity <EntityId>` joins one source entity to its prototype declarations and reports its separate spawn Respawn flag. This is source-data preparation for future AI work, not a new gameplay policy.

The projection includes exact source `aiScriptId`, `senseRadius`, `combatRadius`, `speedWalk`, `speedRun`, `minRespawnTime`, `maxRespawnTime` and `isOutCombatRevive`, with original binary-row hash and canonical-decoded-row hash kept distinct. It reuses the existing independent All31 row validator, verifies world provenance agreement, and rejects changed prototype declarations that no longer match the registry's canonical prototype hash. NEW finite JSON/input/type checks are diagnostic safety bounds. No script is loaded or executed and no units are converted.

Example source prototype1183: aiScriptId457, senseRadius0, combatRadius12, walk0.5/run1, min/maxRespawnTime2000. These are not the current Host's detection radius, chase speed or death timer. `OutCombatRevive` is a separate prototype flag, not spawn `Respawn`; tests explicitly preserve source rows where those differ. The tool must not be used as proof that a declaration is implemented, admitted or currently effective. Its dictionaries are diagnostic inputs/outputs, not capabilities or a runtime authorization boundary.

## Compatibility and provenance

No MonsterRow member, registry.v1.json, source-support.json, legacy manifest, embedded resource, save/wire schema, attack eligibility, respawn timer, chase speed or Host startup changed. Existing source generator outputs remain untouched. The new projection is reproducible from the retained paired registry/support documents; tests verify output equality and no input mutation. Original binary decode/generator replay was NOT rerun, and no stronger source-identity guarantee is claimed than the existing paired evidence and row checks.

Source field types/order are retained in `server-business/All31MonsterRegistry/tools/schema-root/.../Data/CharPrototype.cs`; source values are in that package's `config/source-support.json`, and entity bindings in `config/registry.v1.json`. Published `projection-final.json` is the final audit artifact, not a runtime configuration. `projection.json` preserves the earlier output before world/registry diagnostic provenance was added.

## Duplicate review and checks

The 314-head published snapshot excludes the two quarantined branches. In selected tools/component/server/Online/GS-audit .py/.cs paths, 3535 unique blobs were examined for both aiScriptId and senseRadius. Two matches are original CharPrototype schemas; the third is the existing four-candidate GS↔Unity2006–2009 cross-build identity audit, which explicitly proves no identity join. None is this all31 declaration/entity projection. No isolated branch input was read or copied.

Final 12717 checks pass: all 64 prototypes retain all seven values and types, every 6097 entity retains distinct spawn/OutCombatRevive flags, known 1183 values match, unknown entity and swapped prototype/world evidence reject, and repeated projection is identical without input mutation. Tests and generation run under the unchanged shared lock plus 120s/1024MiB group/768MiB process guard. Final test exit 0 in 1.76s, peak 56688 KiB; generation exit 0 in 0.5s, peak 44516 KiB. No guard triggered. No Host, VM, Client or live combat test was run. Disk remained 2.5 GiB free and new artifacts are well below 1 MiB.
