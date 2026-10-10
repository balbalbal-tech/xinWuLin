# Isolated source-prefab lifetime checkpoint

This package prepares a small, separate Godot project for `client/UI/SourcePrefabView.cs`. It does not replace the client's normal project files. Both production files are existing repository dependencies; this package changes neither. `SourcePrefabView.cs` must match `b46d5186b72fc27be0ba56fd47451b925c72d72b22ac0700779142c5c7521638`; `SourceIcons.cs` must match the already-published `b0fa7f268f6abfa2bb6f8a6921d70d7e4e348702ef6e3dd5c3c6168ab23ae002` dependency.

## Acceptance status

The public layout was prepared from a CRLF checkout into canonical isolated source, freshly rebuilt with zero warnings/errors, and passed **29 style checks plus 141 exclusive-lifetime checks** on 2026-10-10. The actual producer binds the current `b46d5186…` renderer and `b0fa7f26…` SourceIcons dependency. Eight measured reopens after two warmups retained 3,264,632 bytes, below the unchanged 16 MiB gate; closed native objects returned to 1549. All owned processes exited with kernel ECHILD. These are new results, separate from the earlier different-dependency fixture. See `evidence/HEADLESS_ACCEPTANCE.json` for the exact scope. That post-execution evidence file is deliberately excluded from preparation and compile inputs.

A graphics-stage attempt was blocked before any Godot graphics QA by an environment AF_UNIX socket permission failure. There are zero accepted GLES checks. This checkpoint does not establish pixel rendering, live server interaction, full-client acceptance, or end-user UI completion.

## Inputs and requirements

- Linux x86-64 with Python 3.9+ and `/proc`; the guarded runner uses `fcntl` and Linux process identities.
- Official .NET SDK 8.0.425 and Godot 4.6.3 stable .NET Linux x86-64 distribution, including its local NuGet packages. Exact executable/compiler/package hashes are in `INPUT_BINDINGS.json`; no SDK binaries are included.
- A checkout containing this package, the five listed existing C# dependencies, and all thirteen original assets. These original assets are one complete form manifest, ten PNG textures and two fonts. They are existing repository content, not new replacements. Their exact size/SHA256/Git-blob identities are listed in `INPUT_BINDINGS.json`.
- A new work directory outside the checkout. Preparation rejects an existing destination and inherited MSBuild/global.json files. The runner needs at least 4 GiB available memory and 1,064 MiB free disk before each stage. Runtime floors are 2 GiB available memory and 1 GiB free disk; owned RSS is limited to 3 GiB. Each stage has a 180-second timeout and stages are separated by 30 seconds after process release.

`DOTNET` and `GODOT` below are absolute paths to the official executables. Preparation verifies bytes without executing them. Do not import the generated project through the Godot editor before running: uncached raw-image loading is an explicit positive control.

```sh
python3 tests/SourcePrefabLifetimeCheckpoint/prepare_checkpoint.py \
  --repository-root "$PWD" --work-directory /absolute/new-renderer-work \
  --dotnet "$DOTNET" --godot "$GODOT"

python3 /absolute/new-renderer-work/run_checkpoint.py \
  run-001 "$DOTNET" "$GODOT"
```

The second command rebuilds the isolated project, runs the 29-check style scene, then the 141-check complete-form ownership scene, stopping at the first failure. It only terminates processes belonging to its recorded session/descendant identities and refuses another runner on the same work directory. Process cleanup uses a verified local child-subreaper, continuously discovers late-fork descendants, preserves reaped Popen exit codes, and requires kernel ECHILD plus no live owned processes before reporting release. Local outputs include `SOURCE_BINDINGS.json`, preparation provenance, bounded-process logs, and `logs/run-001/RESULT.json` plus `PROCESS_RELEASE.json`. Run directories are unique and are never overwritten.

## Checkout line endings and source identity

Preparation accepts either the exact declared bytes or, only for explicitly allowlisted text, CRLF-to-LF normalization whose resulting length, SHA256 and Git-blob identity all exactly match. It writes canonical bytes into a separate stage and does not edit the checkout or require changing Git autocrlf settings. PNGs and fonts are binary and never normalized. Any other content change is rejected. PDB checks bind compiled **canonical staged source**, not necessarily the raw checkout bytes.

Run preparation-only regression tests with the real original assets:

```sh
python3 tests/SourcePrefabLifetimeCheckpoint/test_prepare.py \
  --repository-root "$PWD" --work-root /absolute/new-preparation-tests \
  --dotnet "$DOTNET" --godot "$GODOT"
```

This Python-only check exercises LF and CRLF checkouts, confirms all staged bytes and unchanged checkout files, and rejects changed source content and PNG newline mutation before creating a stage. It does not execute .NET or Godot and cannot establish runtime acceptance.

The same prepared work directory also contains a Python-only process-ownership regression:

```sh
python3 /absolute/new-renderer-work/test_process_ownership.py
```

It covers normal exit-code preservation, a late unobserved orphan, and a TERM-handler child that enters a new session. All 18 assertions require kernel-level child exhaustion on cleanup. It starts only its own short-lived Python fixtures; it does not execute an SDK. The test writes a unique `RESULT.json` beside itself and refuses to overwrite it.

## Runtime gates preserved

The complete original form is reopened twice for warmup and eight times for measurement. Native memory growth must stay within the original 16 MiB limit; closed native object counts must not accumulate. Debug-build and positive native-monitor controls prevent an unavailable monitor from appearing to pass.

The QA exercises the default-false exported-resource behavior, ten uncached original fallback textures, an actual ResourceLoader/GD.Load cached borrowed texture, cloned subtrees, an external texture replacement, and ExitTree followed by Predelete. Actual native IDs are observed through a scalar-only GDScript helper without recreating managed peers. Cleanup of the default-false control is limited to its explicitly retained, fixture-owned fallback exports and happens before the measured baseline. Borrowed/shared textures are never claimed or disposed by that cleanup. No forced GC is used.

The new producer must have matching runtime/disk MVIDs and PE-to-portable-PDB identity. The PDB must contain unique SHA256 document records for both the exact renderer (`b46d5186…`) and the current SourceIcons dependency (`b0fa7f26…`). Existing real utility sources and original resources remain hash-bound inputs; no behavioral stubs are substituted.
