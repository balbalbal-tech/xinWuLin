# Native mobile 3/4 execution evidence

Candidate: `/workspace/scratch/82170c2f696a/native-ping-candidate`.
SDK: `/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet`, .NET 8.0.425; full client uses Godot.NET.Sdk 4.6.3 from the existing official offline package folder. Lua/native and map dependencies are the existing isolated project test dependencies.

## Exact commands and identities

Run from the candidate directory. `env.sh` records environment variables. `run-test.sh`, `run-final.sh`, `resume-final.sh`, and `run-negative-controls.py` retain actual commands and arguments, including source root, fresh save paths and map fixture. The initial successful whole sequence was `bash run-final.sh`; execution was interrupted during ExportRelease, so its original incomplete log is retained and is not claimed as a pass.

The resumed successful client command was:

```sh
source env.sh
export DOTNET_ROOT=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425
export PATH="$DOTNET_ROOT:$PATH"
# At this point source/NuGet.Config was the offline Godot config installed by run-final.sh.
"$D" build source/client/Jianxia2.Client.csproj -c ExportRelease --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > logs/Godot-ExportRelease-resumed.log 2>&1
cp NuGet.console.Config source/NuGet.Config
bash resume-final.sh
```

Final Native fixture uses a local capture of the optional asynchronous JSON gate to avoid a test-only check/read race. This change occurred after the earlier successful runs and negative controls; `sealed-Debug`, `sealed-Release`, and `sealed-repeat` are executions of these exact final fixture bytes. Production files did not change. Earlier `PREBUILD_FINAL_INPUTS.json` is historical, not the final test identity. `FINAL_SOURCE_INPUTS.json` records final tree inputs; the project files select the actual compile inputs. `FINAL_DLL_PINS.json` identifies output assemblies, and `logs/pre-run-sealed-*.sha256` pins the exact executed Native assemblies before running. Source copies and overlay production/tests are checked byte-for-byte by the seal process.

## Results and limits

- Native actual Host + facade TCP: 64 assertions in Debug and Release; Release fresh-save repeat. Prior same-production runs also passed 64, including two Release repeats.
- Existing clock contract: 225 in each configuration.
- Existing Godot control regression: 72 in each configuration.
- Existing presentation regression: 78 in each configuration.
- Complete client: Debug and ExportRelease both zero warnings/errors. ExportRelease authoritative log is `Godot-ExportRelease-resumed.log`.
- Three intentional source mutations failed at the expected behavioral assertion/timeout, with restored final production hashes recorded in `logs/negative-controls.json`.
- `logs/entry-wiring.json` checks actual BusinessMain opt-in, diagnostic HUD wiring and unchanged arrangement method.

Initial `first` and `second` fixture runs failed due to missing test setup: keepalive Pump after auth and navigation binding respectively. They are preserved as diagnostic history, not production red tests. The `third` successful fixture counted rate-loop checks variably; final fixtures use a fixed total of 64. No rendering, original Unity execution, GS execution, production service deployment, or long-running clock accuracy is claimed. The unrelated codec-only historical milestone remains distinct from this runtime integration.
