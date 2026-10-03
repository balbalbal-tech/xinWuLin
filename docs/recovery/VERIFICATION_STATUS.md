# Recovery verification status

As of the initial recovery-plan commit on 2026-10-03:

| Check | Current result |
| --- | --- |
| Remote baseline `xinWuLin/main` | Read and confirmed as `b6af484bace072ce50a344b9c1fd4b0ab90ca575` before this documentation commit |
| User-specified review starting point | Screenshot inspected; it requests original occlusion, navigation and UI fidelity after the early release |
| Runtime data package | Retrieved again; 4 file sizes/hashes match the prior verified inputs |
| Current reconstructed server/client build | Not run yet |
| Current reconstructed protocol regression | Not run yet |
| Current reconstructed source UI and animation acceptance | Not run yet |
| Current complete source/target asset recovery | In progress |

The recovered input package contains:

| File | Bytes |
| --- | ---: |
| `worlddb.bin` | 3,607,550 |
| `script.bin` | 60,611 |
| `text.bin` | 1,708 |
| `hotfix.txt` | 615 |

See [RECOVERY_PLAN.md](RECOVERY_PLAN.md) for SHA-256 identities and stage gates.

## Historical findings that must be reproduced

These are useful investigation leads from the unavailable intermediate working
tree, not acceptance results for this recovered branch:

- Native map navigation and actor/scenery ordering had dedicated rendered and
  TCP tests. Reconstruct and rerun them rather than copy their pass totals.
- Native NPCs and quest 1201/1202 had real TCP and rendered tests. The newly
  rebuilt data pipeline and persistence must prove those flows again.
- Original SkillForm import had a large static layout audit, but final rendered
  skill-window acceptance was still pending.
- A source-effect component had headless lifecycle tests; those did not prove
  rendered or network-integrated effects.
- The initial-active-skill TCP test found a genuine defect: a monster's newly
  selected hurt action was overwritten by retaliation in the same tick. This
  must be fixed with an explicit action-priority policy and regression tests.
- Initial active-skill video, player hurt/death and the complete VFX matrix were
  not accepted. Do not mark them passed by reusing earlier ordinary-attack tests.

Replace this status with new, commit-specific evidence as stages finish.
