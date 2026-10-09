# NPC facing candidate independent read-only review R3

Reviewed: 2026-10-09 16:42 UTC.
Decision: APPROVED FOR PUBLICATION of the exact narrow publish-v3 overlay below. No remaining blocking finding was identified. This approval supersedes the R1/R2 blocks only for these v3 bytes; it is not an approval of other combined candidates or a claim of live Host acceptance.

## Exact review identity

- Output: npc-facing-parity-candidate-20261009/publish-v3
- Manifest SHA256: ea292dc29ca59c74be2f916140e9d60fdd52932973c73634b252a21b7ecd53ab
- Full NPC_FACING.patch SHA256: 1acaff1168432abd5391d3ae36409d29a71ecc3cf8224936528adfd97c8095bc
- V2_TO_V3.patch SHA256: c4e45407825f71f25ca1826e88f119329b5b896535db5d907a347280c977e208
- Base commit: 988d9bb3dc72fc0591bdda8478485bfb7ccf1d45
- Declared base tree: 778b7290eebd364bc615608e34558153ff986a1b
- Combat dependency manifest SHA256: 170ff708b7e1438e27c09beb29a0c3bf94cd97157aebd11e8c28de9469d0dd08

No SDK or Godot was launched by the reviewer; no candidate file was edited and no subagent was spawned. Review consisted of source tracing, fingerprint/receipt checks and direct inspection of the final three rendered images.

## Lease fix and side effects

V2→V3 changes only BusinessMain.NpcFacing.cs and its acceptance fixture. The production change captures the current path, invokes its existing Poll once when PathOwnsInput, then captures input and evaluates Current. It occurs after the real fresh Open send gate and preliminary actor/world/target validation; it is not in a reply-retained callback or per-frame facing writer.

Poll is the existing single authority for the >= lease boundary. At exact 5000 ms it invalidates to NeedsAuthority/FreshAuthority before returning. PathOwnsInput still covers that recovery state, so Current cannot accidentally fall back to a legacy grant. It neither advances position nor sends a move, stop, quest choice, travel commit or other mutation. If the live session is still valid and its heartbeat is due, Poll may send the same bounded PathHeartbeat as the ordinary frame poll. The existing last-heartbeat timestamp prevents a duplicate immediate frame heartbeat; heartbeat does not create movement authority, and the PathIntent-only UI invalidations are not entered. Disconnection/send failure still follows the existing fail-closed session logic.

The new red fixture preserves all six frozen v2 production hashes. It owns a genuine StateRequest, advances the clock by exactly 5000 without Poll, verifies cached Phase.Active, processes the reply via actual Handle→Open and fails precisely because the heading changes. The same fixture passes in v3 and verifies NeedsAuthority. This closes the R2 incoming-before-frame-poll race rather than merely testing an already-expired phase.

## Previously reviewed protections remain valid

- Initial mutation-busy rejection remains separate from held orientation. Accept/Finish/Equip and their completion do not hand heading to old idle or draining arrival tangents.
- Idle prediction directions cannot overwrite heading. Active movement or actual displacement retains movement ownership, including the final arrival frame when Moving becomes false.
- Saved confirmed idle past the 500 ms prediction horizon remains eligible. Input zero requires an exact activation snapshot; later inputs require correlated saved-idle authority and matching revision/Q16 position. Heartbeat alone is not an authority grant; frozen unacknowledged input remains rejected.
- Current connection/authentication/character/map/position, ordinary/fatal recovery and dead/skill/action direction ownership remain fenced. The real TCP life fixture still proves Active Hp0 and embedded Ordinary death block fresh facing before older alive World state can hide death; strictly newer alive World permits a fresh Open again. Existing held heading survives the stale-world/old-arrival window.
- Heading lerp protection does not consume source-skill cleanup or action completion. Movement speed, path mathematics, 701 mappings/loops and NPC capabilities are unchanged. sound_i022 is still explicitly unimplemented.
- Timing remains fresh eligible Open dispatch, once and synchronous; Open replies and same-ID retries do not face. Rebuilt State/resource preflight remains the declared NEW eligibility difference from the original pinned client.

## Final fingerprint and evidence verification

- All 12 overlay entries match manifest, current lease-green source and their declared before images. All C# overlay entries match headless and GUI snapshots.
- All 53 frozen evidence files match their manifest SHA256.
- Final headless snapshot has 373 entries; final GUI has the identical 372 client/shared entries with no hash differences. The only headless-only item is tests/OrdinaryCombatLifeFence/Program.cs. Every current lease-green input hash matches its recorded value.
- The four production files of the published combat-life dependency match their independently frozen hashes.
- Existing earlier three red groups retain their intended menu-idle, menu-draining and 500 ms idle failures. V2 remains immutable; the new lease red is an additional separate receipt.

Read and verified receipts (not reviewer reruns):
- logs/lease-green-r1: client and life-test builds, 0 warnings / 0 errors; Facing142, Approach57, PathOwnership159, Deadline32, Travel67, Avatar701115, LifePure20, LifeCompactTCP41, LifeNativeTCP69; exit0.
- logs/lease-red-r1: intended lease assertion fails; exit1, with all six v2 production hashes unchanged.
- logs/rendered-r3: 148 checks, exit0. The same lease regression and earlier facing/life cases pass in the rendered run.
- Final measured peak RSS: headless2245736 KiB; GUI2454560 KiB (sampled GUI2455832 KiB). Both remain below3145728 KiB. Earlier exit137 remains explicitly unclassified rather than asserted to be OOM.

## Final image inspection and delivery limits

Directly inspected rendered-r3/male-immediate-npc-facing.png, female-immediate-npc-facing.png and female-shaolin-return-facing.png. They show loaded native original-art scenes and the correct relative male/female Quanzhou-to-Yesou and female Shaolin-to-Jingyuan direction. This is actual rendered evidence with synthetic controller/contact envelopes and loopback transport, not a live authoritative Host or quest transaction.

The Shaolin PNG SHA256130e0e51cc3e02fd556d2a55a5e1d891bf72bd5ebf29df1d11aa230594ce7c79 is present only in the GUI runtime copy and absent from the production lease-green tree. Its original pixel equivalence remains unverified. Do not include it as an original-verified asset or publish the entire runtime/test tree.

## Integration scope

Apply only the 12 declared overlay files after preimage checks. Preserve independent newer StarterStory/FactionTravel/Xuanci changes and add any cross-candidate hook only through the separately reviewed integration. Re-run affected combined checks if resolving overlapping edits changes reviewed production bytes. This report does not authorize overwriting another worker's tree or describe publication as already completed.

Additional binary check at 16:43 UTC: directly compared final headless and rendered-r3 runtime Client.dll, Shared.dll and Client.pdb bytes; all three are identical and match FINAL_BINARY_RECEIPT.json. Client.dll SHA256 fe50de9e6d57d5392fc4a1d55ebf5f0c0e7cbbcc3ae748c1c53b9eec746ba07b; Shared.dll ebbb02a2ec0592b6360bd381c87db700819040910971b0140558ae72b5579f20; Client.pdb 814934fd185de3f759a800e5b73c8a57f827959272f0788cd2cc01f0b309327a. This supplemental receipt is outside the unchanged v3 manifest.
