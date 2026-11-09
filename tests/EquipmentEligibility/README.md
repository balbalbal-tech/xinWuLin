# Phase 4: conservative source qualification

The independent checker re-reads exact pinned table bytes; it does not trust an
externally constructed OriginalEquipmentRow. It joins the original position query,
checks positive actor level against source required level, and refuses every
nonempty gender/body/faction/school cell (15/16/17/27). These are unsupported source
rules, not evidence that the actor is inherently incompatible. This follows the
existing SourceEquipmentCatalog fail-closed boundary; numeric code1, empty text,
and current Unity body IDs are not silently equated. No original qualification
interpreter or complete original equip permission is claimed.

Real source fixtures: weapon line26 (level6) and ring line22 (level1) exercise
allowed numeric boundaries. Cloth14/shoe196/cap196/weapon379 remain rejected even
at level99 due to nonempty qualifications. The isolated EquipCandidate method
feeds successful checks into the immutable planner, retaining exact owner,
revision, instance generation, source cell and target checks. Source-to-owned-
instance binding remains a prerequisite for the future authoritative adapter:
this candidate model has no real ownership authority. Scripts, effects, trade,
discard, repairs and combat eligibility are NOT granted by Allowed.

158 checks pass; all new source and preceding source-reader/position/planner
classes compile directly, no stubs. Original guard timeout180s/group2048MiB/
process1536MiB, exit0, bounded_failure=null,4.02s, peak293820/165200KiB.
No Store, Host, Client, native Lua or Godot launch and no current save mutation.
Parent b86f5542941b26e420c4281c8db19512ffb328c4.
