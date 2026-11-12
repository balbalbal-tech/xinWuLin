# NPC1267 real-Control reading fixture

This package publishes the exact five fixture C# originals from the successful cloud run, plus four-page source data (1,029B), native scene templates, strict log parser, and an **unexecuted portable reconstruction recipe**. It does not publish tools, binaries, fonts, caches, grants or absolute cloud execution paths. Eleven production dependencies are reused from the repository unchanged. All16 original source hashes are in `source-contract.json`; production blobs were individually fetched at commit8998c39a16b1411caba17552c303851740422fc3 and matched byte-for-byte.

The existing production View fix was already published in8cf18236. This package does not modify it. The fixture's checked int conversion for `NotificationApplicationFocusOut` is included exactly as compiled.

## Dependencies and scope

Use official Godot4.6.3 mono x86_64, .NET SDK8.0.428 with8.0.34 reference/runtime pack, the pinned Shared DLL/PDB, and the exact SimHei font. SHA256/length identities are in `source-contract.json`. Supply an existing matching font or existing asset extraction; no substitute/font conversion, download or9.7MB font copy is committed here. Shared's271-source/11-resource compile is an independent prerequisite; this fixture does not rebuild Host/Main or accept an arbitrary Shared assembly.

The observed component was16 original+41 generated=57 embedded source documents. A new directory/source identity resource changes compiler outputs, so the portable recipe does **not** promise the observed MVID or DLL/PDB hash. Its original16 source bytes must remain exact. Newly rebuilt PE/PDB/57-document closure and external identity contract must pass before native use. `AssemblyInfo.cs`, official generator, Debug Godot API and private InputIdentity are retained. `prepare.py` never launches anything; `bind_contract.py` reads PE/PDB metadata without loading CLR.

## Portable recipe (packaged, not executed)

Run from this directory. Set REPO, SDK, GODOT (distribution directory), SHARED (DLL/PDB directory), FONT, OUT (new absent directory) to your own canonical absolute paths. Do not reuse a consumed output directory. These are manual stages, not permission to bypass CI resource controls.

1. `python prepare.py --repo "$REPO" --sdk "$SDK" --godot "$GODOT" --shared "$SHARED" --font "$FONT" --out "$OUT"`
2. After reviewing generated paths and response file, compile once: `DOTNET_ROOT="$SDK" DOTNET_GCHeapHardLimit=10000000 DOTNET_PROCESSOR_COUNT=1 "$SDK/dotnet" exec "$SDK/sdk/8.0.428/Roslyn/bincore/csc.dll" @"$OUT/compile.rsp"`
3. `python bind_contract.py "$OUT"` prints the SHA256 of the new external contract. Review it; use that exact value as CONTRACT_SHA. There is no managed assembly load in this step.
4. In an exclusive, bounded native window: `DOTNET_ROOT="$SDK" DOTNET_ROLL_FORWARD=LatestPatch DOTNET_GCHeapHardLimit=10000000 DOTNET_PROCESSOR_COUNT=1 "$GODOT/Godot_v4.6.3-stable_mono_linux.x86_64" --headless --rendering-method dummy --rendering-driver dummy --path "$OUT/project" --log-file "$OUT/runtime/godot.log" res://Bootstrap.tscn -- --identity-contract "$OUT/loaded-contract.json" --identity-sha256 "$CONTRACT_SHA" > "$OUT/runtime/captured.log" 2>&1`
5. Require real native exit0, then call `verify_scene_log.verify_dual(captured_bytes,godot_log_bytes)` from Python. Both streams must be identical and each≤64KiB. Independently compare loaded receipt to the external contract and preserved module/assets/source hashes. Parser success alone is not native proof.

The commands above are a reconstruction recipe, **not the cloud supervisor**. They do not automatically enforce process/RSS/disk/cleanup limits. Apply an independently reviewed supervisor before execution. The actual cloud run had one engine only, no helper executable;60s work checkpoints/30s cleanup target, GC256MiB, sampled single512MiB/group640MiB, disk stop26MiB/final28MiB including external64KiB. No OS limits or permissions were changed. Preserve logs and failure evidence, stop on mismatch, never broaden allowlists or automatically retry.

LatestPatch is necessary: Disable previously prevented the official host requesting8.0.0 from using installed8.0.34. Minor/major roll-forward is not allowed. The loaded CoreLib must still match the exact8.0.34 hash/MVID contract. The fixture resizes the actual root viewport and verifies960×540 then1280×720 before interaction. It does not replace real PushInput/hit-test checks with EmitSignal.

## Quick packaging checks

`python verify_package.py --repo "$REPO"` verifies all16 fixed originals and page data without SDK/Godot. `python -m unittest test_scene_log` exercises33 synthetic parser tests. These checks are not eight native scene passes. See the QA document for the actual run and explicit limitations.
