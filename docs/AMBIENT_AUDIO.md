# Original map ambient audio

The five supported source scenes contain 75 serialized AudioSource components with valid clips. Their original parameters, complete raw AudioSource records, hierarchy state, hierarchical world matrices and clip provenance are now preserved in `client/assets/audio/maps/<mapId>.json`.

| Map | Sources | Enabled and hierarchy-active | Play on awake | Original loops |
|---|---:|---:|---:|---:|
| 10009_quanzhoufubei | 11 | 11 | 11 | 0 |
| 10027_wudujiao | 12 | 12 | 12 | 0 |
| 10039_bianjingfunan | 15 | 15 | 15 | 1 |
| 10041_xinghuacun | 17 | 17 | 17 | 1 |
| 10086_yanmenguan | 20 | 20 | 20 | 2 |
| Total | 75 | 75 | 75 | 4 |

All 75 have source volume 1, pitch 1, no source mute, constant spatial blend 1, and linear rolloff. Their source ranges are 0.5–1 for minimum distance and 1.5–10 for maximum distance. The 71 non-looping emitters play once on map entry, as serialized. They are not changed into recurring ambience or triggered again merely because the player enters audible range. The four original looping emitters are two waterfall sources and two campfire sources.

The eight referenced unchanged clips are `niao_ming.ogg` (39 sources), `wa_ming.ogg` (12), `feng_ming.ogg` (8), `liu_shui.ogg` (7), `pu_bu.ogg` (4), `xiao_huo.ogg` (3), `shui_di.ogg` (1), and `diao_ming.ogg` (1). Extraction resolves clip GUIDs to actual source paths, uses the existing audio manifest's explicit `sourceAliases`, and verifies source bytes, delivered bytes and manifest SHA-256 all match. It creates no substitute audio, additional clip copies, or re-encodings. Existing audio manifests remain untouched.

