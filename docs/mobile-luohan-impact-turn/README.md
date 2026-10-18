# Luohan confirmed-impact turning lifetime

## Confirmed difference

Original `HealthComponent.OnNetDamage` lines145/149 resets the selected `$hit` child and loaded effect to world identity once. `SfxMgr` calls the parent overload of `AddressableManager.Instantiate`; the returned effect remains attached to that source child. The original profile uses local particle simulation and the existing1.5-second lifetime. It does not prescribe a persistent identity world rotation.

Current `LuohanMeshImpact.Advance` incorrectly required the humanoid effect world basis to remain identity every frame. Turning the same current target rotates that exact parent, so a valid confirmed impact was immediately retired. The narrow correction retains the local identity pose, exact socket parent and zero offset, and requires a finite orthonormal positive unit world basis. Scale, reflection, shear, changed local pose and replacement parent remain rejected. No target/model admission or network receipt gate changes.

## Resource audit boundary

35's `client/SkillVisual/Source/luohan-unity.json` and the existing `client/assets/audio/{wtq,wscyt,dxmzA,lhq}.ogg` were missing only in the recovered cloud workspace. Exact bytes were fetched from the fixed official repository and verified by Git blob and SHA256. They already belong to the official project, so they are prerequisites outside this patch, not newly added FX resources.

36/38/39's actual profile/mesh/material texture references were present in the examined tree. This review found no demonstrated omitted shipping texture for these skills. 41's Go `sfx_sl_skr3014` and46's Hit `sfx_sl_skr2001_hit` still have explicitly unresolved Shape19 emission semantics; their present action/audio support must not be described as complete particle effects. This patch does not guess substitutes.

## Actual finite validation

Built the actual Godot client, then ran `res://QA/LuohanImpactTurnProbe.tscn` headless. The probe loads the original10019 target and Luohan texture/profile into real production nodes. It checks legal turns/translation, retained authored particle transforms and lifetime, plus scale/reflection/shear/local-pose/parent retirement. It evaluates the old predicate on the actual turned node, without claiming an old binary was executed. No six-skill/TCP matrix or rendered-pixel acceptance is part of this test.

Both actual Godot C# builds completed naturally with0 warnings/errors. The final headless scene completed18 checks with natural exit0, loading the original target, profile, mesh and texture. Four project files and943 actual source/configuration inputs, the5 candidate leaves and6 exact original resource prerequisites were checked before and after the final run with no drift.

The first headless run passed16 checks, then exited1 because the test incorrectly required a `retired:` diagnostic for a reparent operation. Godot invokes the existing `_ExitTree` immediately, retiring the effect and disposing particles before `Advance` can set that diagnostic. Only that test was corrected to require `Finished`, queued deletion and zero retained particles; the production implementation was unchanged throughout execution. The original failing log remains preserved. The final real-node checks include replacement-parent retirement and target detachment.

This establishes transform/lifetime behavior in real Godot nodes, not rendered-pixel, audio or live-server acceptance. The source Shape19 gap remains explicitly unresolved and did not block this separate35 correction.
