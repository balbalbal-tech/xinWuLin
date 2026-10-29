# Native source-model QA

This is an opt-in test project, not game startup, a population whitelist, or a save migrator. It requires Godot 4.6.3 Mono, .NET 8 and the **actual built Client DLL directory**, including its exact Shared and two protocol assemblies. It never compiles product source into the probe.

Prepare outside the repository into a fresh directory:

```
python prepare.py --repository <repository-root> --client-dll-directory <actual-bin-directory> --output <fresh-private-directory> --case npc
```

Use `--case multi` for the independent multi-skin case. In that directory:

```
dotnet build ConfiguredSourceNpcNativeQa.csproj -p:ClientDllDirectory=<actual-bin-directory>
Godot --headless --path .
```

Use the matching Mono executable, not standard non-Mono Godot. For automated runs, retain bounded time/output/RSS, private HOME/XDG directories and owned-child cleanup. An exit code alone is insufficient: compare every ordered check label, require the exact terminal result, reject ERROR/WARNING/SCRIPT ERROR/Exception output, and verify all four copied DLLs against `assembly-pins.json` before and after execution. The probes additionally report loaded Client/Shared names, versions and MVIDs against their actual on-disk PE metadata and pinned bytes. These are **test reproducibility checks**, not new production hash or length gates.

## Distinct scopes

* `npc`: 633 original passive-owner assertions plus a separate 15 NoBody assertions. Includes actual Mount/Pick/Clear on an **unloaded coordinate-projection MapLoader**, not a loaded map or navigation proof. The first 15 NPC model libraries contain only original idle clips.
* `multi`: original 125 raw Actor assertions over nine models/26 skins/25 clips, followed by a separate 99 actual production Verify/Bind/Has owner assertions (three Monster and six passive NPC owners). NPC 10250 retains its original two skins, rigid mesh and five-clip library while owner playback is restricted to idle.

Non-loop animation may naturally stop only at a sampled time at or beyond its actual length; every earlier sampled key must still be playing the correct clip. Source-driven pose variation and finite meshes remain required. No epsilon, synthetic looping or invented clips.

NoBody uses original prototype 900 (model0/scale0) with synthetic presentation rows on maps 1 and 170. The original population contains no such instance; this does not claim a server spawn. Model rows in the owner tests are real retained source rows, not production eligibility lists.

This project does not prove Windows startup, full-map rendering, pixel-exact appearance, navigation, server combat or AI. Native test outcomes and exact assembly identities are recorded separately in the release QA; source compilation alone is not a native PASS.
