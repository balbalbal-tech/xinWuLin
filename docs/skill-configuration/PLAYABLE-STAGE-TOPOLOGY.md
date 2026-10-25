# Fixed-equivalent playable-stage registration

`PlayableStageConfiguration` replaces skill-ID routing switches in the existing `PlayableSkillRegistry` with a separate sealed configuration. It is consumed by the real whole-cast, mixed-cast, rabbit, practice and replay callers; this is not a query-only catalog. The reader itself is metadata-only and publishes no callbacks, performs no reflection-based dispatch, and accesses no source provider during initialization.

## What is configuration, and what remains code

The resource declares exactly four existing root registrations, ten stages, presentation IDs, row-provider selectors, clock selectors and profile-admission selectors. Code binds closed enums to the already-existing Luohan, Jiaye, Wenshu and Fuhu readers. Source arithmetic and data rows, ownership checks, resource charging, RNG, target fences, scheduling algorithms, transactions and receipt construction remain code and are unchanged.

- Roots remain ordered 35, 36, 46, 39; stages remain ordered 35/177/178, 36/179/180, 46, 39/184/185.
- Only roots 35/36 have Child and Clock routes; only stages 177/179 are IsChild. Membership never implies dispatch admission.
- Presentation is nonzero only when root equals stage and the root is registered.
- Unknown Row still falls through to JiayeSource.Row, preserving its exact error. Unknown ChildAdmitted still returns true; existing callers separately validate provenance.
- Unknown Child, Clock and RootOfStage retain their original errors. Provider-level domains, profile null behavior and null clock values remain unchanged.
- `Owned` and the entire JiayeSource class are byte-identical. No skills, learned levels, child stages or new clocks are granted.

The resource is pinned by SHA-256 `fd9d33e8ccb98bb77b311095959750eeceecb148f6d88611fc56155599ee2fa2`. The reader checks bounded bytes/depth, exact fields, duplicate IDs/keys, closed enums, root/stage relationships, order through the full byte seal, and a private input snapshot. A structurally valid but changed resource is rejected before a registry is published. This is deliberate fixed equivalence, not arbitrary config hot-reload.

The existing Type1 execution resource and seal are untouched. Its seal participates in persisted world policy identity, so this routing extraction uses a separate resource and does not add any new hash to existing receipts or world identities.

## Verification

The actual Host project and real dependency closure at base `981497ecf0e353b2b16397281d8ef0e8dd996418`, overlaid with the skill, task and NPC policy changes, compiled with zero warnings/errors. Portable-PDB verification matched all 618 compiled source documents to actual files. All 52 embedded resources were inspected; the three new policy resources match their exact declared hashes. No source stubs or older DLL substitutions were used.

The durable integrity tool compiles against the actual Host. Its oracle is the frozen original registry from Git blob `833b9c0fba54c86937384a33617033d7a4dd653d`, with only the class name changed. It performs configuration queries, not casts or gameplay:

```sh
dotnet run --project tools/playable-stage-integrity/PlayableStageIntegrity.csproj -c Release -- <repository-root>
```

Query parity passed 16,912,830 comparisons over all 2,895 master IDs plus six unknown/extreme representatives, all root/stage pairs in that set, supported and invalid levels, every admission-flag combination, null profiles and null clock values. This is not an assertion that all 2^32 integer inputs were enumerated. Sixteen malformed or unsealed profiles were rejected. Input-snapshot isolation and actual embedded-resource identity also passed.

No ownership scenario, cast, RNG, damage resolution, original Lua/GS execution, Host entry point, listener, default launch or user desktop was run. Compile and schema/query integrity do not constitute gameplay testing.

## Shared project integration

The coordinated Host project edit contains exactly three additive resource entries: PlayableStages.Topology, CombatTestMonster.FieldPolicy and StarterStory.CurrentAdmissionPolicy. The NPC and task code/resources are owned by their respective manifests; this skill manifest does not duplicate them. The shared project fragment must publish atomically with, or after, those exact resource files. All existing project entries remain unchanged.
