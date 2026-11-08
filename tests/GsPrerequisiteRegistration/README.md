# GS fresh-profile registration prerequisites

This read-only audit closes all condition/action references for original tasks261–267 against three complete pinned tables. It does not register a profile, simulate completion, migrate saves or authorize a contact.

New findings that block treating the fresh codec as a runnable profile:

-264/265 require original Sex1/Sex2. `OrdinaryGenericFreshCreationPolicy` currently carries career/name only. No implicit mapping from career to sex is permissible. A new authoritative creation identity must define and persist the source sex value before these branches are reachable.
-263 requires equipped0/0/10015, awarded by262. The current schema16 training weapon0/5/29 is not a substitute. Root item provenance, multi-source equipment policy, source slot2 and quest predicate must be implemented together.
-264/265 award package2/96/1 plus20XP. This is not an already-opened cloth or a pendant. Do not discard the package, substitute a wearable, or skip directly to266/267.
-Original conjuncts297 and804 both check263; both are retained, alongside805/806. Source reference1 is `ExTask`, and261 includes route/variable conditions; this audit preserves raw semantics rather than guessing them.

Registration plan (not implemented): new fresh-only manifest must bind source character-sex policy, full task/room/cash/item policies, GS partition version and combined root XP equation. Marker, strict aggregate codec, creation/open entry, session identity and explicit wire capability must agree. Keep schema14/15/16 unchanged. Add independent empty-profile cold-open/foreign-profile rejection tests before any accepted state. Then implement real261→265 reachability under current authenticated map/contact, complete rewards and single root CAS, including fault/replay tests, before pendant eligibility. No existing Adventure history is migrated or treated as proof.

Relevant actual source boundaries:
-`server-business/All31ManualLevelAggregate/store/CombinedGuideEquipmentBootstrap.cs`: schema16 manifest pins only current MultiEquipment/ReviewedGuides1267; validation rejects foreign profiles.
-`.../OrdinaryGenericFreshCreation.cs`: named CareersV2 policy has no sex field and explicitly scopes schema14/16.
-`.../Contracts.cs`: TotalExperience currently sums existing quest namespaces; a GS ledger cannot be silently added beside it.
-`server-business/Online/StarterStory/StarterStoryService.FixedContact.cs`: real proof scope261–263.
-`StarterStoryService.MobileV2.cs`: Adventure source reward transaction uses its own OnlineState, active slots/bitmap and SourceItemGrant authority. Those long-ID receipts cannot authorize the schema16 root.

Base32309c188 supplies only an unadmitted all-zero codec; this audit deliberately makes no runtime change. NPC owns shared Store edits and native event investigation. NPC fixed evidence5d26d0f6 (parent d6fe71f8) shows event Lua continuation to the selected NPC script, but still does not establish global-task hook admission/fallback. This cannot authorize266/267.

Verification uses existing lock and unchanged120s/1024MiB/768MiB guard:
`python3 tools/gs_partition/audit_prerequisites.py "$PWD" tests/GsPrerequisiteRegistration/source-contract.json`
No Host/Client/Godot, live save or external state is executed. Full end-to-end task chain remains unimplemented.
