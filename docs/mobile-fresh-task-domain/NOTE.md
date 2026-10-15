# NEW fresh-role task initialization policy v1

Only future successful `BusinessStore.CreateAdventurePlayer` transactions persist `TaskInitializationVersion: 1`. This explicitly represents the original task constructor `7e6104 -> 7e6154` clearing all 65,536 I32 task slots, followed by the actual explicit creation task values. The compact representation stores overrides rather than 65,536 JSON entries. The marker is an additional NEW creation policy, not a claim that the complete native save loader or mission post-processing executed.

Every live read still validates the exact authenticated owner, selected character, character generation, Player lifetime, runtime and connection lease. Only then may an absent key return zero under version 1. An explicit stored value always wins. The marker is save-data semantics, not a security credential. Only version 1 is supported. Missing/null or unknown versions fail schema validation; this batch provides no old-save compatibility or migration. No existing files are deleted or rewritten automatically.

The marker is assigned solely to the new private proposal before the existing durable write. Failed creation cannot publish that new Player or marker. Original legacy creation profile hashes remain unchanged; the separately persisted task version records the added semantics.

No PreChecker, native load, mission setter, save-queue consumer, or self sender is enabled. Readiness still reports the remaining actual unbound providers. This policy does not convert an arbitrary missing native provider into success.

Scope update: the user explicitly removed old-save compatibility from this task. The final validation therefore requires version 1; the earlier compatibility checks are superseded diagnostic history.

An existing role without version 1 fails with `adventure_task_initialization_unsupported_new_save_required`. Use a new test save directory and create a new role; existing files are not removed. This restriction applies only to the ordinary Adventure role task domain.

Validation: final Debug build 0 warnings/errors; 26 real TCP fresh-creation, persisted-version, current-value, identity and retirement checks passed. Final driver 22600 exited naturally. Build dependencies include the completed owned-pool five production sources; those dependencies are not republished here.
