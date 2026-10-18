# Mobile learned combat shortcuts

## Confirmed gap and bounded change

The existing legacy CombatTest skill book already supports learned skill binding, but MobileBootstrap routes input to its separate mobile path. The mobile combat HUD previously exposed six fixed skill controls and no combat skill panel or reassignment. Its F5 skill entry opens life skills.

This adds a separate **战斗技能 K** button and K toggle, preserving F5 and its life-skill entry. The retained LegacySkillForm basic list/SpellChoseForm displays only current server-confirmed level-1 skills supported by this connection: 35, 36, 46, 39, 38, 41. Choosing a skill and destination exchanges the two local slots. No selection casts a skill.

This ordering is explicitly NEW, transient presentation state. It is reset on owner/character/creation replacement or disconnect and does not claim original persisted shortcut storage. Temporary unknown learned state blocks binding and dispatch without forgetting the order for the same owner. Six default slots preserve the prior published order. Unlearned reserved slots cannot cast.

HUD positions, visible key numbers, tooltips, mouse clicks and number keys 1–6 use the same bounded map. Mouse/key dispatch still reaches the existing CastMobileCombat and TryCastCombatPractice admission. Target identity, learned ownership, negotiated profile, MP/Gas, pending fence, cooldown, range, real server action and damage are unchanged. Text focus, modal state, key repeat and modified number keys cannot submit a cast.

## Source and resources

The existing six icon keys are unchanged and loaded through SourceIcons. Existing LegacyMainWindow BaseSkill1–5/BaseSkillT1 and LegacySkillForm basic list/SpellChoseForm destination controls are reused. The new desktop button and shortcut-number labels are explicitly NEW UI. No image generation, new resource or GS reverse engineering is involved.

## Validation

Prepared from the locally accepted mobile-portal-feedback tree and integrated after Remote36, menu15 and NPC feedback7. On 2026-10-17 the integrator's exclusive SDK window completed naturally, with no production or fixture changes:

- Focused model build: 0 warnings / 0 errors, exit 0.
- Focused model run: 19 checks passed, exit 0. The test links the actual production shortcut book and covers the bounded permutation, learned/unknown filtering, stale and foreign callback identities, same-owner suspension/recovery, new-owner reset, disconnect clear and exact key-slot projection.
- Full Godot .NET client build: 0 warnings / 0 errors, exit 0 (1:33.72).
- The 894 source/project inputs and eight candidate files were checked against their recorded SHA-256 values before compilation and rechecked unchanged afterward. The focused fixture has three explicit inputs: its project, Program.cs and the production shortcut book.

The test uses no server or live scene. It verifies model dispatch mapping; the current mobile input and UI callbacks compile in the full client. It does not claim rendered placement, real mouse/keyboard interaction, network casting or visual acceptance. Those remain for user-facing UI acceptance. No GS binary was inspected or executed for this feature. Git publication and Library external transfer remain paused.
