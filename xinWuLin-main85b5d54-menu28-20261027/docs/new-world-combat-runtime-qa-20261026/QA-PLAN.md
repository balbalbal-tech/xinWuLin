# NEW map1 monster1087 combat and quest1202 actual QA

Status: PREPARED_UNFROZEN. No runtime/host/client acceptance is claimed; no engine or listener started by this lane.

## Unchanged prerequisite

Keep accepted quest1201 run20261026T180909Z and its product/pins/evidence immutable. The new combat profile must use a separately named fresh aggregate, not import or migrate that save. If quest1202 requires1201, obtain completion through the new profile's actual authenticated prerequisite workflow. A seeded client flag or readonly task preview cannot grant eligibility.

## Required engine path

1. Normal world entry and native-ground movement; source NPC task inspection and persisted1201 completion; inspect1202 gate before and after that completion.
2. Accept1202 at its source-defined publisher/verifier only after durable server acknowledgement. Progress0, no200XP reward yet.
3. Inspect selected actual map1 Monster identities, pinned source row hashes and generations. Wulai placeholder presentation must not alter entity/spawn/prototype identity.
4. Use real input attack intents only. Server-authoritative fixed NEW HP100, damage25, range1.5m, cooldown750ms are provisional until the final policy is pinned. Observe100→75→50→25→0, exact target revision and committed health; no client damage/HP/death/kill fields.
5. Verify repeated rapid input, out-of-range input, stale target generation/revision, foreign map/session or forged source identity do not grant damage or quest credit. Raw negative wire cases are separate from normal UI acceptance.
6. Three distinct committed qualifying deaths advance active1202 progress exactly0→1→2→3, then Ready; no automatic200XP. Ready is an intermediate checkpoint, not task completion. Until the new reward reducer is installed, Submit must fail and XP remain70. Final required acceptance after typed contract freeze: return to source verifier13420 within1.5m, Inspect→new scoped Submit capability→normal explicit Submit, durable200XP receipt and total270, actual Host restart preserving total270 and the same completion checkpoint, duplicate Submit never regranting. Source chequeType1/value200/isExtra=false/chance0 must be pinned; fixed200 is an explicitly NEW interpretation, not recovered original reward probability.
7. For a source Respawn=true target, verify the explicitly NEW30-second rule only if final Host implements durable generation advancement. Do not mistake HP reset or population recreation for authenticated respawn. A prior life's kill cannot be replayed as a fresh death.
8. Reconnect/restart checks require an implemented explicit restore/reconciliation policy. The current standalone core explicitly lacks restore; do not fake restart acceptance by silently creating a fresh instance over the old aggregate. Preserve that blocker until integration closes it.

## Ground/pointer lessons carried forward

The accepted quest1201 route ends at verifier south contact(-26.689899444580078,-27.904599380493163), not the older north contact in the preliminary combat route evidence. All routes must be recomputed from actual authoritative position and checked against original native segments. A planned ground click can legitimately select a visible NPC/monster mesh or170x36 name rectangle. Record actual selected identity without guessing which layer won. Use genuinely unoccupied ground pixels, not disabled picking, hidden actors, direct movement calls or teleport injection.

UI tests click a visible button/clip intersection of at least16x16px after3px inset, with true hover and paired mouse press/release. Observe scroll Offset/Maximum read-only. QA signal listeners must be connected idempotently. Configure all HOME/XDG paths per run and verify complete source UI resource dependencies, not only existing files.

## Privacy/evidence

Per-process HMAC aliases only for all bearer fields. No access tokens, capabilities, nonces, private saves, HMAC keys or runtime DLLs in publication. Keep failed attempts and evidence boundaries. Original NPC/monster AI, skills, balance, GPU pixels, Windows and power-loss durability remain unverified unless individually demonstrated.

## Actual raw TCP evidence (not UI)
`new-world-combat-host-20261026/results/tcp-114200`: fresh47 and reopened10 checks PASS, 748+46 redacted frames. Same durable200 receipt, derived270 total after real Host process restart. Strict JSON forged damage fields are rejected by disconnect at the end, followed by authenticated reconnect preserving health and receipt. Initial two failed QA attempts are retained: malformed fields incorrectly put into a legitimate attack (tcp-113536), then socket10s timeout shorter than expected30s quiet respawn (tcp-113938). Neither was classified as a product defect. Helper now waits only within36s remaining respawn deadline, restores socket timeout and never retries a partial frame.

## Actual pointer harness
Copies accepted v6 quest1201 normal-input sequence into a fresh combat-only aggregate, never seeds prerequisite or imports save. Then source1202 NPC menu, original TaskForm Accept, actual normal ground routes, four source-monster pointer clicks per target with authoritative health pages, original HP bar visibility, death hiding and source-enabled30s respawn; return to source13420 Ready70 and explicit Submit200/270. Reopened engine reopens original task UI and compares persisted receipt via independent replay. Godot headless node/input proof is not Windows/GPU pixel or original combat animation proof. Normal portal/NPC/monster pick order remains unchanged: collisions fail target assertions and require real route refinement, never disabled picking or direct movement calls.

## Engine v1 failure and v2 route correction
Actual run20261026T185145Z failed publisher waypoint38: intendedground(17.871171,-25.976579) emitted63017 towardsourceMonster13304, serverRejected:range, no movement/damage. Mesh-vs-label hit layer not established. Preserved history v1. New native candidate graph validates681,677 adjacent candidate-pair segments across6 routes using actual original NativeCatalog; endpoint contacts remainfixed. At runtime read-only projected labelrects and visibleMeshInstance3D AABB corners select an unoccupied ground pixel among those candidates, then unchanged normal mouse dispatch and wiretarget assertion. No picker disabling, actor/label hiding, private movement invocation or coordinate injection. Mandatory root --check-only precedes scene/Host.

## v3 posed geometry and historical-receipt regression
v2 still clicked13304 because QA used undeformed mesh bounds while product uses current skinned vertices. v3 reads public Skin/boneposes/mesharrays into current posed bounds; it never calls the product picker. Root --check-only passed before the additional historicalreceipt regression. Final root runner repeats mandatorysyntax beforeHost. Updated1201 wording requires “该凭证记载经验70”, rejecting “当前70”; after actual1202Submit270 and againafterrestart QA opensoriginal1201TaskForm toverify historical70isnotcurrenttotal, then returns1202Completed270.
