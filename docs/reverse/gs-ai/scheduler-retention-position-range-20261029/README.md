# Retained target, position and current range: isolated source composition

The recovered C# composition passed 45 scenarios / 163 assertions in 3.516 seconds, 0 warnings and errors, without executing original GS or a Host. The exact result is in evidence/expected-result.json. The first portable attempt passed only the local research layout; its gs-work dependencies did not exist remotely. This corrected docs/reverse layout was then separately built and executed: 45 scenarios / 163 assertions PASS in 3.419 seconds, 0 warnings / 0 errors; all 47 staged files and frozen inputs remained byte-identical. The whole output JSON (including scenario order) matched the expected result, and both child processes/groups and serialization locks finished cleanly. All 37 linked C# sources and two data files were fetched at remote commit 7bc15f5c73b78eaed01f1576f8f46f016a97bc07, checked by Git blob SHA1 and SHA256, and matched byte-for-byte before preparing these links.

A single Backing and its live canonical Actor is used by scheduler/retention, original position conversion and original CurrentRange/Mode0/slot20/slot18/nested modifier. 37 existing recovered C# files are linked directly by repository-relative paths, not rewritten or replaced by numeric stubs. Four local test/adapter sources compose them. The project needs its sibling source packages, not just this directory. Empty NuGet config and disabled ancestor props/targets/packages are explicit.

```sh
dotnet run --project docs/reverse/gs-ai/scheduler-retention-position-range-20261029/tests/RetentionPositionRangeCheck.csproj -c Release
```

Invalid targets follow original RegionUID/pool/action/flags/predicate and clear writes. Default tests preserve Required Position/Range boundaries; opt-in tests bind existing recovered Position and CurrentRange on the same bytes. Far target still throws RequiredApproach; near target still throws RequiredConsumer. No accepted movement, attack, navigation, skill cast or production AI is claimed.

Constructor/member/table/skill/map bytes are explicit controlled fixture setup, not native allocation/lifecycle recovery. Position fixed-point coordinates and range numbers are not Unity units. Distance/x87/libm, ApproachPoint, randomness, original consumer and real world storage joins remain required. The opt-in booleans are NEW test selectors, not recovered native fields. No original executable or emulator is used.

Failure history is retained: first canonical build CS0649 was fixed by explicit null callback/Distance initialization (no warning suppression). First range test incorrectly expected187 for nested modifier(25,50); original CC214E proves25+100*150/100=175. 187 is separately tested for the subsequent CurrentRange extraattr50% on125. No recovered algorithm changed to match a test.

## Original-source boundaries and evidence

- Original GS SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` (26,589,960 bytes); read statically only, never executed or emulated.
- Position wrapper `5FFC8A..5FFD12` and implementation `6D99D0..6D9A8B` retain signed fixed-point and two fresh region-pointer reads.
- Slot20 `CC214E..CC21CE` 128-byte SHA256 `5eda7faef21e88c8b3a526107cc9a906ae14d7360cae0e9dbd3c25909a7ad44f`: original multiplication/division precedes final additive modifier. This independently explains 175; a later CurrentRange extraattr layer separately explains 187.
- Repository dependencies are existing `docs/reverse/gs-ai` sources, not uncommitted workspace `gs-work` paths. All 39 files were individually fetched at the exact source commit above and verified using Git blob SHA1, SHA256 and byte count. This package adds nine files, including the machine-readable verification receipt.
- The test-only callback and Distance fields explicitly initialize to null to satisfy warnings-as-errors; this does not make missing native operations succeed.

From the repository root with the .NET 8 SDK, the command above performs an offline, package-free build and runs the exact pure checks. All sibling source packages referenced by the project must be present. No original binary is required to run this C# regression; independently reproducing original instruction evidence requires the exact binary named above. This project is not linked to production server/client projects.
