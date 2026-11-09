# Actual ActorView thin integration baseline

This fixture builds 249 actual production client sources, including all 46 ActorView source files, into its own Godot assembly. It has no Jianxia2.Client assembly reference, no stubs, and does not build Main or the full Client project. Source pins explicitly enumerate the closure. The preparation script's lexical expansion is only a candidate generator: the successful compiler and actual runtime are the closure evidence. No CS0436 suppression is used; final compilation has zero warnings.

Actual headless Godot mounted original monster_10001 through production SourceModelLoader/ActorView. Its real AnimationPlayer played idle/run/attack/hurt/death (130/130/126/126/126 tracks). The probe verifies one local ActorView PE definition, loaded module MVID against that PE, no old Client reference, and SHA256 PDB identity for all 46 production partials. Two Godot-generated documents are not production source documents.

This is NOT Main, network, V4 admission, protected-windup animation, render screenshot, or every model acceptance. It establishes a real independent Actor baseline for later work; no gameplay or animation production changes are included.

## Evidence

compile-01: actual source closure compiled successfully. baseline-01: Godot selected Debug while only Release existed; no probe ran, despite process exit 0. baseline-02: actual probe ran but Assembly.Location was empty under Godot's memory loading. baseline-03: identity probe counted two generated documents in addition to the 46 production documents. All failures remain locally preserved; their hashes and guards are recorded. baseline-04 passed after fixture-only corrections: explicit PE path + loaded MVID, exact production-document scope, and a local Debug symlink to the same Release output. Success additionally requires the PASS line, not merely exit 0.

Original shared runtime.lock and 120s / 1024MiB group / 768MiB process guard were retained. Final build+run: 8.54s, 643112KiB group, 477980KiB process, no guard failure. Resources and dependency DLLs are symlink references used read-only by this test workflow, not copies of large assets. Symlinks do not themselves enforce read-only permissions. donor-pins.json records the actual manifest/model/buffer/image and dependency sources, verified unchanged after the run. XDG directories are confined to this fixture. No editor import was used.

## Reproduction boundaries

Run prepare.py from this checkout to regenerate the explicit project and source pins. Use the existing cloud toolchain env and cached NuGet configuration. The assets symlink resolves to ../../client/assets. Release dependency DLL symlinks resolve to the exact donor-pins entries; Debug is a symlink to Release. Build with -c Release -m:1 -p:UseSharedCompilation=false. Run Godot headless at this project with workspace XDG directories and require `PASS actual ActorView` in its fresh log. Use fresh log names, preserve previous evidence, enforce the original lock/guard/2.25GiB startup check and the coordinated 20MiB fixture limit. Do not treat this as permission to retry the old full Client failure.

## Later same-intent extension

The original 46-source/249-closure results above are fixed to commit 93227dc. The current fixture is extended to 47 Actor files/250-source closure and an actual WindupProbe; its separate current evidence, isolated Shared output, authorized atlas materialization, and production isolated-model-root usage are documented in ../WindupPresentationIntegration/README.md. Historical donor/output hashes in this baseline's results.json remain historical, not current-output assertions. No original logs were removed.
