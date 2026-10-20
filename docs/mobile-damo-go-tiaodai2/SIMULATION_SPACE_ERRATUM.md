# Damo simulation-space terminology correction (2026-10-20)

The Unity serialized `moveWithTransform: 0` field means **Local**, not World. The frozen audit/README.md line23 phrase “existing world simulation” is incorrect. Do not use that phrase as a source fact.

Official historical Unity 2019.4 reference:
- https://raw.githubusercontent.com/Unity-Technologies/UnityCsReference/2019.4/Modules/ParticleSystemEditor/ParticleSystemModules/InitialModuleUI.cs line142 binds `m_SimulationSpace` to `moveWithTransform`.
- https://raw.githubusercontent.com/Unity-Technologies/UnityCsReference/2019.4/Modules/ParticleSystem/Managed/ParticleSystemEnums.cs lines154–160 defines Local=0, World=1, Custom=2.
Both were read on 2026-10-20. The same mapping was independently reported in current master by the weapon lane.

## Runtime impact in this bounded implementation

Damo's selected original SpellEffect null-target branch fixes the effect root at actual195 TargetPosition with identity rotation and isFollow:false. DamoGoEffect.Initialize and Apply preserve that frozen root; none of its admitted methods lets the root follow or rotate with an actor. The source child emitter transforms are constant. DamoGoSourceData.ParticlePosition composes captured root translation + fixed emitter position + rotated authored local velocity. Hexin composes the same captured translation + fixed emitter position with fixed emitter rotation and source size curves. Godot top-level mesh transforms are an explicit evaluation of those fixed local-to-world transforms, not an assertion that the source particle simulation enum is World.

For this immobile effect root the existing evaluation is equivalent to Local simulation. The native probe's actor move/turn checks prove the intentionally non-following root, not the Unity enum. No runtime transform correction is indicated for this fixed-root contract. If attachment/moving roots are added later, source Local simulation must be preserved; this implementation must not be generalized as World simulation.

The comment in DamoGoEffect.cs lines67–68 should therefore be read as “We write final world-space mesh transforms for source Local simulation under a fixed effect root.” Its current wording is imprecise but does not change behavior.

No frozen runtime file, asset, manifest or earlier test evidence was modified by this correction. The frozen16 manifest remains unchanged. This addendum supersedes the mistaken audit wording only.
