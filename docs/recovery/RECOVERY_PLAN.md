# Unity fidelity recovery plan

Status: rebuilding, 2026-10-03. This document is not a release acceptance report.

## Starting point

The verified remote baseline is `balbalbal-tech/xinWuLin` commit
`b6af484bace072ce50a344b9c1fd4b0ab90ca575`. It contains the early independent
Godot/.NET network implementation and 29 converted maps. Its existing release
notes describe that earlier build, not the fidelity corrections listed below.

The requested starting point is the subsequent review identifying incorrect
occlusion, non-native navigation and custom UI. Rebuild those corrections from
the original Unity source, scenes, prefabs, shaders and data. Do not substitute
an attractive redesign for original behavior or resources.

The later cloud-only checkpoint and uncommitted changes are currently
unavailable. They are a recovery checklist, not a retrievable release or proof
that the newly reconstructed code passes. All affected tests must run again.

## Immutable references

| Reference | Identity |
| --- | --- |
| Unity client | `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72` |
| Old GS reference | `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c` |
| Runtime world database SHA-256 | `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7` |
| Runtime script database SHA-256 | `ececaca03d542ecc22567c10d0bbfa2f3489487cfa1593a25ac63ed18b9ca1e3` |
| Runtime text database SHA-256 | `215c83a1cbce91ddfb702a83a57527281068db48cc95c6745fceee0442d55563` |
| Runtime hotfix manifest SHA-256 | `4ff5637a1d0893c44ef9bd9c28010886be75d901feecb0b7ffa17d2ad1f94238` |

The Unity reference repository remains unchanged. Treat its input data and
source assets as read-only. GS is a static-analysis reference, not the same
version as the Unity data. Original GS executables are not run.

## Delivery stages

Every stage requires a small, reviewable commit, remote publication and an
independent read of the resulting branch SHA. A local commit alone is not a
backup. Stop accumulating changes if publication is blocked.

1. **Preserve reference evidence.** Restore available analysis reports, small
   address/byte evidence and reproducible tests. Record input hashes and known
   uncertainties. Keep executables, tool caches and private operational data out
   of documentation commits.
2. **Recover and test the baseline.** Obtain the complete source and target
   trees, verify their revisions, restore official Godot 4.6.3 .NET and .NET 8,
   build and run the existing real TCP tests. Restore only to a new independent
   working directory; do not overwrite the unavailable earlier location.
3. **Restore original world presentation and navigation.** Decode native
   NavMesh, verify all matchable maps, implement mouse-release click intent and
   the source drag threshold, respect original shader/layer/order/material
   behavior. Keep the explicitly approved dynamic actor world-Z sorting fix
   distinct from the original fixed-order character defect. Test walking,
   boundaries and front/behind occlusion with real rendered frames.
4. **Restore original UI.** Use original UGUI/NGUI prefabs, atlases, fonts,
   coordinates and existing controls for login, characters, HUD, loading,
   inventory, maps, quests, skills, social/service windows and revive. Identify
   missing controller logic as an adapter; do not create replacement visual
   panels. Validate input, wheel/drag, clipping, modal layering, reopen and
   repeated-click behavior in Godot.
5. **Restore native data and authority.** Re-decode the uploaded runtime tables
   with exact counts, keys and EOF checks. Establish spawn → prototype → model
   → animation → behavior provenance. Restore initial role/item, native NPCs,
   quests 1201/1202 and authoritative claim/kill persistence. Maintain editable
   NPC, spawn, quest, item and skill CSVs as the sole authority for editable
   values; preserve user overrides during migrations.
6. **Restore and verify combat presentation.** Restore actual initial active
   skills and exact character actions. Verify costs, cooldowns, delayed damage,
   target/range/navigation guards, movement, hurt, death and respawn. Attach
   source effects only to authoritative combat events and exact source sockets.
   Record actual rendered animation/video plus protocol and bone-state evidence.
7. **Align architecture incrementally.** Use audited GS boundaries for ingress,
   session/ownership validation, per-world command queues, entity identities,
   simulation phases, domain hosts and persistence adapters. Keep existing
   client protocol compatibility and isolate version differences. Do not
   transplant old opcodes, memory offsets or known bugs into the new runtime.

## Fidelity and unresolved semantics

- Original Unity UI, map assets, model identity and animations take precedence
  over custom presentations.
- Native model/spawn IDs must come from the uploaded Unity tables. GS locator
  indices and same-name templates are not interchangeable spawn/model evidence.
- Missing combat host inputs may use explicitly labeled `NEW` configurable test
  balance defaults. They must not be presented as recovered original values.
- Initial 1038/11027 main effects may be restored using traceable source
  coefficients, costs and timing. Unresolved probability/subskill behavior must
  remain visibly incomplete; do not silently omit it and mark the skill complete.
- Initial 11033 remains learned but unavailable until the effect-201 script-ID
  213 execution/dispatch host is established. `213` is a data ID, not proof of a
  function named `RunAuraScript213`.
- Missing first-learning costs and unknown `costMoney` currency mappings are not
  permission to make learning free or debit a guessed currency.
- Empty original effect bindings must generate no replacement VFX. Missing
  textures/plugins or unsupported source modules require an explicit diagnostic,
  never a near-name asset substitution.

## Acceptance and backup discipline

For each phase, record exact commit, inputs, commands, passed/failed/not-run
checks, and remaining coverage. Test after the final change. Distinguish static
resource audits, headless component tests, actual rendered tests and real TCP
integration. None alone proves complete visual fidelity or production capacity.

Exercise disconnect/relogin/restart, repeated claims, dead/respawn identity,
invalid targets, obstructed paths, resource exhaustion and effect cleanup. Test
UI and animations dynamically; a still image does not prove full playback.

Keep generated assets reproducible and provenance explicit. Commit useful
design/source/analysis documents alongside code, with small evidence and test
scripts. Do not commit credentials, private conversations, unrelated material,
ephemeral tool caches or unreviewed bulk executable dumps.
