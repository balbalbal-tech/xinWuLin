# Expansion source research: declarations are not playable resources

Read-only research found no verified additional map ready to open under the current rules. This package changes no product, assets, navigation policy or map admission.

The configured 189 maps split into 29 native, 2 explicit road experiments, 150 without exact scene keys in the pinned Unity Scene directory, and 8 remaining scene-conversion failures. This is a bounded repository finding, not proof that no source exists elsewhere.

A separate pinned `balbalbal-tech/jx2Res` repository contains an actual byte/hash-verified Addressables catalog with 193 scene locations. Each of the 189 configured resource keys uniquely declares an exact scene location. However, the complete 6,374-entry repository tree has only **44 scene-bundle leaves**. Each of the 150 NotConverted maps has a declared scene-bundle basename absent from that tree. The eight failed-scene leaves exist but their actual bundle objects have not been materialized: LFS pointers are not bundle payloads.

`catalog-and-leaf-summary.json` preserves the per-map declared scene/bundle path and allowlisted repository leaf metadata. The 189 unique declarations, 150 absent scene-bundle basenames and 44 scene leaves were independently recomputed from the frozen catalog/tree. `unmaterialized-object-pins.json` records the known map-516 scene and resource registry pointer declarations; their OIDs/sizes identify wanted payloads, not obtained bytes. No access/download URLs, headers, tokens, original scenes, catalog body, executable assemblies or bundle contents are published.

Map 516 is only a small research target: its scene still lacks 11 dependency GUIDs including native navigation, five sprites and five animator controllers. Authentic payload recovery must be followed by dependency/GUID/navigation/version verification and independent conversion/admission testing. Audio basename matches in an install-time asset pack do not establish runtime remapping. No guessed mesh, fake floor, renamed asset or new road substitution is authorized by this evidence.

The offline decoder uses a saved UPM 1.21.21 serialization-format reference, not a proven game package version. Key/bucket/entry index and byte bounds were checked; extra-data/dependency-hash semantics, payload availability and original version equivalence were not established. No Unity/game/original DLL/Lua/GS execution was used for this catalog research.

**There is no claim that 189 maps are playable or that a 32nd map is ready.** The existing 31-map runtime evidence remains separate; renderer acceptance is not inferred from source declarations. The unresolved requirement is authentic LFS payload materialization and complete dependency/native-navigation/version closure.
