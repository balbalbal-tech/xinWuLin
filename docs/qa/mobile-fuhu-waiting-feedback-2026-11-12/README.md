# NEW Fuhu on-demand waiting explanation

Reviewed source base: `708fee99f910df336de670d3f05785e980ef4661`, tree `5096fb76cd14d8017f0b6429770e169f6d127268`.

Publication parent: `048c2bd4b2a208c2d3bcde71c71cc93e6b9fd5db`, tree `71245742a65b23baba4c4fb2b366ae3aadc9704b`. The intervening fourteen added map tests/QA files change no production source and require no repeated build.

## User-visible change

A positive-duration Fuhu 193 chant can reach local zero while still awaiting a server stage. The existing tooltip, skills panel and gray-slot explanation now append “伏虎气功：读条计时结束，等待服务器阶段确认。” only when the snapshot is ready, not active, has nonzero serial/instance, has positive duration and zero remaining time, and no active RootChant takes priority. This is NEW explanatory text, not original-client parity.

This is an on-demand explanation, not an automatically visible permanent waiting label or Castbar layout change. Error/Unknown/Loading/not-ready and active RootChant retain priority. The original five-second warning remains unchanged. Zero-duration casts do not acquire an expired-chant claim. No cast, cost, cooldown, target identity, authority, network, skill 39/42 or gameplay rule is changed. Original 11046 L1 ProgressStage/UiSpecial remain unknown; missing values are not treated as zero. The existing 633/0/433/0 timing mapping is untouched.

## Two separate actual scopes

- **Controlled CPU20:** a2 direct csc exit 0, run exit 0, ordered 20 CHECK lines and PASS20, zero warnings/errors. 4.732 seconds; peak sampled owned-process-plus-supervisor RSS 188,796,928 bytes. Eight fresh source/PDB documents and all eight embedded sources, three fixed historical production modules plus twenty framework modules and the fixture were verified. Actual scope/object retirement is covered; ownership/capability/life/clock are controlled. Supplied not-ready/RootChant inputs are not the actual five-second Tick or RootChant getter.
- **Combined full Client compile only:** separate offline restore 0/build 0, zero warnings/errors. 122.242 seconds; peak sampled RSS 3,085,520,896 bytes. 1,864 exact copied inputs, four new PE/PDB pairs, 1,531 Client compile documents plus 2,480 generated/embedded C# documents. Both modified files and inherited NPC View checksum are present in the actual Client PDB. All analyzers/Godot generators remain enabled. No application assembly was executed in this build window.

The narrow fixture does not prove full 197/2435 dispatch, Pump, UI visibility, actual RootChant getter, Main, Auth/Directory/Store/Host/socket, Actor or FX. The full build adds type/integration coverage, not those runtime claims. Simple assembly name plus exact SHA/MVID were checked in the loaded snapshot; no claim is made of comparing complete version/culture/token FullName strings.

## Preserved first-attempt failure

The a1 fixture failed compilation with one CS1537, zero warnings, no run and zero business assertions. Its redundant global MobilePacket alias conflicted with the alias already in the complete production FuhuTiming source. The separately reviewed a2 removed only that global alias. The other seven test sources, both production files, inputs and twenty expectations did not change. A1-COMPILE.log and A1-A2.diff preserve the failure/correction; it is not recast as a production failure or passing run.

## Identity and evidence

SOURCE-IDENTITY.json records exact old blobs/new hashes and the official advance chain. The source candidate started at bc30; later tests/docs did not alter these targets. The combined build inherits the NPC View published at 4e90, and 4e90 to 708 adds fourteen tests/QA files only. This does not claim every file in the repository was built.

FULLCLIENT-INPUT-MANIFEST.json is the unchanged 1,864-entry input inventory. FULLCLIENT-ARTIFACTS.json retains the full PE/PDB/source/generated/embedded metadata report with paths normalized, not binaries. BUILD-IDENTITY.json includes the actual commands, build templates, environments, narrow reference identities and SDK pins. Logs retain diagnostic text with machine path prefixes replaced. Original byte lengths/hashes are recorded separately. RESULT.json retains actual exit codes, resource observations, independent three-scan/PID-start disappearance/lock-release evidence and raw report hashes. Later metadata review allocated-byte counts grew as evidence files were added; the original run receipt is not rewritten.

## Recovery and unexecuted portable recipe

The test runner under tests/MobileFuhuWaitingFeedback.Checks is an unexecuted portable functional recipe. Its prerequisites and limitations are stated there. It requires the exact old production DLL/PDB references and does not substitute this new fullClient DLL.

For a separate full-client rebuild, materialize the 1,864 relative files at `fullclient-output/project`, verify all hashes, then add the three templates in BUILD-IDENTITY.json (`Directory.Build.props`, `Directory.Build.targets`, `global.json`). The recorded NuGet.Config points to the historical private offline package source. In another workspace, recover the same package bytes and adapt only that location in a new explicit manifest; do not claim original input identity after changing it. Keep the complete analyzers/Godot generator set, SDK 8.0.428/runtime 8.0.34, serial build, no shared compiler, private HOME/TMP/XDG, and the recorded GC/resource budget. The two normalized restore/build commands are the historical commands, not a new runtime authorization. A new bounded supervisor/window and independent cleanup are required before reproduction. Stop if any required source/package is missing; do not download or run an unreviewed replacement.

No full-client portable recipe was executed during publication preparation. This package contains no binaries, private approval material or machine access links. Source checks and metadata verification do not count as another SDK run.
