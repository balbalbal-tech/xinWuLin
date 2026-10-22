# Recover pinned source-entry build and resource inputs

This is a small source/metadata recipe, not a game distribution. It contains no original models, textures, maps, PAK/ELF, DLL/PDB, account data, saves or service authorization files. Supply authorized source checkouts and official tools separately. Nothing here downloads dependencies, installs software, signs in, launches a server or grants gameplay access.

## 1. Recover source using standard Git

Repository: `balbalbal-tech/xinWuLin`. Preserve raw bytes when checking out pinned versions, for example using `core.autocrlf=false`. Avoid text-decoding binary resources; verify Git blob, length and SHA256 before use. Never "repair" replacement characters or relax expected hashes.

- Host/native and original resources: `b761e6f320a68d0e44b9b3f3cc6c5291931d9bec`.
- Client with only the two scope-attachment production fixes: `396c837a5926f49cb82ed77743f273ebe89916b5`. This commit also contains its small regression tests and documentation.
- Original Unity input repository: `balbalbal-tech/jianxia2`, commit `10997606fbcb870f23762487239e6a5fa9f7db72`.

Use separate clean worktrees or checkouts for Host and repaired Client. Do not apply unrelated checkpoint branches. `toolchain-and-source-pins.json` records entry projects, the two repaired leaves and deterministic source-inventory fingerprints. Git commits are the authoritative source versions; locally compiled DLL hashes are observations, not universal hashes for other SDK paths or machines.

## 2. Official toolchain and build commands

The observed toolchain was .NET SDK 8.0.426 on Linux x64, Godot 4.6.3 Mono, and official Lua 5.5.1. Official archive hashes are in `toolchain-and-source-pins.json`. Verify them before extraction. Godot's four local NuGet packages are under its `GodotSharp/Tools/nupkgs` directory. Use a NuGet.Config that clears remote feeds and names that explicit local package directory for Client; Host used an empty package-feed configuration.

The following are parameterized forms of the actual build commands. Set the capitalized variables to your isolated source/tool/output directories. These are instructions, not an automatically executed build wrapper. Keep output and temporary homes separate from source and preserve build logs and exit codes.

```sh
"$DOTNET" build "$CLIENT_ROOT/client/Jianxia2.Client.csproj" \
  --configfile "$CLIENT_NUGET_CONFIG" --disable-build-servers -m:1 \
  -p:UseSharedCompilation=false -p:NuGetAudit=false -v:normal

"$DOTNET" build "$HOST_ROOT/server-business/Online/Jianxia2.BusinessHost.csproj" \
  -c Debug --configfile "$HOST_NUGET_CONFIG" --disable-build-servers -m:1 \
  -nodeReuse:false -p:UseSharedCompilation=false -p:NuGetAudit=false -v:normal

make -C "$LUA_COPY/src" liblua.a SYSCFLAGS=-DLUA_USE_LINUX MYCFLAGS=-fPIC -j1
gcc -O2 -Wall -Wextra -std=gnu99 -shared -fPIC -I"$LUA_COPY/src" \
  "$HOST_ROOT/server-business/ModernLua/native/business_lua.c" \
  "$LUA_COPY/src/liblua.a" -Wl,-z,defs -lm -ldl -o "$NATIVE_OUTPUT/libbusiness_lua.so"
```

Copy the verified official Lua source into a new build directory first. Do not install the result system-wide. Leave SDK analyzers and Godot generators enabled; no warning/error suppression or runtime heap cap is part of this recipe.

Observed Client validation was a complete Client.csproj build over the known restored set: 1261 source/input files and 1253 C# files, zero warnings/errors. The large map-texture directory was not completely enumerated, so this is not proof that every repository source file was restored. Host's unmodified 70-project closure had 1416 source/content leaves and 1165 C# files, also zero warnings/errors. Native compilation succeeded separately. These historical results are not a claim that the commands were rerun for this documentation, nor proof of GUI or original-GS execution.

## 3. Verify two map closures and five model closures

`resource-pins.json` records map 10008_quanzhoufuxi and 10025_quanzhou: 8 main files and 1269 texture paths, 1277 files total. It separately records five model closures (15 files), two original visual JSON files, the converter, and 56 original Unity inputs. These groups are not interchangeable; the converter and JSON files are not counted as Unity inputs.

```sh
python3 verify-inputs.py --xinwulin-root "$RESOURCE_CHECKOUT" --unity-root "$UNITY_CHECKOUT"
python3 test-verifier.py
```

Use repeated `--group maps`, `--group models`, `--group visual`, `--group converter` or `--group unity` to verify an available subset. Supply the matching root. Missing or changed files fail closed. The verifier is read-only and does not attempt reconstruction. A successful hash check is only content identity, not render acceptance.

## 4. Deterministically reconstruct three rabbit buffers

The original converter at `tools/convert_characters.py`, Git blob `bf25892d50cbf18230503a00fb1e1fc5caa3c671`, can reproduce the original monster_10025/10026/10027 glTF and binary files exactly. The historical conversion used Python 3.12.14, NumPy 2.3.5 and PyYAML 6.0.3 and matched all six target files. Those dependencies must already be installed; the runner does not install them.

```sh
python3 rebuild-three-rabbits.py \
  --converter "$RESOURCE_CHECKOUT/tools/convert_characters.py" \
  --visual-root "$RESOURCE_CHECKOUT/config" \
  --unity-root "$UNITY_CHECKOUT" --work-dir "$NEW_EMPTY_OUTPUT"
```

This new adapter verifies the original source files, copies only their pinned closure into a new isolated output, then imports the unmodified converter. It uses the converter's original GUID index, skeleton, mesh, clip ordering, animation and finish methods. It does not search parameters, modify the converter, repair shader newlines, alter outputs or substitute art. The exact six output hashes and texture pins must match. Original inputs and isolated copies are checked again afterward. `RESULT.json` records the new run's actual environment, outputs and scope; historical results must not be relabeled as a new run.

The initial unsuccessful recovery of binary files through a text-normalizing transport is not a valid byte source. Exact reconstruction is independent of those corrupted responses, not a patch to them. No corrupted resource is included here.

## 5. Runtime closure remains a separate gate

Static `res://` searches are not enough for normal UI closure. A normal map-entry attempt reached map 10008 but opening the system map-description panel failed because `LegacyNpcMainWindow.json` was missing. Enumerate the actual Create/OpenRetainedPanel form entrypoints, then their JSON texture/font dependencies, and exercise the real UI. The later three-file UI repair and its subsequent runtime attempts are separate from this recipe; this document does not declare them successful.

Recovering maps and five model resources does not prove that 303 source NPCs were rendered, that every portal works, or that fixed city NPCs have valid visual mappings. Registered-account runtime acceptance, full GUI navigation and gameplay integration require their own evidence. Do not include private account/session/save or server authorization material in a recovery-source checkpoint.
