# Explicit paired travel-result root option

Base d0fd05f7fc88736ff67398ffe001e8670931c84a, Start-ConfiguredWorld.ps1 blob5a9ae7ec83c66346a6d0dce26ef983a5065d8fbf. This adds one switch and one shared argument-pair append, retaining the published RootEntry and patrol-v2 changes. BAT files are unchanged.

Use `server.bat -TravelResult` and `client.bat -TravelResult` together, retaining identical existing ordinary directory/port/save options. The switch is absent/default-off; no startup setting is saved. It forwards `--new-travel-result NEW-ordinary-travel-result-v1` only when explicitly requested. This launch patch must be published with the matching end-to-end C# client/server feature, not independently.

The shared QuestArguments array feeds both server and client. Required CharacterDirectory, ManualLevel and All31Combat mirror the paired ordinary directory/lobby/manual C# consumers. Field V1–V4, player health/proactive, legacy Combat1202/Guide1203/SourceMotion, NativeOnly and generic talk/kill paths are rejected. Existing PreparedStrike guards remain unchanged. Source-contract and default1267 arguments are not exposed or forwarded by this launcher. No protocol permission, movement gate, save selection or ExecutionPolicy change is made.

Source comparison: travel-result-v1 candidate New_ConfiguredWorldEntry.cs rejects travel without characterDirectory/manual/all31 and rejects field/playerHealth/generic/family/composite/sourceContracts/default1267. New_ConfiguredWorldLaunchOptions.cs requires lobby/manual/all31, excludes fieldAi/playerHealth/combat/generic/sourceContracts. Both use the same protocol Option/Mode. These are source-review statements, not executed parsers.

2026-11-14: Python check_static.py exit0, checking actual text/forwarding and a truth table extracted from the switch restriction expression. No pwsh/powershell is available; no parser or Windows startup test was run, and no installation attempted. No BAT/PS launcher, Main/Auth/Store, native engine or network service was executed. Runtime negotiation/persistence/paired travel acceptance remain separate and unverified by this check.
