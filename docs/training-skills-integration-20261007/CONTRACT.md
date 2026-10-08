# Local ordinary273 + skill QA integration

This is a new reversible source candidate. Its base is `candidate-active-skill-filter-20261007`, including the r3 QA-only demo switch, female/city story, passive1228 and activeGS35L1 source. It is not assumed to equal GitHub main. No external write, publication, original GS execution or stopped NPC16/Lua4 investigation is part of this work.

Task273 is integrated only as the delta from `candidate-female-story-20261007` to `candidate-starter-training-20261007`. Existing production files are three-way merged; new partials, protocols, pinned resources, original visual assets and tests are additive. Only `server/Jianxia2.Server.csproj` is inherited from the server-build-boundary candidate. The original merged regression suite is retained independently.

## Shared contracts

- Training opcodes2120–2123 remain distinct from active2140–2144 and the preexisting passive/story/movement routes
- Training has actual server-owned acceptance, context, target ownership, revision, cooldown, death receipts and reward persistence. Attack requests never carry authoritative HP, position, damage, EXP or cash
- AllBusinessSaved still includes both active and passive producers. Story and training dispatch immediately after selected authenticated ownership and before unrelated producer Checkpoint calls; their admission rejects dirty state without saving it
- Training commits clone/preflight/write/publish the canonical whole save while retaining live object identities. On failure, no hit, death, cooldown, quest counter, inventory or reward is published. Other producers' accepted unsaved prefixes must remain intact
- The FIFO reply fix retains128 entries/2MiB and explicit insertion order. Active replay runs first, then story and training replay; all replay paths preserve current authority and avoid additional effects
- Ordinary protagonists acquire no passive/active QA skill. The existing explicit QA owners remain separate and retain their original provenance
- Existing UI, source male/female appearance branches, active filter, movement controls, old default demo and old saves remain. No WASD gameplay is introduced

## Source versus NEW policy

Pinned original evidence supports273 after272, qualifying named training-post deaths with1806/6731, and source80EXP plus500cash turn-in. Three stationary owned HP30 posts, damage10,700ms cooldown,1.5-unit reach, finite placement, selected attack clips and fallen static-post display are NEW. No incoming damage, killEXP or drops. Full original skill completion remains0; passive1228 and active35 remain finite explicit QA profiles.

## Provenance of existing evidence

The standalone training male whole chain remains r6 (2191 checks/39 captures on its earlier DLL); female remains r3 (2062/41). The later r7 changed only the female QA importer expectation:123 glTF channels become50 Godot tracks after73 default-pose channels are removed. It did not rerun the full male journey. These results do not validate this merged binary; merged validation is tracked separately.

## New joint coverage

`tests/TrainingSkillsIntegrationHost` retains all original four authenticated owners and the same original city/passive/active behavior. It extends both actual ordinary city branches through273: nine hits, three deaths, original teacher turn-in, replay and cold restart. It adds accepted-unsaved active and passive prefixes; rejects story/training queries and attacks with zero producer checkpoint attempts; checks saved recovery, stopped movement/HP revision isolation and partial training persistence beside a pending active cast.

For the passive fault case only, the already explicit1228 QA owner receives an operator test fixture HP95 deficit under the real host gate. Actual source shared-frame regeneration provides the HP transition. Ordinary protagonists never receive HP, position or task-state injection. This fixture is not claimed as original combat damage.

Final acceptance is now complete: see VALIDATION.md and TRAINING_SKILLS_VALIDATION.json. Archived reports and baseline checkpoints remain historical evidence, separate from the fresh merged-candidate results.

Private fixtures, runtime DLLs, raw videos, QA PNGs and archives stay local and outside GitHub allowlists. Validation reports expose sanitized assertion facts and exact source/binary hashes only.
