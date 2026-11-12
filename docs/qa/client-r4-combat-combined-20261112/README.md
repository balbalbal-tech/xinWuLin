# R4 client plus cast-correlation correction: compile-only evidence

Offline restore and actual four-project Debug build both exited 0, with 0 warnings and 0 errors. This is new combined-input evidence, not the earlier R4 compilation or a reuse of the Host-only build. No game DLL, Main, _Ready, authentication, Host or Store entry point was executed. The Default1267 bridge remains disabled. Neither runtime gameplay nor full repository CI is established.

## Exact source scope

Start with the 1,863-input R4 reconstruction published in commit `55eea0b9feb9bb28258b8a19edbe00056e188f86`, at `tests/Default1267BridgeReadiness/RECOVERY.json` and `COMPILE-INPUTS.json`. This experiment changed exactly one input, `client/Networking/MobileBootstrap/MobileBootstrapClient.PracticeCastReply.cs`; the other 1,862 input bytes are unchanged. `SOURCE-CHANGE.json` records the required base and replacement SHA256; `source.patch` is the exact diff, not another production change request. The correction is published with the three-file correlation fix at `df7a8dfe`; only its client file was added to this compilation. The server changes belong to separate Host86 compilation evidence.

`INPUT-MANIFEST.json` identifies the complete tested 1,863 inputs. The full Client compilation selected 1,527 fixed source files plus three normal SDK-generated files, for 1,530 actual Compile inputs. All original analyzers and generators were retained. Godot emitted 2,480 observed generated files, 8,388,248 bytes, into project-specific directories outside all source roots.

## Actual artifact verification

`ARTIFACTS.json` contains four fresh DLL/PDB hashes, sizes and actual PE MVIDs. The Client PDB contains 4,010 documents: 1,530 SHA256 documents and 2,480 Godot-generated SHA1 documents. Actual source checksums and PE/PDB links were checked; the changed source SHA256 is bound in the Client PDB. Shared, WorldProtocol and AttributeProtocol respectively have 272, 34 and 5 SHA256 documents.

An initial read-only inspection mistakenly reused a Host-specific PDB parser that required SHA256 for every document. It rejected the legitimate Godot SHA1 document algorithm. This was not a compiler failure: restore/build had already exited 0. A subsequent raw metadata inspection checked both actual algorithms and all links. There was no SDK retry or source modification to obtain this result.

`RESULT.json` records 122.948 seconds, peak sampled process-tree RSS 3,275,026,432 bytes including the supervisor, 130,114,912 output bytes, and all 3,958 protected input identities unchanged. Each stage completed cleanup; independent checks observed three empty scans, original PID/start identities absent and the singleton lock reacquired/released. Hard cgroup capacity remained unknown. The two stdout files are complete path-normalized copies; `LOG-IDENTITIES.json` distinguishes original and published hashes. Original exec/poll records and raw logs remain retained separately. No binlog was requested.

## Recovery supplement (not executed)

Use the published R4 recovery recipe to restore exact Git sources and overlays into a fresh directory, then check the old SHA256 before applying `source.patch`. Verify this input manifest: 1,862 source/resource inputs must match and the one machine-local NuGet.Config must be regenerated for the chosen official local feed, not claimed byte-identical after relocation. Do not substitute an arbitrary latest checkout. The map/textures recovery limitations of the original R4 recipe still apply.

Use official SDK 8.0.428/runtime 8.0.34 and the pinned official local Godot 4.6.3 packages. Copy the supplied build observation props/targets and global.json into the fresh project location; generated output must stay outside project roots. Regenerate path-dependent files, including any editorconfig GodotProjectDirBase64, temporary response files and verifier/deployment plans. These instructions are a portability recipe, not an executed reproduction or a promise of byte-identical relocated binaries.

With private HOME/TMP/XDG/package paths and a NuGet.Config containing only that local feed, the actual command forms were:

```sh
dotnet restore "$PROJECT/client/Jianxia2.Client.csproj" --configfile "$PROJECT/NuGet.Config" --packages "$PACKAGES" --disable-parallel -p:NuGetAudit=false -p:UseSharedCompilation=false -m:1 -nr:false
# Only after restore exits 0:
dotnet build "$PROJECT/client/Jianxia2.Client.csproj" --no-restore -c Debug -p:UseSharedCompilation=false -p:NuGetAudit=false -m:1 -nr:false
```

The executed window used 300 seconds total, GC heap 4 GiB, sampled aggregate RSS 5.5 GiB including supervisor, 512 MiB output and 8 MiB logs; entry gates required at least 8 GiB visible available RAM and 2 GiB disk. A new attempt needs fresh outputs, fresh resource/identity checks and identity-bound process cleanup. This supplement does not authorize or perform another build, application execution or bridge enablement.
