# SourceIcons independent checkpoint

Production changes only `client/UI/SourceIcons.cs`. The fixture calls this real
production file and uses nine original repository assets. It has its own project
and never replaces the formal client's project.godot or csproj.

## Coverage

- Both original manifests, all 440 icon keys, six shared native base textures,
  and 44 padded icons.
- Every original PNG crop versus actual AtlasTexture.GetImage bytes, with
  separate Region/Margin/FilterClip/size checks. These are decoded crop-pixel
  checks; headless does not establish rendered screen pixels.
- Shared static icons and bases survive two consumers' two-frame retirement.
- The legacy PNG/crop path works after temporary Image disposal.
- Loaded DLL MVID, disk DLL/portable PDB association, and source document hashes
  match the canonical production and fixture source bytes actually compiled.

## Requirements

Use Linux x86_64, Python 3.9+, official .NET SDK 8.0.425, and Godot 4.6.3 Mono.
Exact executable, compiler, Godot assembly and package hashes are recorded in
TOOLCHAIN_BINDINGS.json. Restore uses only the official Godot distribution's
local GodotSharp/Tools/nupkgs directory. No synthetic Godot assemblies are used.
Run this fixture without concurrent builds or Godot tests on the same machine.
The local runner prevents concurrent invocation in the same prepared directory;
it does not coordinate other projects or machines.

## Prepare without running an SDK

    python3 tests/SourceIconsCheckpoint/prepare_checkpoint.py \
      --repository-root "$REPOSITORY" --work-directory "$FRESH_WORK_DIRECTORY" \
      --dotnet "$DOTNET_EXECUTABLE" --godot "$GODOT_MONO_EXECUTABLE"

The work directory must be nonexistent and outside the repository. Preparation
verifies source, templates, original assets and toolchain before staging them.
It never downloads, builds or invokes Godot, and never modifies the checkout.

Git Windows/autocrlf text checkouts are supported by preparation: only files
explicitly marked as text accept either exact canonical bytes or CRLF-to-LF
bytes that match the expected size, SHA256 and Git blob hash exactly. All other
changes fail. PNGs and other binaries are never normalized. Canonical bytes are
written only to the independent staging tree. Preparation records checkout and
canonical hashes separately; later PDB checks bind staging bytes, not an assumed
byte-identical checkout. No Git attributes or autocrlf setting is changed.

The preparation regression test uses the actual source and nine original assets:

    python3 tests/SourceIconsCheckpoint/test_prepare.py \
      --repository-root "$REPOSITORY" --work-root "$FRESH_TEST_DIRECTORY" \
      --dotnet "$DOTNET_EXECUTABLE" --godot "$GODOT_MONO_EXECUTABLE"

It verifies LF and CRLF positive cases, unchanged checkouts, canonical output,
and rejection of non-newline source changes and binary newline changes. It runs
Python preparation only. It does not establish SDK or runtime acceptance.

## Run the independent checkpoint

Review the generated SOURCE_BINDINGS.json and runner hash, then run:

    python3 "$FRESH_WORK_DIRECTORY/run_source_icons_checks.py" run-001 \
      "$DOTNET_EXECUTABLE" "$GODOT_MONO_EXECUTABLE"

The runner freezes its inputs, uses isolated writable HOME/XDG directories,
one .NET processor and serial compilation, and waits 30 seconds between owned
process groups. Resource gates are 4 GiB startup / 2 GiB runtime system memory
available, 3 GiB owned RSS, 1064 MiB startup / 1 GiB runtime disk available,
180 seconds per step, and 768 MiB headless managed heap. On failure it stops only
its own recorded process identities and records release. No forced GC is used.

Success requires a new build and headless exit 0, all fixture assertions, actual
source/PDB bindings, and no matching live owned process. Local logs and release
records are produced under the prepared directory; do not publish raw machine
paths or process metadata. The sanitized initial-independent-validation.json
records an earlier independent producer's 3,556 passing checks and its prior
startup failure before any checks. That result does not certify a new packaging
run, the full client, rendered screen pixels, or an old/new process-RSS A/B test.
