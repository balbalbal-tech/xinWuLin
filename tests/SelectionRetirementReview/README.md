# Selection retirement client review

Pure actual client reducer + actual shared protocol codec; no Godot/Main, TCP or filesystem factory in this suite. Build the current shared project first, then run this project. Defaults link repository client sources and `shared/bin/Debug/net8.0/Jianxia2.Shared.dll`; external staged inputs may be selected by `BusinessSourceDirectory`, `UiSourceDirectory`, and `SharedAssemblyPath` MSBuild properties. Rebuild after switching source roots.

The shared selection-retirement optional Auth contract is required. The UI's own name/creator/selector contracts are linked from the same client source root. No complete Client assembly is referenced, so these source types are not duplicated against Client.dll.

Thirty assertions cover exact old wire scope, unknown Select both before/after prepared selection response, no proof/multiple Auth still locked, malformed/scope proof failures, unchanged directory continuity, CreateUnknown isolation, late transport replies, duplicate proof, known rejection and partial-write uncertainty.

Negative control: rebuild identical test program against pre-retirement client reducer/wire sources and the same new Shared DLL. It must fail first assertion (no retirement hint) rather than report a pass. This is a missing-behavior demonstration, not expected runtime behavior after integration.

Existing 71-case Named lobby codec/read-retirement test was also rebuilt against these two sources and the same Shared DLL. No default launcher or actual world entry has been validated by this pure suite.
