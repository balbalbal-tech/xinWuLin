# Current NEW configured equipment combat: real program entry

Default is OFF on both ends. This enables protocol support and permits the existing strict server approval to be used; it does not grant equipment, authorize arbitrary accounts, or replace the trusted grant operation. Only the already exercised root endurance profile is admitted by this entry delta. Ordinary root-combat/field profiles are not newly enabled.

## Server executable

Keep the complete existing, working root-endurance launch arguments and add:

`--configured-equipment-combat-admission /absolute/configured-equipment-combat-YOUR-TEST/admission.json`

The normal `Program.cs -> BusinessEntry.RunAsync -> BusinessServerOptions.ConfiguredWeaponCombatAdmissionPath` path now forwards it. The strict mobile argument parser recognizes this single optional key. Missing value, relative path, duplicate flag, imports and a non-endurance profile fail closed. Omit the argument to leave the capability off. The help output describes it.

The save directory must already exist, have basename beginning `configured-equipment-combat-`, contain a valid current root world, and contain the admission file directly inside that directory. Symlink ancestry and oversized/malformed/unknown/duplicate JSON fields are rejected by the unchanged strict admission implementation. Invalid approval is checked before save preparation, Store opening, or listening.

Start an isolated root-endurance world normally first, create only the explicitly approved test account and character using normal game flows, and stop the server. A trusted operator then writes this private approval JSON using the real approved identifiers, never a wildcard or guessed user identity. Its fields are `Version: 1`, `Enabled: true`, absolute `SaveDirectory`, nonempty `AllowedAccounts`, `AllowedCharacters`, `AllowedTemplates`, and optional `AllowedSources`. Account ownership, current world/catalog, template/source identities and count bounds are checked. Never include passwords or tokens. This repository contains no live account allowlist or automatic grant command.

The existing template key and source hashes must be taken from the current trusted equipment catalog/registry. Full source registry changes are installed before process startup. Supporting a source offer does not grant or cast without the separate actual session approval.

## Godot editor or exported game

Keep the complete existing working mobile root-endurance arguments and append after Godot's `--` separator:

`--configured-equipment-combat true`

Alternatively enable the exported `BusinessMain.ConfiguredEquipmentCombatEnabled` boolean in the launch scene. It defaults to false. Explicit CLI `false` overrides a true scene setting. The flag accepts only lowercase `true` or `false`; duplicate/malformed values fail. The mobile world, repeated, equipment-crossmap, multicorner and root-endurance prerequisites remain mandatory. This is not permission to cast or grant.

`ConfigureWorldProfile` validates the launch selection before client creation. The ordinary `CreateMobileClient` factory passes it to `EnableConfiguredWeaponCombat`, including reconnect-created clients; normal authentication preflight/commit and failure clearing remain unchanged.

## Evidence and final runtime gate

`tests/ConfiguredEquipmentLaunch` compiles the actual BusinessEntry and strict profile-parser source against already built Host dependencies, plus the shared launch parser. Sixteen checks pass: defaults, explicit values/export override, unsupported profile, duplicates/missing/relative arguments, import rejection, real strict profile parsing, real BusinessEntry admission failure before disk mutation/listening. It neither constructs BusinessServer manually nor treats constructor-only testing as normal startup evidence.

Run the small test with repository root and a fresh private output directory as its two arguments. It generates only malformed synthetic approval JSON and never copies an account save. CS0436 is suppressed solely because the source-linked production entry/parser also exist in the referenced prebuilt Host assembly.

Final integrated Program/Host and Godot entry smoke tests still require the rebuilt integrated binaries. No GUI interaction has been claimed. The frozen 31-file V3 implementation and the earlier catalog45/world53 results are not changed by this delta; current46/world56 combined acceptance is owned by the integrated test gate.
