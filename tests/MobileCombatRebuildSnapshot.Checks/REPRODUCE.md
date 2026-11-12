# Reproduction instructions, not execution evidence

All commands below are documented only and have **not run**. Use .NET8 SDK. No packages or actual Client/Godot assembly are referenced. These portable projects do not reproduce an unrecorded result or establish full Client integration.

From repository root, candidate:

```sh
dotnet run --project tests/MobileCombatRebuildSnapshot.Checks/MobileCombatRebuildSnapshot.Checks.csproj
```

Before-change project source expected-gap, separately:

```sh
dotnet run --project tests/MobileCombatRebuildSnapshot.Checks/BeforeChange/BeforeChangeRebuildSnapshot.Checks.csproj -- --baseline-negative
```

Their build/intermediate directories are separate. The default project links the current production file; the expected-gap project links the immutable copy under `source/`. Verify `SOURCE-IDENTITY.json` and run the read-only `validate.py` first. If production has changed since this candidate, do not relabel that different source as this recorded result.

The separately approved bounded compiler window used direct pinned csc, SDK 8.0.428 and framework 8.0.34. Both exact source variants were compiled, raw new PE/PDB and their complete embedded sources were verified, then each CLI produced exact expected stdout. Four stages exited zero. The portable commands above have still not run. The before-change expected-gap must not be combined with the 26 candidate assertions into a misleading single production-pass count.

Managed actual review and the separate complete Client compile-only review are accepted. The complete build used the verified NPC candidate plus this cache change, not a claimed current remote. The later fixed publication-base relation is now verified for caa26e19 in PUBLICATION-BASE.json, with the same tested graph plus this sole cache delta. This does not reclassify the historical run as a remote-commit execution; a different later base requires revalidation. Keep failures and scope limitations. No native or server validation is implied by either portable command.
