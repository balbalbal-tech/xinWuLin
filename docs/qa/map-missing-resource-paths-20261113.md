# Missing map resource paths: controlled validation, 2026-11-13

## Change
Only five custom FileNotFoundException Message expressions in `client/World/MapLoader.cs` append the same path already supplied as FileName. Conditions, exception types, FileName arguments, reads and control flow are unchanged. Road and ClientInputs are not modified.

Previously, a missing ground sidecar produced “Source ground colliders are missing”. It now produces, for example, “Source ground colliders are missing: res://assets/maps/map1/ground.json.gz”. The same improvement covers configured assets, map.json, navigation and rendering sidecars.

Main's recoverable receive-failure handler uses e.Message, prefixes it into the status text, and assigns the complete text to the tooltip. Explicit reconnect rereads inputs. These are checked source relationships, not an executed UI or retry.

## Recorded verification
The four offline compile/run stages completed on 2026-11-13 at 07:42:44–07:42:46 UTC, each exit 0; the runner reported 2.065 seconds and all four process groups closed. Both compiler logs and every stderr log are empty. Baseline/candidate stdout are 4,426/5,409 bytes.

Five exact throw sites × two paths (ordinary and Chinese/space-containing) produced ten rows per variant. The comparison accepted exactly twenty changed text cells: Message and the source-bound Diagnostic field for each row. Exception type, FileName, HResult (-2147024894), null InnerException and recovery classification were unchanged.

The source relationship is fixed to MapLoader blob `520974edb6db737ff2141e5913320a1b76973961` at `65ea64faefd4e3bbc92e4ffab2fffa49e6905d8a`. Reversing exactly the five message edits restores the entire baseline file. Tests, original logs, artifact identities and a prepare-only recipe are in [MapMissingResourcePathChecks](../../tests/MapMissingResourcePathChecks/README.md).

## Boundaries
The BCL fixture supplies the missing-resource branches and uses exact constructor statements plus the actual recovery predicate. It does not read, remove or repair assets. It does not compile/run full MapLoader, Godot or Main, execute retry or prove native cleanup. No async loading callback was present in the inspected synchronous loader chain; this check does not establish behavior of other loading systems. Longer displayed paths have not received visual-layout testing.
