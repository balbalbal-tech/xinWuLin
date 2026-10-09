# NPC interaction facing parity

The player faces a valid interactive NPC once, synchronously when a fresh Open request is sent after the existing interaction/arrival gates. Replies and transport retries do not turn the player again. The exact source/QA overlay was independently approved in [R3](REVIEW_R3.md).

## Original basis and declared differences

Original `jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`: MoveToAction completes arrival before OnClick; Creature dispatches its function then Locatable invokes Hero.FaceToTarget; dead/direction-locked actors cannot turn; Unit uses target minus self; Moveable applies the planar direction immediately and ignores distances below .01. Exact source blob and SHA256 fingerprints are in [source-proof.json](source-proof.json).

The rebuilt State prefetch, resource preflight, server-described implemented/contactable NPC eligibility, async identity/recovery fences, and mapping to existing skill/training/action owners remain explicit NEW integration boundaries. This does not claim complete original wire-protocol equivalence. sound_i022 is omitted because its exact resource remains unverified.

The held direction is not rewritten every frame. Old idle or draining arrival tangents cannot reclaim it during menu mutations. New movement and existing skill/death owners retain priority. Confirmed saved idle is eligible past the 500ms prediction horizon; unacknowledged input and expired leases remain blocked. The dispatch boundary polls the existing session once so a lease expiring before the next frame poll cannot grant a new turn. Existing combat-life death knowledge blocks new facing while preserving the already-held direction in the old-alive-World window.

Movement speed, path mathematics, 701 idle/run mappings and loops, NPC capabilities and production assets are unchanged. The three disabled NPC interactions are not enabled by this change.

## Validation and scope

Client and life-test builds: zero warnings/errors. Headless: Facing 142, Approach 57, Path 159, Deadline 32, Travel 67, Avatar 701:115, Life 20/41/69. Actual cloud GUI: 148 checks, same source and identical Client/Shared DLLs and Client PDB. Three unedited screenshots were independently inspected. The direct Handle→Open regression at exactly 5000ms without a prior Poll was red on unchanged v2 production and green after the one-shot fix. Detailed real logs and input fingerprints are individually listed under evidence and summarized in [validation.json](validation.json).

These are native original-art scenes with controlled synthetic controller/contact envelopes and loopback TCP. They are not live authoritative Host or quest-transaction acceptance. Nearby facing fixtures deliberately place NPCs beside the player. The separately supplied Shaolin texture was used only in the private GUI runtime; original pixel equivalence remains unverified. No screenshot, texture, private save fixture, runtime tree or binary is part of this publication.

## Integration

`BusinessMain.FaceDispatchedNpc(key)` is called only after a genuinely new Open passes its send gate. StarterStory and FactionTravel hooks are included. Xuanci's independently developed `Quest283OpenDispatched` partial may delegate to this helper only in a separately tested combined client. Preserve newer overlapping changes and re-run affected tests after resolving any overlap.

Base is main 988d9bb3dc72fc0591bdda8478485bfb7ccf1d45, including the unchanged published combat-life dependency. Apply only the release manifest's individually enumerated files after preimage checks. R3 approves the exact 12-source/QA overlay; the additional files here are the explicitly listed real text evidence, source notes and approval record. Publication itself is performed and verified separately by the parent publisher.
