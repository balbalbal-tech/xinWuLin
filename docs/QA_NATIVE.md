# Native Godot cloud-desktop QA

Platform: Godot 4.6.3 .NET on Linux, software OpenGL Compatibility (Mesa llvmpipe). Input used actual cloud desktop keyboard and pointer. The client and independently running .NET server shared a local loopback environment. Disposable QA accounts only. The graphics driver reports that VSync mode cannot be changed; this is recorded, not hidden. Audio playback code is verified, but audible speaker output is not claimed (Dummy driver).

## Observed directly

- Register, create, select and enter a character through visible forms
- Original Wuling sprites/scenery and skinned character/weapon render in the game viewport
- Keyboard movement, target/combat, kill/quest progress, death/revive, inventory, riding attachment
- Real server travel from Wuling to Chengdu, persistent mounted character, appropriate map/spawn/camera and cleaned old actors
- Latest build password login after process restart and persisted character/map
- Archive dialog starts empty, exact-name requirement visible, confirmation disabled, cancel leaves the character intact
- Three distinct source-derived merchant/blacksmith/quest NPC models
- Clicking merchant opens actual dialogue, then shop notebook; 0-gold purchase controls are disabled
- Reinforcement notebook advertises actual gold/ore requirements and prevents unaffordable upgrades
- Quest notebook shows persisted training progress and local commission; private dungeon entry changes world/zone and shows wave 1/3

## Graphical issue found during acceptance

At 18:07 UTC native dungeon inspection found broad floor holes in 10003 (成都府南). Static diagnosis identified five Unity Tilemap components/renderers not handled by the initial SpriteRenderer conversion. This is a conversion defect, not a missing-source excuse. The original tile cells/sprites/transforms were subsequently restored; a native revisit at the same 10003 position confirmed continuous original grass/dirt under the fence and cart. All-map validation remains a release gate. Initial network/UI passes do not clear this graphical issue.

A second issue was confirmed by source pixel analysis: AlphaScissor made original semi-transparent dark tree/shadow pixels opaque. AlphaDepthPrePass restores the original alpha; a native A/B check showed the black blocks removed without replacing artwork. World-label render priorities were then made explicit so transparent scenery cannot wash out always-visible names/loot/damage text. Final tour verifies the combined build.

## Evidence

Actual viewport F12 captures are distinct from generated/offline art previews. Final delivery images and hashes will be recorded after the floor correction. Headless test reports explicitly do not establish pixel correctness. A native screenshot alone does not prove economy or multi-client authority; the independent TCP and in-engine suites supply that evidence.

## Final result

The v2 tour rendered all29maps and passed585checks. Independent pixel review covered every map. Three camp replacements (10025/10038/10071) are clear of roofs/trees and have valid player/NPC road footprints; revised native captures closed those issues. The status/help panel now sits above the skill bar, clear of the forward NPC label. The full rendered gameplay/restart suite passed209checks. No engine errors or resource-leak warnings remained; the sole warning is unsupported VSync switching in the cloud driver.

All screenshots are actual engine viewport captures, not generated previews. Representative images are in `docs/screenshots/`; the per-map result/performance/source-warning record is in `docs/evidence/map-tour.json`. Software-renderer frame observations are descriptive, not a target-device performance guarantee.
