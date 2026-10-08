# Original life-skill journal adapter

This slice adds the original retained life-tab list behavior alongside the existing recipe panel. F5 and the skill HUD entry still open the existing crafting panel. Clicking its original 生活 tab lists only saved, currently owned GS life skills; selecting family 1 returns to the existing recipe controls. Selecting skill 3 opens the existing source detail title with server level and maximum; this is read-only. Empty and unavailable states reuse the original detail title without a synthetic learned row. Unbound detail body and recipe sidebar are hidden while the original title artwork/geometry remain. A short source title avoids truncation; exact level/max and full state text stay in the original rows and tooltips. Source previous/next controls page three rows. Closing/reopening and owner retirement release cloned rows.

## Provenance and limits

- New source: `balbalbal-tech/jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `ShengHuoPage.cs`, exact Git blob `48b97409cb97b0053ce69c143c1e44b0ae97117f`. Raw UTF-8 CRLF bytes preserved and protected with `-text`.
- Original methods: `RestInfo` queries life skills; `myTestdatalist` enumerates learned entries; `RestFuSkillGridPageData` pages three; `OnSelectedFuSkillSlot` opens owned skill details; `LifeSkillRefreshLean` refreshes.
- Existing admitted `LegacySkillForm.json` and UI_Skill atlas remain byte-identical. Retained source layout is from prior client asset recovery commit `10997606fbcb870f23762487239e6a5fa9f7db72`; this is not a claim that the new client source and prior asset export share a commit.
- Authority stays existing `BusinessActorState.Skills` emitted by `BusinessServer.StateView`: GS-backed learning family 3 in `NpcLearningService`, and previously authorized NEW family 1 crafting adoption in `OrdinaryCraftingService`. Family 1 is not called learned before adoption: display additionally requires a saved/fresh authoritative crafting state with Adopted=true and the admitted level/max pair 1/1. An ID1 record without that category proof is unknown. The existing unlearned recipe preview still remains available via F5.
- New compatibility policy: existing adapter identities 1=制作族家传技艺 and 3=采集族桑耕 (the same pinned gather table calls ID3 收耕; the learning script names it 桑耕), exact server integer levels/maxima, unknown state for every unclosed ID, ascending ID order, unavailable state on unsaved/stale/conflicting snapshot. This does not reuse Unity's four life-skill tiers, invent proficiency, or join unrelated icon IDs. Unclosed icons and proficiency bars are hidden, as in the admitted family row.
- No combat ownership, active-skill grants, skill 33/34/175/176, route/sect assignment, resources, rewards, defaults, GS execution, or worlddb gameplay authority are added. No protocol, server, modal ownership, crafting pending-request semantics, or timer behavior changes.

## Validation

`tests/LifeSkillJournal` directly tests the production projection. `client/QA/LifeSkillJournalUiChecks.tscn` exercises production retained UI using explicitly synthetic presentation fixtures; it is not a TCP/host acceptance test. Build/runtime outcomes will be recorded separately after the shared heavy-work slot is available.

## Explicit GS category cross-check

`BusinessSkill` is an existing reduced compatibility record without a genre field. This slice does not infer a universal skill-ID namespace from it. The existing producers close only these meanings:

- Row 1 is the previously authorized NEW crafting adoption, which stores `LifeSkill(1,1,1,0)` after a successful first start. `settings/skill/skills_compose.txt` ID1 Name=家传技艺, Belong=1; `settings/skill/compose/recipe.txt` ID1 Name=窝头, Belong=1. Source family name does not make the NEW adoption or menu bridge an original GS rule. The family button explicitly says 新增适配入口.
- Row 3 is `NpcLearningService`'s existing gather learning producer: source learning Lua sets `nGen=0`, `nSkillId=3`, and calls it 桑耕. `settings/skill/skills_gather.txt` ID3 is named 收耕; that naming difference is exposed in the row tooltip. This is not cooking. In particular, ID3 in `skills_compose.txt` is 短兵器锻造 and is not used for this row.
- No Unity skill IDs or tier values participate. Any other actor ID makes this view unknown and hides learned rows; only the two currently admitted producer meanings are displayed. A future multi-genre server needs an explicit genre-bearing protocol rather than extending this narrow ID compatibility map.
