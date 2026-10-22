# Source combat data binding A0

This checkpoint adds one read-only sidecar, not playable combat. It requires the source-world server foundation at commit `bcbdc4c84ab1f262e07f5d823cc4302f752a4a0f`. The production file and original 432-check test program are byte-for-byte copies of the measured A0 source package.

## Bound data and limits

Eight original `settings/npcs.txt` scalar inputs are retained with their physical column, raw spelling, signed domain, native template offset, attribute identifier and source-evidence labels:

| Column | Input | Signed domain | Template offset | Attribute |
| --- | --- | --- | --- | --- |
| 3 | Defense element, not camp | int8 | 0x4c | 0x9b |
| 4 | Attack element, not NPC kind | int8 | 0x4d | 0x9c |
| 13 | Hit input, not a proven probability | int16 | 0x60 | 0x2a |
| 15 | Dodge input | int16 | 0x64 | 0x30 |
| 19 | Physical defense | int16 | 0x72 | 0x1b |
| 20 | Physical defense percent-named input | int16 | 0x74 | 0x9e |
| 21 | Internal defense | int16 | 0x76 | 0x1a |
| 22 | Internal defense percent-named input | int16 | 0x78 | 0x9d |

The percent-named columns do not establish a damage formula. All 54 original cells are retained as source metadata, but this is not a claim that 54 gameplay fields are connected. The loader/initializer addresses and disassembly line labels identify the source investigation; the disassembly files and original executable are not bundled or executed by this small test package.

The factory requires the byte-exact, pinned 699,994-byte full table as a witness. It checks the original physical row, headers, trailing empty column, row bytes excluding CRLF and native key hash. A caller cannot replace the input with a self-hashed invented row. The binding uses no special monster name, prototype, model, 1183/144/540 or fallback mapping. It has its own versioned identity without changing existing source/template/wire identities, and does not retain mutable caller arrays.

Integer parsing is an explicit NEW rule: ASCII `[+-]?[0-9]+`, signed int8/int16 limits, no whitespace, empty value, overflow, native truncation or implicit default. Positive signs and leading zeroes remain in raw metadata. This strictness is not a claim of identical native parser behavior.

`Activatable`, `NativeAttributeWrites`, `BasicDamage`, `SkillDamage`, `AI`, `Drops` and `Respawn` are always false. Nothing is connected to damage, native memory, an actor, a world target or the online entrypoint. The map envelope used by the tests is synthetic zero-sort routing, not a real GS105 map or original GS execution. No old-save compatibility is promised.

## Three distinct verification records

- Original package: 432 assertions, small-project build with zero warnings/errors, using prebuilt Shared/Catalog/Files/Pak assemblies. The production and Program source bytes are preserved here.
- Independent original-source review: 393,919 assertions, including 393,728 exhaustive signed parser values, plus 121 Python digest checks. These review tools are not bundled or rerun by this package. Several generic rows were checked; not every one of the 4,952 source rows is claimed bindable.
- Relocated, pinned-baseline harness: the new relative-path project and Python driver were actually built and executed again, with the unchanged 432 assertions passing and zero warnings/errors. This is a separate run, not a relabeling of either original result. See `VALIDATION.json` for identities.

No full Shared, Host or Client build, client GUI, exported EXE, gameplay fight or original GS run is claimed for this checkpoint.

## Reproduce the measured baseline, not arbitrary product builds

The supplied driver has one deliberately restricted mode: compile the linked production file into the test executable and reference an older Shared assembly that does **not** already contain A0. It needs Python 3, .NET 8 and the four prebuilt assemblies identified in `tests/SourceCombatDataBinding/INPUT_PINS.json`. The binary files themselves are not included. The two existing visual JSON configurations are reused from the parent repository, rather than duplicated as new fixtures.

From a checkout, with the original measured assembly set available in one directory:

```sh
python3 tests/SourceCombatDataBinding/run-tests.py \
  --dotnet /path/to/dotnet \
  --baseline-binaries /path/to/measured-parent-assemblies \
  --output /path/to/new-external-result-directory
```

The output directory must not already exist and must be outside the checkout and assembly directory. It retains the small build, logs and results; it is not release source. The project has no package feeds and does not build product project references. The driver's historical `PASS_PORTABLE_A0` result label means this restricted path-relocation run only, not unconditional portability.

The recorded DLL SHA values identify this measured baseline, **not** a requirement that all user environments produce identical DLLs. Different paths, SDK versions or rebuilds may produce different binary hashes. Such builds need a separately recorded dependency identity and a fresh validation run. Do not bypass the current pins and call that the same measured run.

In particular, if a newly built Shared already contains A0, do not use this source-link project: that would duplicate the class. A reference-only validation project is needed, with explicit access/test coverage for the internal parser and a new run. That second mode is not implemented or claimed tested here. Building the current product and immediately running this frozen baseline harness is therefore not an unconditional one-command workflow.
