# NEW headgear gate definition (explicit persistent-policy semantics)

`--enable-headgear-focus-fresh` / `HeadgearFocusEnabled` defaults to false. It is **not a kill-switch for already persisted character policy**.

* New birth: AdventureCreationService requires the flag before creating a new headgear-only or headgear+293 pair. An exact already-durable creation nonce replay is checked before this new-creation gate, so restart does not invent a second character or discard the old receipt.
* Read/equip/unequip: HeadgearFocusAuthority requires the flag and service, selected authenticated owner, the ordinary business/travel gates and the exact fresh birth pair. With the flag off, these endpoints are unavailable, including unequip. The immutable original item metadata remains untouched.
* Live combat capture: OrdinaryHeadgearDamage.Capture does not read the host flag. An actor with no persisted headgear birth obtains a null snapshot and retains old arithmetic. A birth-enabled actor must match the exact active-skill owner and ordinary-training policy, durable owner/creation pairing and equipment history. Its current admission cut is frozen even when not wearing the cap.
* Historical validation: No birth permits only a null snapshot. A birth-enabled actor must have a non-null snapshot matching its actual historical actor/player revision cut and chronology. Dropping the live snapshot to null solely because the host flag changed would create records the historical validator cannot accept. No such bypass is added.

Thus a previously opted-in character already wearing the cap may retain the scoped +5 attack-input effect after a restart without this flag, while new equipment operations are closed. An ordinary character without that birth policy gains nothing. Original defense metadata 12/4 has no implemented incoming-damage effect. Legacy basic rabbit damage remains unchanged and this policy never promotes a skill owner.

Existing flags are not uniform precedent: Quest293Authority checks its runtime flag for each task action; non-ordinary active-skill QA ownership additionally requires its enabling configuration at load. This new gate's exact semantics must be disclosed rather than described as a universal on/off switch.

Source review only. No Store restart, live combat, native interface or saved-game acceptance was executed to establish these observations.

## Existing bounded gameplay constraints

This policy does not grant the cap at birth. The character must obtain the existing source-owned male cap through the existing acquisition flow and satisfy its level-8 requirement. Successful equip/unequip transitions retain at most 64 location receipts per character; at the bound, new location changes are explicitly refused rather than pruning history referenced by prior combat. These are declared NEW prototype constraints, not recovered original gameplay rules.

## Known independent quest294 blockage

At published main `24d0830e`, the ordinary Client World parser still limits Shaolin map 204 to three NPCs. Enabling quest294 together with the relevant quest293 birth can produce four legitimate NPCs and the Client rejects that World. **Do not enable quest294 in this version.** Headgear plus quest293 does not enable quest294 automatically. The separate budget fix is not included in this package; this headgear feature does not resolve that blockage.

## Player path in the current source

With the ordinary starter/town/novice/growth sources and entries enabled, explicitly choose a fresh headgear birth, follow the existing story through task278, then279 (rabbit combat and five tails),280 and281. Task281 awards the existing novice headgear bag; use the existing inventory headgear operation to consume that bag and obtain the male cap. Manually advance through the existing ordinary growth entry to level8, then use the new equipment entry. Levels2–8 cost964 experience in total; the279–281 rewards total1300, so this source path does not require an invented infinite farming route. Each task still requires its own prerequisites/contact and available inventory capacity. The +5 attack-input effect remains limited to the already specified ordinary skill-owner routes. This is source-level reachability, not a completed fresh-account playthrough, real Store test or native acceptance. No cap is granted automatically at birth, and the separate quest294 warning above still applies.
