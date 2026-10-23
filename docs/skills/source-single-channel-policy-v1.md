# Explicit source channel layouts

Adds optional per-body `ChannelBindings` rows: `Path`, `Kind`, `Disposition`, `Evidence`. Supported kinds are Position, Rotation, Scale. Dispositions are Bind, ExcludeUnsupportedMesh and UseBasePose. Each row requires provenance/reason text; paths are exact, never prefix filters. No skill-ID branches are added.

Omitting the field retains the existing complete-three-channel requirement. Present empty arrays, duplicate rows, unknown kinds/dispositions, missing evidence, undeclared source channels, configured channels absent from source, missing bound paths, ambiguous leaf identities and malformed keys are rejected. Every source track is decoded and every key validated before exclusions; excluded tracks remain in ExcludedSourceTracks with untouched original JSON. The full-source key extent and budget include exclusions.

The sampler permits absent source channels only when each is explicitly declared UseBasePose. Each must resolve to the trusted idle template with a finite, correctly typed key at time zero. These Godot-local base values are applied every sample, including the first, instead of inheriting previous skill poses. Missing base template channels, duplicates, source/base overlap and ambiguities are rejected. Source curves and keys are never synthesized or truncated. Existing animation owner/lease/cancellation behavior is unchanged.

Current 3 packaged profiles remain byte-for-byte unchanged and use the old default. This is the generic capability patch, not a claim that Shiduren is migrated: its old 136-to-128 prefix exclusion remains on its dedicated backend until an exact 136-row source manifest and profile provenance are migrated. No source assets were restored or fabricated.

Validation: 25 Python model cases and the 3 existing configuration layouts; no C# compilation, Godot run or in-game acceptance. Depends on playback-policy patch. Four production files plus this README and MANIFEST. SourceAnimation baseline was verified byte-for-byte against b761 GitHub blob 7ab86d38d4341a6a2be11f1ebed13f1e900fd4a9.

Source qualification: every Bind and UseBasePose row must belong to the reviewed full-path SourcePaths set, whose leaf names are globally unique. Raw Bind/Exclude channels match full source paths and kinds exactly. Imported Godot idle tracks expose leaf names; runtime uses that unique qualified leaf plus kind, not a claim that glTF preserves the full Unity source hierarchy. Missing or ambiguous bindings fail.

Revision 2: each declared SourcePath must have exactly one Position, Rotation and Scale non-excluded declaration, supplied either by original Bind data or an explicit trusted UseBasePose. Exclusions never fulfill that coverage. Missing one or two channels fails even if both original source and imported idle omit them. This closes stale-pose inheritance through simultaneous source/template omissions.
