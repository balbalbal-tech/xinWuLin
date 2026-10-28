# Frozen follow-on GS AI recovery (Phases2–7)

This is an **incremental analysis/source package**, not production server code.
It depends on the unchanged frozen Phase1 manifest
`2c8142668bf12f985d4f4b3964a12f991a7c3534c35e7121a88a909d796d50e4`.
`publication-map.json` lists256 changed/new payload files and90 unchanged files
reused from Phase1. `payload/manifest.json` is the complete materialized manifest.
Root `manifest.json` pins this frozen package, excluding itself.

## What is newly recovered

1. Five-entry command consumption/clearing/rejection → native move/action and
   skill-object execution; queued skill requests are not successful casts.
2. Original skill/template loading, ID conversion sites and native wire fields.
3. Missile-candidate notification → current AI event → target selection;
   three-entry weighted hit ledger, cleanup and its distinct180/270-frame rules.
4. Attribute writes, native effect receiver/source sampling, separate LCG and
   libc RNG boundaries, and bounded ordinary-effect write/record endpoints.
5. Exact same-commit701 script/199 missile resources and their native field
   binding; factor X=100 is not damage100. The small cc214e adjustment and
   local lookup are recovered, with native container contents left unknown.

Read `payload/source-map-phase7.json` for the current index. The prose
`PHASE2.md`…`PHASE7.md` and readable `RECOVERED_*.pseudo.cpp` files deliberately
preserve unknown native callees. The C# files implement pure leaves only.

The byte evidence covers198 complete bounded FDE spans/157301 bytes and13
small slices/3348 bytes (overlap included), **not198 semantically complete
functions**.558258 isolated pure C# assertions passed. Five original config
files match fixed Git blobs; conditional20-level arithmetic was checked without
Lua execution. No original GS/APK/Lua/native RNG, Host, engine, debugger or
emulator was run. No production AI is changed or connected.

## Materialize safely, then verify

Do not run writing verifiers directly in either frozen package. Use a temporary
new output directory; the materializer checks the base and complete resulting
file list and refuses an existing output directory. For an immutable manifest
check without making a copy, use:

```
python3 materialize_review.py --base ../phase1 --verify-only
```

For an actual temporary review copy (adjust paths to the published directories):

```
python3 materialize_review.py --base ../phase1 --output /tmp/gs-ai-review
export GS_AI_INPUT_DIR=/path/to/separately-authorized-native-inputs
python3 /tmp/gs-ai-review/verify_evidence.py
python3 /tmp/gs-ai-review/verify_phase2.py
python3 /tmp/gs-ai-review/verify_phase3.py
python3 /tmp/gs-ai-review/verify_phase4.py
python3 /tmp/gs-ai-review/verify_phase5.py
python3 /tmp/gs-ai-review/verify_phase6.py
python3 /tmp/gs-ai-review/verify_phase7.py
dotnet build /tmp/gs-ai-review/tests/ScalarCheck.csproj --configfile /tmp/gs-ai-review/tests/NuGet.Config -c Release -m:1 -p:UseSharedCompilation=false
dotnet /tmp/gs-ai-review/tests/bin/Release/net8.0/ScalarCheck.dll
```

Native inputs are **not** bundled: `derived.data`, `SO2GameSvrD.data`,
`frames.txt`, `static-unpack-original.json.transport.json`. Python3 standard
library and existing GNU readelf/objdump/c++filt are needed; pure tests use an
existing.NET8 SDK with cleared NuGet sources. No script fetches inputs or
installs tools. Older phase maps preserve their historical cut counts; new
native verification sees all198 materialized FDE evidence files.

For source/config verification, pass the five separately authorized original
files explicitly; do not use a similarly named Lua or Unity asset instead:

```
python3 /tmp/gs-ai-review/verify_phase7_config.py --npc-script /input/npc-script.data --missles /input/missles.txt --skills /input/skills.txt --skill-functions /input/skillfunctions.lua --npcs /input/npcs.txt
```

Exact source paths/blobs and the UTF-8/base64→GBK byte-recovery caveat are in
`payload/PHASE7.md`. No full original tables, ELF, raw source transport, original
Lua files, runtime data, credentials, bin/obj/home or cache directories are
included here. Two historical absolute scratch input paths in the native
verification map are provenance only, not required reproduction locations.

## Still unproven

Current production AI remains self-written. Original build/deployment match,
GS701→Unity11971, native template hash→Unity2006–2009 and Unity AI567–570 joins
remain unknown. Same-commit co-presence is not successful runtime loading.
Original source attributes, container modifiers, later mitigation/callbacks
and final701 life loss are not recovered. Do not infer a full-original-AI port
or wire this analysis into production from a function name or test count.
