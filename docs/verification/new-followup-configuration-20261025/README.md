# Five bounded configuration repairs: parent integration

This packet connects or hardens existing **NEW reconstruction consumers**. It does not restore original gameplay, add task/skill/item admission, activate configured medicine, or migrate existing saves.

## Captured parent evidence

- Base publication: `0a964ff05df506f11c0f8ecdcd187c79885427a8` (the map bundle identity contract is already published separately).
- Actual Host build: **0 warnings / 0 errors**. DLL `50e418f9897a2f9f4ffeeaf66a29d5f9eef90d653092edb35636c4bafed595b0`; PDB `4b6caa3d4c39d5ee80555953a46493f6003f1250eb366d69b7142edca601c58f`.
- **686 source documents / 0 mismatches**. Against the corrected GS35 Host `086c7375661d0f4d46824e91efcfc28ffbad6c13015f494ad61e967a10785305`, exactly nine existing Host documents changed and two helpers were added. The eleven selected source hashes match frozen inputs and the captured PDB. Other historical Host document hashes and Host embedded resources match.
- Recorded **AssemblyRef name/version identities** match; this is **not** equality of referenced DLL bytes. The new build includes the published `shared/New_MapBundleIdentityContract.cs`; no claim is made that its Shared DLL is byte-identical to the earlier build.
- Actual preflight build: **0 / 0**. All **89 lines** are byte-identical to corrected V15, SHA-256 `6ed68f8272383c6bc56206c6aa068fdaf595dc99f375983b6eef0ca3b5f74e4f`. The [dated result](preflight.v15.20261025.jsonl) is unchanged. None of the eleven production files overlaps V15's 84 reviewed source pins; no historical locks or attributes are changed.

The [parent integrity record](parent-integrity.json) lists exact manifests, preimages, proof fingerprints, selected source hashes and evidence boundaries. Unchanged V15 output does not newly execute these service paths.

## Existing consumers and intentional differences

| Repair | Real consumer boundary | Preserved scope |
|---|---|---|
| [Medicine request binding](../../item-configuration/configured-medicine-request-binding/README.md) | The only supply caller passes the requested definition digest into Stage. Stage compares it to its own single captured Active descriptor before capacity, allocation or mutation. | Durable replay and earlier gates remain first. Stable profiles retain output; a changed profile now fails closed. This is not global hot-reload atomicity. |
| [Task bounded configuration read](../../task-configuration/bounded-config-read/README.md) | One stream and one Length observation control a bounded allocation, ReadExactly and EOF probe. | Stable bytes/identity and admission remain; observed growth or truncation is a named error. Same-length rewrite atomicity and complete path-race safety are not claimed. |
| [NPC / CombatTest target range](../../combat-test-new-target-range/README.md) | Two live/replay main-target predicates share an optional, finite, narrowing-only clamp policy. | Null preserves complete old JSON/hash and default double arithmetic. Nonnull enters the existing rules identity. No original units, AI, area radius, navigation or skill admission is inferred. |
| [Medicine duplicate fields](../../item-configuration/medicine-json-unique-fields/README.md) | Two typed indexes and archived policy JSON reject recursive decoded-name duplicates using Ordinal comparison; policy SHA checking remains first. | Three shipped configuration byte hashes and typed outputs remain. Duplicate last-key-wins input now fails. Existing medicine size-precheck races are not fixed by this change. |
| [MobileV2 task variable upper bound](../../task-configuration/mobile-v2-variable-int32/README.md) | A single terminal predicate adds `> int.MaxValue` to the prior negative-value rejection. | This intersects MobileV2's existing nonnegative domain with the unchanged general signed-Int32 save domain. Other modes, admission, action order and intermediate values later reset remain unchanged. |

## Verification levels

Historical focused results remain component evidence, not execution of the newly compiled Host:

- Medicine request: pure helper match/mismatch and captured-descriptor checks; no Stage or grant. Medicine duplicate fields: five ambiguity examples, escaped-name/case semantics and three default configuration byte/typed-output comparisons.
- Task bounded reader: six size boundaries, controlled-stream growth/truncation, and three catalog parity snapshots. The old actual reader returned 4,000,000 bytes during the preserved private-file reproduction; no new race stress was run for this assembly.
- NPC target range: 28 configuration, serialization and pure arithmetic checks. The two source callsites were verified by inverse diff; no combat or replay service was executed.
- MobileV2: four predicate boundaries, supported NEW Tv action compilation and pure arithmetic/JSON checks. The actual changed service partials compiled, but its methods were not called. The one-line inverse edit restores its exact preimage.

The historical Host `469107...` is retained only for earlier component dependencies and the old-reader reproduction. It is not the accepted corrected GS35 baseline and is not the new Host `50e418...`; no GS35 service was exercised by those components. The medicine supplements make checker paths reusable, but their argument/path adaptations were **not rebuilt or executed**. Their explicit evidence records preserve that limitation.

Frozen worker documentation may still say parent integration is pending. This dated report resolves **actual compile, PDB and V15 integration only**, without upgrading component results into service or gameplay validation.

No new tests/builds, supply/grant, task accept/finish, combat/RNG/replay service, user-save mutation, original GS/Lua, Host entry point, listener, renderer or broad gameplay validation was performed by this assembly. Git publication and remote preimage verification remain separate.
