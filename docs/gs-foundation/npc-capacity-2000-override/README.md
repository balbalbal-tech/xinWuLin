# Deployment override MaxNpcCount=2000 / original package60000

This opt-in self-written-server configuration profile supplies a complete `game_setting.ini` at the original fixed virtual path **\settings\game_setting.ini**. It is a deployment override, not a modified original GS package, an automatic startup change or a completed runtime-capacity acceptance.

## Exact artifact and provenance

- Profile: `server/config/gs-npc-capacity-2000/settings/game_setting.ini`
- Binding/receipt manifest: `server/config/gs-npc-capacity-2000/profile.json`
- Original `settings_s.pak`:3,532,496 bytes, SHA256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`
- Original member ID0x69c6b8e1:141 bytes, SHA256 `d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264`, MaxNpcCount60000
- Full deployment profile:140 bytes, SHA256 **1eca4abab64e1807227cb9affee0115f5ea140b5075deab78d6cdd3667069fa8**, MaxNpcCount2000

Only the ASCII span `MaxNpcCount=60000` changes to `MaxNpcCount=2000`; removing one digit makes the complete file140 bytes. Every other original byte, line order, field spelling and CRLF is retained. No original PAK or extracted unmodified member is included in the payload.

The original `[ServerConfig] MaxPlayerCount=1800` remains1800. A two-line INI containing only the NPC key would replace the whole selected file and incorrectly send other getters to defaults, including Player1200. The test checks the entire expected byte sequence and all seven other pertinent getter status/value pairs, including the original file's `MaxMissileCount` spelling and the source getter's different `MaxMissleCount` spelling.

## Explicit integration

The profile is not implicitly loaded by the current server. The integration owner must explicitly read this ordinary, non-secret profile and bind its complete bytes through `Recovered_LooseMemoryFile` using the fixed virtual path and source label`self-server-explicit-npc-capacity-2000`, alongside the existing original mounted archive. Then call the published `Recovered_ConfigNpcPool.Recovered_InitializeFromFileSource`.

The unchanged FileSource's loose-first selection reports **LooseMemory**, the explicit profile SourceId, raw requested-path hex, profile length/hash and no package file ID. It does not relabel the override as original PAK content. Removing that explicit binding leaves the original package's60000 effective. No virtual path is converted to an implicit host lookup, and this profile adds no command-line default, CWD change, file discovery or silent global overwrite.

## Source dimensions and present boundary

MaxNpcCount2000 means **2000 source index slots**, signed stride200 and10 blocks. Each block reserves local0, so there are10 reserved slots and **1990 usable indices**. The eagerly constructed first block requests **199 actual NPC roots**. This profile does not describe2000 simultaneously usable NPC indices.

The profile test intentionally uses the existing explicit eight-root audit policy. The real config reader obtains2000, all seven original getters complete, and the actual cold-factory gate reports`NewRejectedBeforeConstruction` for the199-root first block. It constructs neither a shortened block nor dummy NPCs. Reading the override and observing that precise rejection do not establish199-root or1990-root runtime capacity.

Compact-storage construction, full-capacity reserve/recycle/boundary behavior, memory measurement and running-server integration are separate acceptance work. `runtimeCapacityVerified=false` and`serverAutomaticallyActivated=false` remain in the manifest. The test retains an explicit audit limit so its boundary assertion remains meaningful if a future independent compact policy supports larger populations.

## Reproduce

Use the existing official .NET8 SDK with the local original settings archive:

```sh
export DOTNET=/path/to/existing/dotnet
export GS_SETTINGS_PAK=/explicit/path/settings_s.pak
# Only needed when running the isolated staging tree
export GS_FOUNDATION_REPO=/path/to/published/baseline
bash tests/GsFoundation.NpcCapacity2000Override/run-tests.sh
```

The runner copies only the required C#/project dependency graph to its own runtime, then independently builds/tests Debug and Release. It neither runs original GS/Lua nor downloads tools. Assertions cover complete-byte preservation, exact member/package/profile hashes, field values/statuses, unchanged source PAK after testing, immutable loose ownership, actual fixed-path selection and the real current-capacity refusal. No existing assertion source or production C# file is modified.

`files.txt` is the exact publication whitelist. Dependency pins, test outputs and acceptance limits are under`evidence/`; no research data, original archive or build runtime belongs in the payload.
