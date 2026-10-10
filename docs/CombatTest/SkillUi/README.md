# Retained skill panel and nine-slot UI checkpoint

Fresh R7 verification: **1861 headless checks PASS**, actual full Client build exit 0 with zero warnings/errors. See [acceptance](ACCEPTANCE_20261010.json), [source files](SOURCE_FILES.json), and [tested compile inputs](TESTED_COMPILE_INPUTS.json). These results use actual Godot controls with synthetic model snapshots. They do not establish real Host skill execution, rendered pixels, or the behavior of a later combined Client producer.

## Delivered UI

Three production files project the server-learned skill model into original `LegacySkillForm` and the existing `LegacyMainWindow` nine skill slots. No replacement art or second HUD atlas view is introduced. The full skill book/page-buffer models were published and independently tested earlier.

The bounded list holds 24 widgets and reaches 1245 synthetic entries across 52 UI pages. This differs from 26 server wire pages of48. Original tabs are reused for NEW all/faction/proxy filters and previous/next-page actions. These temporary controls do not restore all original skill sub-systems. The original level-then-slot choice is retained; learned levels1..255 remain reachable. Unknown icon mappings show a skill name/GS ID rather than an invented icon.

Slots retain authored relative geometry inside one translated responsive group. Bindings are local to the current owner/session and are not persisted to the server. Owner/session retirement requires rebinding. Original ordinary UI projections cannot overwrite the nine test-owned slots. Source texture retirement is opt-in only for the independent skill modal, not the shared HUD.

Learned status, supported proxy execution, weapon/cooldown gates and pending requests remain distinct. `VisualCoverage` is a server catalogue declaration; this checkpoint does not implement or verify those visual effects. A subsequent integration is to label the local visual adapter capability explicitly. No later C wording/bridge/effect patch is included here.

## Actual checks and limits

The actual run covered four viewport sizes, all52 pages, faction/empty/proxy filters, fixed24-row allocation, level255, choice close without closing the parent, binding slots1/9, root1/root9/icon1 real pointer casts, pending deduplication, definite rejection, cooldown/weapon-disabled UI, uncertain disconnect/recovery latching, old row/close/HUD callbacks and mode/session retirement.

[Pointer evidence](HUD_POINTER_EVIDENCE.json) proves an exclusive edge reaches the root collider, while the overlapping center reaches the icon collider; each emits one Pressed and one cast intent. Both colliders remain original. Generated `Name`/`Alias` ordering is not a semantic role. [Original collider records](HUD_ORIGINAL_COLLIDERS.json) preserve source IDs and dimensions.

The loaded DLL MVID matched the actual disk PE MVID; CodeView matched the Portable PDB; the three production UI files matched direct PDB document SHA256. Memory/disk guards, CPU1, default analyzers and no forced GC were retained. Full build wall-clock budget was600s; UI QA remained300s. The terminal owner guard observed kernel ECHILD and no live children.

[Earlier failures](HISTORICAL_RESULTS.json) remain separate: R2 ambiguous close selector, R5 external interruption/build timeout, and R6 incorrect root/icon receiver expectation. Later success does not rewrite them.

## Integration dependency boundary

See [exact dependency identities](DEPENDENCIES.json). Required hooks and the identical QA runtime-identity helper are already published in main `9fb4c46deee7b85c486ca63893f5712e303b9254`; this change does not duplicate or replace them. SourcePanels must supply the optional exclusive-texture-lifetime argument and panel-identity close fence, respecting nested choice close metadata. SourcePrefabView must supply the tested owned-texture API. The NPC batch's newer GameUi.Views retirement hook must be retained; it was not part of this independent R7 producer. Its only source change is incrementing the NPC navigation revision at CloseModal entry. Skill state uses separate epochs and panel references; no call signature or nested-choice close semantic changed. This source comparison is not a combined runtime PASS.

The recovered BusinessMain skill bridge is not included or compiled here. The fixture connects the actual original skill-button event to the actual panel for input tests, and supplies synthetic validated model data. Real transport/session/freshness gates, ordinary-send suppression at the controller, initial world entry, full learned-catalogue paging, damage/equipment authority and combined travel/return remain subsequent integrated verification.
