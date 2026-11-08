# Original jailer through the real client SourceModelLoader

Depends on `17a7011fe2def74f3c8340c4a004dc885e1db6ae`. This optional isolated resource package does not modify production assets, actor policy, map availability, server permissions or the unresolved original spawn heading.

## Concrete compatibility gap

The existing `SourceModelLoader` accepts texture URIs matching `textures/[0-9a-f]{16}.png`. The source-faithful jailer glTF export used 24-digit texture names, so direct use fails its existing path policy. The loader is not relaxed. `prepare.py` emits a fresh isolated asset root with the required source manifest and 16-digit SHA256-prefix texture names, checks prefix collisions, preserves PNG bytes and binary buffers exactly, and rewrites only image URIs. Reversing those URI edits must reconstruct the original JSON value exactly.

No model binaries are added again to Git. The package is reproducible from the existing verified test resources. The original 24-digit package is retained only inside the owned test stage as a rejection case.

## Real production-source probe

The small Godot C# project compiles the current `client/World/SourceModelLoader.cs` and `AssetFile.cs` directly, with no stub and no old Client DLL. PDB source checksums, PE/PDB binding and the loaded assembly MVID verify what actually ran. It does not build the whole Client or Host.

The probe verifies the unchanged loader rejects the original URI shape, loads the adapted body and static weapon, retains the 29 binds, 531/32 vertices and both 117-track clips, records the real loaded dependency-path closure, rejects wrong/incomplete closure and unregistered/escaping paths, creates independent instances on a cache hit, and releases cached templates without destroying still-live instances. The existing editable-asset policy is preserved: runtime closure verification checks paths/nonempty payloads, not historical fixed hashes. Byte digests here are preparation/source QA, not a new production acceptance gate.

This does not yet bind `ActorView` NPC ownership/idle-role policy, rename stand to idle, install an NPC in Main, apply source heading or grant prison access. The previously verified isolated socket/autoplay adapter remains a separate stage.

## Reproduction

Under the existing exclusive lock and unchanged guard, run `prepare.py --stage <fresh owned directory>` and `bash tests/Map518JailerClientLoader/run.sh <stage>`. The prepare step reserves the existing 2 GiB disk floor plus an import/build margin. The run uses the cloud toolchain, official process-local XDG directories, serialized build, and headless Godot. No display workaround is attempted.

## Recorded result

The isolated source build completed with **0 warnings and 0 errors**. The actual Godot probe passed **40 checks**, including the original-package rejection and adapted-package import/cache/closure checks. The combined prepare/build/engine run took **3.77 seconds**, exit 0, peak group RSS 328,532 KiB, with no guard trigger, engine error or resource-leak warning. This verifies the real source loader subset, not the full Client, ActorView or live Host integration.
