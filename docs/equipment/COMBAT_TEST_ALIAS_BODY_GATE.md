# NEW alias body applicability

This does not activate any new equipment. The active configured selection remains unchanged. Alias metadata registration alone grants no item.

## Authority

The Host uses the persisted Adventure player and first requires `AdventureInitialPolicy.ProfileValid`. It then maps only the exact supported appearance/gender pair to the same presentation body as the client: `(1011, male) -> 1`, `(10212, female) -> 2`. This is a presentation mapping, not an inference from GS Sex, sect, or original body data. Unknown or mismatched profiles are rejected for aliases. The alias's explicit `SupportedBodies` list then decides eligibility. Definitions without an alias retain their prior behavior.

The verified chain is AdventureView's stored Adventure AppearanceId/Gender binding -> AdventureAvatarAssets.Model -> model path -> SourceEquippedLocomotion.Body. Relevant audited Git blobs:

- AdventureView.cs: 4b151a7e8afbbc54a9e300b01265453413622f4e
- AdventureAvatarAssets.cs: b72e91951e4f21784d55c1010c5b22d6315784d9
- TrainingAssets.cs: 9579ef8dcfbcead9f9631267c4f06a5d84c5a2e3 (male model is `res://assets/characters/player_unity_1011.gltf`)
- AdventureInitialPolicy.cs: 2aa86847881739be4a787d9d80ecbc7085557d43
- AdventurePlayerState.cs: 6018a5bc4f03f732c4b00a4f60309b6073960a7d

Female model is `res://assets/characters/player_unity_10212.gltf`. SourceEquippedLocomotion maps those exact model paths to 1 and 2. No SourceSex-to-Body conversion is used.

## Host enforcement

Configured batch and single-item grants fail before mutation if any selected definition is incompatible. The menu reports that same refusal. Equipping checks again. View.CanEquip reflects it. ValidatePlayer revalidates each persisted owned item, and EquippedStats refuses incompatible aliases rather than applying their stats. Original source stats, old receipt identities, capacity limits, and item capability classification are unchanged. The current body1-only candidate is still not selected or issued.

## Validation boundary

Prepared C# tests use the actual parsed, source-verified but inactive candidate registry, with the same production eligibility and revalidation functions. Cases cover male body1, female body2, mismatched/unknown pairs, serialized profile corruption, and unchanged existing nonalias definitions. This is not an active inventory/Store fixture and does not claim a successful alias grant/save/load gameplay scenario. C# tests and game acceptance have not been run. Static source wiring and a finite profile/body model are checked separately.