Source pin: `10997606fbcb870f23762487239e6a5fa9f7db72`. Original scenes are under [Assets/AssetUse/Scene](https://github.com/balbalbal-tech/jianxia2/tree/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/AssetUse/Scene). Each map payload includes its exact source path and scene SHA-256; every clip has GUID, source path, source hash, delivered path and delivered hash. Inactive/disabled/non-play-on-awake components are retained by the converter and skipped by playback; none occur among these 75, and those branches are covered by parser fixtures.

## Runtime API

`Jianxia2.Client.World.MapAmbientAudio : Node` is independent of GameAudio, Main, and MapLoader:

```csharp
var ambient = new MapAmbientAudio();
AddChild(ambient);
ambient.SetMuted(userMuted);
ambient.LoadMap(mapId); // Once per map entry, not every state snapshot.
ambient.UpdateListener(localPlayerWorldPosition); // On local-player updates.
ambient.SetMuted(userMuted); // Same preference as music/combat.
ambient.StopAudio(); // Before leaving the world, disconnect or shutdown.
```

`LoadMap(uint)` first stops and disposes the previous map, then starts only sources that are enabled, active through every ancestor, have a verified clip and have play-on-awake enabled. Loading a map with no ambient JSON clears any previous voices and remains silent. Reloading the same map intentionally restarts its map-entry playback. New players initially have zero gain until `UpdateListener` supplies a position. Static emitters run their original timelines even while beyond hearing range.

`UpdateListener(Vector3)` takes Godot coordinates. Emitter positions preserve the full source hierarchy's translation, quaternion rotation and scale and convert Unity `(X,Y,Z)` to Godot `(X,Y,-Z)`. Distance attenuation uses only X/Z relative to the player's ground position. It deliberately excludes the map's artificial render-depth Y and source decorative height. This is an engine adaptation, not exact Unity listener acoustics.

For the 75 real sources, gain is `sourceVolume * clamp(1 - (distance-min)/(max-min), 0, 1)`, with full gain at/below minimum distance. Source and global mute set gain to zero without pausing, restarting or replaying completed one-shots. The sound remains centered; Unity Doppler, spatializer plugins, stereo pan/spread, reverb zones, mixer groups and bypass flags are preserved as metadata but not simulated. They do not influence the chosen player-ground attenuation. Constant spatial blend is respected; curve data is retained. The runtime also has Hermite custom-rolloff and logarithmic fallback paths, but these are not used by the 75 source emitters and are not claimed as exact Unity acoustic parity. Weighted tangents are preserved in metadata but not evaluated. The source's positive pitch values are retained; the defensive runtime range is 0.01–4.

Each voice owns its AudioStreamOggVorbis resource loaded from the original raw OGG bytes. Loop mutation cannot affect music, combat or another voice. `StopAudio()` stops playback, detaches the stream, frees its player, disposes its owned stream and clears listener state; it is idempotent and also runs on exit-tree. Global mute preference survives map switches. On application shutdown, allow approximately 0.25 seconds after StopAudio before quitting so Godot’s audio thread can release stopped playback instances; node and stream ownership is cleared immediately. Failed loads dispose both completed voices and any pending player/stream before propagating the error. These clips must be included as raw files in PCK exports; this module does not rely on shared imported audio resources.

## Reproduction and verification

From `target`:

```sh
python tools/convert_ambient_audio.py --source ../source/jianxia2 --audio-root client/assets/audio
python tools/convert_ambient_audio.py --self-test
```

The parser test includes a nested parent with rotation and scale application, expected source and converted world positions, inactive ancestor, disabled component, play-on-awake gate, volume/pitch/mute/loop retention, attenuation-curve retention, explicit alias resolution and rejection of a tampered delivered clip. Extraction validates all 75 real clip references and hashes.

The portable native probe ships under `tests/AmbientAudioProbe`. From any working directory, run its script; it resolves repository inputs relative to itself:

```sh
DOTNET=/path/to/dotnet GODOT_BIN=/path/to/Godot_mono python tests/AmbientAudioProbe/run.py
```

When both executables are on PATH, `python tests/AmbientAudioProbe/run.py` is sufficient. Godot.NET SDK 4.6.3 and .NET 8 must already be installed. For a non-default package cache, also set `NUGET_PACKAGES=/path/to/installed/nuget/packages`. The runner uses an offline NuGet configuration and does not download or install tools/packages.

The runner stages only the five map JSONs, eight referenced unchanged OGGs, probe scene/project/harness and two synthetic edge fixtures in a unique ignored `tests/AmbientAudioProbe/.runs/<run>/` directory. It links the production MapAmbientAudio.cs for compilation without modifying it. Generated Godot/.NET state, logs, synthetic maps and user data all remain inside that disposable output directory. It prints the directory and writes `build.log`, `runtime.log`, `inputs-before.json` and a top-level `result.json`. No source checkout, running game, server, GUI, microphone, real output device or loopback recording is required.

The probe forces `--headless --audio-driver Dummy`, verifies all 75 native OGG streams have positive decoded duration, checks original loops/pitch and positions, near/mid/far gains, ignored render Y, mute/unmute timelines, mute survival across map changes, old-node release, no-emitter maps, repeated StopAudio, source mute, inactive/disabled/non-play-on-awake gates, malformed partial-load cleanup and exit-tree cleanup. It waits 0.25 seconds for mixer release before quitting. A native warning/error, missing success marker, failed assertion, timeout or production-input hash drift fails the runner.

The packaged probe was run successfully with Godot.NET 4.6.3/.NET 8.0.425: 75 source emitters, 694 assertions, eight staged clips and 14 unchanged production input hashes. The final build and native logs contained no warnings/errors. The earlier converter/native evidence remains in `client/assets/audio/maps/validation.json`; new probe results live in the ignored run directory and do not rewrite frozen production evidence.


No listening test or production GUI test was performed by this worker. Main/GameAudio integration and any PCK export inclusion remain the integrating caller's responsibility. This restores the serialized environmental emitters only; it does not claim all original spatial acoustics, scripted ambience scheduling or original client behavior are reproduced.
