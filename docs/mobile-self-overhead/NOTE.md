# Mobile self head-up health

The Mobile AdventureView previously skipped legacy SyncOverheadSelfHealth, whose _binding/_self are cleared when entering the Mobile view. The new partial reads the already committed MobileBootstrapSnapshot.CurrentHp/CurrentMaxHp from the actual Hero82/self85 state, and calls the existing ActorOverheadHealthBar through the current Actor. It does not use remote observer percentages, equipment state or legacy combat receipts.

Original UnitIcon2DManager223–273 creates a normal UnitIcon for the Hero's matching Player GUID and retains it in m_HeroIconDic. UnitIcon2D.Reset registers the property handler; AttrChange863–875 updates HP on I64 slots3/4. The same existing Godot atlas, anchors, colors and component presentation choices are reused.

The hookup is inside the existing ProcessMobileCamera after its motion application. It changes neither motion nor camera coordinates. Exact binding, instance, Hero GUID, Actor reference and current creation are checked before applying. The bar is a child of that Actor:83,44,connection/view retirement remove the owning scene; a new82 creation gets a new Actor and child.43 retains the previous world display until the existing44 transition clears it, while the retired attribute overlay cannot accept more updates.

MaxHP0 or unsupported integer draw range hides/pauses the existing child. A later valid pair resumes it, including the same pair/revision. HP above maximum clamps only for drawing. Local receipt1 and changed-pair draw revisions belong only to that Actor; no wire revision is invented. Hero.IsDead remains the only existing death input, and zero HP does not infer death. This does not add self171/172 receipt handling.

Validation: driver90595 naturally exited0 at2026-10-15T17:23:03Z. Godot Debug completed with0 warnings/0 errors against the frozen self attribute consumer (officialf083f882) and current remote Run-rate sources. This is compile verification; no engine visual acceptance or Windows run is claimed.
