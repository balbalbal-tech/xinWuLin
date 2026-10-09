# GS35 / Unity11069 original hit audio

This additive presentation repair supplies the missing original `lhq.ogg` for the already published GS35 → Unity11069 compatibility mapping. It changes no skill ownership, HP, damage, resource costs, cooldowns, movement, quests or server protocol. No GS39 code is included.

## Source and NEW boundaries

- The retained Unity11069 row in `client/SkillVisual/Source/unity11069-cast-evidence.json` names `spellSoundCatalog=lhq`, with no `soundGo`. It is presentation evidence, not GS gameplay authority.
- Preferred original client `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`, `HealthComponent.cs:43–56,75–92`: every nonzero damage combat log for a creature/player enters `PlaySound`, which resolves that combat log's spell ID to its catalog. This code does **not** test for a GS root or child stage. It is not a once-per-cast or once-per-sound-name rule.
- Original `MuAudioController.prefab:8256–8287` at `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72` contains catalog `lhq`, one clip subitem, empty explicit clip/name, volume1, zero pitch/randomization/delay, and no loop. `AudioController.cs:1365–1367` supplies the catalog name for an empty clip name; `1587–1618` loads that named AudioClip. The byte-exact original audio is6582 bytes, stereo11000Hz,3968 final granule samples, duration0.3607272727s. Source metadata and hashes are in `SOURCE_MANIFEST.json`.
- The existing NEW adapter admits audio only when a positive authoritative root Damage receipt has its matching distinct Hurt receipt. Damage alone, Chant, Miss, snapshots and timers remain silent. This paired-Hurt seam is a port protocol adaptation; the original enters through `OnNetDamage` directly.
- Only source11069 has this binding. Logical GS177/178 children have no proved source presentation mapping and therefore do not borrow `lhq`. This restriction is a NEW explicit boundary, not an original rule that children are silent. GS36 continues its unchanged `jyt` binding.
- Original `AudioController.Play(audioID)` chooses a point one unit in front of the current listener rather than the defender's position. The port uses listener-local Godot `AudioStreamPlayer` on Master, volume0dB, pitch1, no loop. It adds no target-distance cutoff. The prefab retains a MinTimeBetweenPlayCalls=0.1 field, but the pinned AudioController.Play → _Play → PlayAudioItem path contains no read of that field: PlayAudioItem writes _lastPlayedTime and then chooses the subitem. The adapter therefore does not invent a catalog-name throttle. Native AudioToolkit category mixing, spatial filtering, pooling and all original category settings are not reproduced or claimed.

## Identity and lifecycle

The existing full cast/event/actor-generation and selection-epoch receipt checks remain authoritative. Each independently admitted root impact plays once, including a second valid root stage or a different cast/target; there is no name-based throttle. The server's current single-target cast protocol is unchanged. The test's two targets use separate legal casts and do not establish native multi-target combat support.

The sound and mesh reserve two slots atomically within the existing32-node presentation bound, matching the GS36 paired-node policy. At31 occupied nodes the whole new pair rejects without an event receipt or partial sound/effect. This reduces the number of concurrently admitted GS35 mesh+sound pairs to16 when no Chant is active; it does not change server acceptance.

Cancel, disconnect/page invalidation and actor retirement stop their owned sound immediately. New TreeExiting subscriptions also cover same-frame actor removal/reentry before the next Advance. Completion, cancellation and context retirement unsubscribe owners idempotently. Repeated Cancel/Advance/Prune/Invalidate and two same-frame actor exits are covered; the runner rejects any engine ERROR even if scene assertions pass. Natural stream completion frees the audio player. Lethal Hurt plays once; the subsequent Death receipt neither doubles nor cuts off that already-started sound.

The published49b path-based asset policy remains in force: a fixed safe path, bounded file size and actual Ogg decoding are required. Source hashes are checked by offline provenance tests and do not become runtime content gates. Missing or undecodable audio fails this presentation admission without substituting another sound. The mesh and audio are admitted together; a resource failure does not consume the receipt. No authentication or game-state authority is delegated to the audio module.

## Verification and reproduction

Requires the repository's existing .NET8/Godot4.6.3 Mono toolchain. The combined entry point is `bash scripts/check-luohan-hit-audio.sh "$FRESH_REPORT_DIRECTORY"`; it runs both static source checks, a normal analyzer-enabled build, and all three headless component suites. For the audio suite alone:

```sh
export DOTNET_GCHeapHardLimit=0x80000000
export DOTNET_gcServer=0
export XDG_DATA_HOME="$FRESH_OUTPUT/runtime-data"
mkdir -p "$XDG_DATA_HOME"
dotnet build client/Jianxia2.Client.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false
LUOHAN_HIT_AUDIO_OUTPUT="$FRESH_OUTPUT" "$GODOT_BIN" --headless --audio-driver Dummy --path client res://SkillVisual/QA/LuohanHitAudioAcceptance.tscn
```

`tools/verify_luohan_hit_audio.py` checks the shipped original audio bytes, Ogg structure, retained source row and original HealthComponent hash. It is static source validation, not an engine or server pass.

`VALIDATION.json` records actual executed commands, input/assembly identities, the failing published baseline, and final outcomes. The new suite uses synthetic admitted presentation events with the real production adapter, imported original actors, Ogg decoder and AudioStreamPlayers. Existing Luohan and GS36 component suites are separate regressions. Headless Dummy output proves decoding/playback lifecycle, not audible quality, raster appearance, native Unity parity or full TCP gameplay. No video or original GS executable is used.

The GS36 verifier now explicitly distinguishes current source from strict historical release bytes. Its default current mode recognizes only exact recorded49b published path-loader successors and this candidate-reviewed audio successor. The old freeze and historical reports remain unchanged. Use --gs35-baseline gs36-release to require the original frozen bytes; a known newer revision reports historical_gs36_version_mismatch rather than implying resource corruption. Unknown edits still fail. Current GS36 source/runtime checks are separately recorded. No old result is relabeled as newly verified.

## Existing test-contract drift repaired alongside audio

The package also updates existing test expectations to the already-published49b safe-path loading contract. This is test maintenance, not an unreported change to the production model/asset loader. The old Luohan component test expected a same-length glTF metadata edit and valid PNG trailing bytes to be rejected by historical hashes; current production deliberately accepts those valid local edits. The new test checks their successful real import/cache behavior, then separately rejects a parent-directory buffer URI, an external URI without fetching it, a truncated buffer and a malformed PNG. Original shipped files are never modified; these cases use an isolated temporary asset root. Both the old assertion's actual failure and the updated suite's outcome are retained with the audio before/after evidence.

## Observed environment and exit limitations

The final normal build succeeded with zero errors and two NU1900 warnings about the managed workspace's read-only vulnerability-data cache; analyzers were not disabled. Final audio 63, GS35 467 and GS36 628 assertions passed with zero Godot ERROR lines. Both normal GS36 runs emitted an ObjectDB shutdown warning. Three verbose observations (one before the final fix, two after) did not reproduce it and supplied no leaked-object type; verbose glTF stride warnings are also retained. This intermittent shutdown warning is not attributed to old production and is not claimed fixed. Clean GS36 exit is therefore not established. The candidate makes no GS36 cleanup change.
