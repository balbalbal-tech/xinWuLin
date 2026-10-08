# Retained Unity witness import boundary

## Change

Only two production files are added, both empty `.gdignore` markers:

- `client/FemaleSource/Original/Assets/Resources/.gdignore`
- `client/StarterTrainingSource/FemaleAttack/Original/Assets/Resources/.gdignore`

Their exact scope is eight retained Unity YAML witnesses: `s_move_w1.anim`,
`s_stand1_w1.anim`, `act_j1_w1.anim`, the four `mod_w1_1010_0..3.prefab` files,
and `skeleton_w1.prefab`. `SCOPE.json` records every path, byte length, SHA256,
and original Git blob identity. No original file is edited, renamed or deleted.
No runtime logic, hash validator, renderer or security setting changes.

Godot interprets the `.anim` extension as its own resource format and emits six
binary-resource diagnostics when scanning these three Unity clips. Empty
`.gdignore` markers are the supported directory-level import boundary. They are
placed at `Resources`, leaving the rest of both source trees and every converted
runtime asset available. A negative control proved that per-file Keep metadata
alone still emits all six diagnostics for native `.anim` files.

## Consumers and deliberate export consequence

The original witnesses remain in the repository and loose filesystem. The
unchanged `FemaleSource/verify_and_rebuild.py` and
`StarterTrainingSource/FemaleAttack/rebuild.py` read exact source paths, validate
original hashes and rebuild the converted models byte-for-byte.

Production `SourceModelLoader`, `AdventureAvatarAssets` and
`StarterTrainingAssets` consume converted glTF/bin/PNG files under
`client/assets/characters`, outside both ignored directories. The reference audit
found no Godot runtime or export-time validator that needs the eight witnesses.

A standard Godot resource pack intentionally excludes these eight source-only
files. An include filter does not override `.gdignore`. This is a documented
packaging boundary, not a claim that the witnesses remain inside PCK files. If a
future runtime consumer needs any of them, revisit this boundary. The portable
verifier rejects new files added beneath either marker, changed witness bytes,
changed converted payloads, altered source-proof/runtime validators, and broader
ancestor ignores.

## Verification

Run the read-only scope regression from the repository root:

```sh
python3 docs/RetainedUnityWitnessImport/verify_scope.py
```

Or point an overlay copy at a separate integrated root with `--root /path/to/repo`.
The script launches no engine, converter, build or network operation. It preserves
and supplements existing hash validation rather than replacing it.

`ACCEPTANCE.json` summarizes the Linux Godot 4.6.3 validation:

- Fresh full-client resource import: zero warnings/errors
- All 4,905 preexisting source files and eight original witnesses byte-unchanged
- Original-byte/model checks: 60; unchanged retained female UI checks: 55
- Both source rebuilds reproduce the existing converted assets byte-for-byte
- Finite normal ZIP export entry sets differ by exactly the eight source-only witnesses
- All 15 tested runtime payloads keep their exact hashes in both exports
- ZIP-only and PCK-only runtime checks: 52 each, away from the source tree

The unchanged accepted C# assembly closure was reused after source identity
checks; no new C# build is claimed. Fresh resource import reused no asset cache.
The female UI check was headless with synthetic transport, not a new rendered or
live-TCP journey. Raw diagnostic logs and generated archives are not distributed
with this small source change.

For fresh engine-import regression, use a clean copy without an asset import
cache and run the project's existing Godot .NET import workflow. Both unchanged
source converters can also be rerun: run the training converter in a disposable
copy because it writes conversion outputs and reports, then compare against the
pinned runtime closure. Do not overwrite accepted source evidence to refresh a
failed checksum.

## Limits

This does not establish a standalone packaged game or Windows startup. The
baseline has no shipping export preset, and its unchanged C# model loader uses
System.IO with globalized loose files. The finite export fixtures used identical,
fixture-only Keep metadata for converted glTF/PNG and ordinary non-resource
filters to verify raw-byte FileAccess. No production import metadata or export
configuration was changed. Original GS parity is not claimed.

## Godot references

- [Ignoring specific folders](https://docs.godotengine.org/en/4.6/tutorials/best_practices/project_organization.html#ignoring-specific-folders)
- [FileAccess and raw-file export](https://docs.godotengine.org/en/4.6/classes/class_fileaccess.html)
- [Godot 4.6.3 filesystem scanner](https://github.com/godotengine/godot/blob/4.6.3-stable/editor/file_system/editor_file_system.cpp): `_can_import_file`, `_get_dependencies`, `_should_skip_directory`
- [Godot 4.6.3 resource loader](https://github.com/godotengine/godot/blob/4.6.3-stable/core/io/resource_loader.cpp): `get_dependencies`
- [Godot 4.6.3 exporter](https://github.com/godotengine/godot/blob/4.6.3-stable/editor/export/editor_export_platform.cpp): `_edit_files_with_filter`, `_export_find_resources`
