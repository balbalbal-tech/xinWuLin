# Isolated fixed-NPC body diagnostic

This tool validates one explicitly selected body and its idle animation. It does not add an NPC to a map or grant runtime/gameplay authority. The plan still has one selected body and 37 blocked entries, with runtime-ready count zero. Template and instance names, initial Kind/level/HP fields, unknown native direction and all eleven disabled capabilities remain distinct.

## Exact dependencies, not parent Client integration

Use the parent checkpoint `93e56125a4088f49cde1eb4aa1a8dbbba1da6b58` for the configured planner, fixed-seed sources/fixtures and three explicit small dependency projects. `SOURCE_REQUIREMENTS.json` lists their exact Git blobs, SHA-256 values and lengths. The preparation mode copies only these declared inputs into a fresh, isolated work tree. It does not copy or modify a complete Client/Host checkout.

A separate `--client-source-root` must contain `SourceModelLoader.cs` and `AssetFile.cs` from `b761e6f320a68d0e44b9b3f3cc6c5291931d9bec`. In particular, the required loader blob is `d24e8af87bd37115f7ec9b92a1e7123c4552b705`, SHA-256 `7be99449c255db2e907eb559d17611ef18cd28bc8b3855c173e46fadce906ae1`. The parent checkpoint has an older loader. This tool tests the explicitly pinned b761 loader in isolation; it does not assert that the parent's ordinary Client acquired that capability. Neither source leaf is republished here or overlaid onto the parent checkout.

Supply the 31 separately pinned original witnesses under `--witness-root/unity-source` and `--witness-root/xin-source`, preserving each repository-relative path from the requirements file. These include the exact three body assets and loader manifest. No model, texture, original data, PAK, ELF, DLL, save or account file is included in this checkpoint. The already published seed fixture archive has 41 physical members representing 42 input pins through an identical-byte alias; preparation verifies both logical pins independently.

The five C# files are unchanged from the original tested diagnostic. Two project files and the launcher have path-only adaptations; the test project, scene, Godot project and strict static/path verifiers retain their original bytes. Three previously validated explicit dependency projects are reused from the parent without modification, rather than duplicated in Git. Compile membership remains explicit, default discovery/import hooks are disabled, lexical symlinks and unlisted authored build files are rejected, and assets remain outside the diagnostic project.

## Run in separate stages

Use Python 3, official .NET SDK 8.0.426 and Godot Mono 4.6.3 on Linux. Supply the four official Godot 4.6.3 local NuGet packages; the generated private NuGet configuration has no network package source. Tool binaries and package identities are recorded for each actual run. Other operating systems are not claimed as validated by this wrapper.

Obtain the expected launcher SHA independently from this checkpoint, not from a modified body profile. For these exact launcher bytes it is:

`d753d1541b8a20b14d1cca21127601172affb84dda1abb8085b6f9607dffbdfa`

From this tool directory, choose source and output paths for your machine:

```sh
python3 run.py prepare --repo-root "$PARENT_CHECKOUT" --client-source-root "$B761_CHECKOUT" \
  --witness-root "$ORIGINAL_WITNESSES" --dotnet "$DOTNET" --godot "$GODOT" \
  --godot-nupkgs "$OFFICIAL_GODOT_NUPKGS" --work-dir "$FRESH_WORK" \
  --trusted-launch-sha256 "$EXPECTED_LAUNCH_SHA"
python3 run.py managed --work-dir "$FRESH_WORK" --attempt attempt-001 \
  --trusted-launch-sha256 "$EXPECTED_LAUNCH_SHA"
python3 run.py engine --work-dir "$FRESH_WORK" --attempt attempt-001 \
  --managed-result "$FRESH_WORK/body/logs/gui-managed-attempt-001/RESULT.json" \
  --trusted-launch-sha256 "$EXPECTED_LAUNCH_SHA"
```

Preparation performs only Python/file operations, not SDK or engine execution. Managed mode builds the explicit test/dependency projects and runs the 41 diagnostic checks, including 25 rejection cases. Engine mode requires the successful managed result from the same prepared tree and an existing graphical session. It builds only the isolated diagnostic, not the full Client/Host, and does not start a new display server or a normal game session. Execute the managed and engine stages separately; do not run them concurrently with a live game or another build. Each attempt must be new. Existing evidence is never overwritten.

The supplied inputs and all prepared source bytes are checked before and after execution. Only declared local output directories may contain generated files. The independent launcher digest is passed through to the unchanged managed and engine entrypoints. Profile data cannot authenticate itself.

## Results and limits

`VALIDATION.json` separates the original historical run from the relocated wrapper. The original recorded 41 managed checks, including 25 rejections, and 18 engine checks; both builds had zero warnings/errors. It observed 64 natural samples and two loop boundaries. The original three PNGs were reviewed only for the rear-oblique body, hat, robe, sleeves and texture. Front face, feet and world grounding were not validated. Those historical results are not reused as the relocated wrapper result. The revised portable wrapper was subsequently run independently: 41 managed checks (25 rejection cases), 18 engine checks, both builds with zero warnings/errors, six managed steps and seven engine steps all exit zero. All 206 managed and 208 engine input pins stayed unchanged. The new trace contains 66 natural samples and two wraps; float32 pose deltas and three 960×720 PNG hashes/dimensions were independently verified. All three captures were personally reviewed within the same limited rear-view scope. Runtime-ready remains zero.

`OUTPUT_SCHEMA.json` describes private reproducible results. Natural sample count is timing-dependent: the unchanged engine requires at least eight samples, two observed wrap boundaries and changing finite bone transforms in both cycles. The runner additionally recomputes float32 pose deltas and wrap counts from the recorded trace and verifies the three generated PNG hashes/dimensions. Calibration seeks before the natural observation window are recorded in the original scene; no seek/advance/manual pose writes occur during that window. Automated checks do not replace human visual review.

Only a small validation/hash summary is retained in Git. Full pose traces, PNGs, build products and detailed local logs stay in the work directory and may contain private paths. There is no authenticated roster allocation, runtime UID, collision, AI, interaction, combat, source-script execution, full prefab animation restoration or original worlddb revalidation. All such capabilities and historical completeness claims remain false.

## Portable engine error gate revision

The first portable managed run passed 41 checks including 25 rejections. Its later engine run produced 18 assertions, 67 natural samples, two wraps and three captures, but emitted 956 XServer BadValue errors. The first wrapper incorrectly reported PASS because it checked exit codes and output integrity but not engine ERROR lines. The retained attempt is therefore FAIL_ENGINE_ERROR_LOG, not healthy engine acceptance. The exact original wrapper result and log are retained privately by hashes in VALIDATION.json.

This runner now checks every subprocess log for ERROR and SCRIPT ERROR lines, records counts and line numbers, and fails even when process exit is zero and diagnostic output is complete. It records the exact command and only DISPLAY, XDG_RUNTIME_DIR, XAUTHORITY path and PATH, never authentication-file contents. If XAUTHORITY is absent, an empty value is explicitly passed as in the earlier successful launcher. The source of the XServer error is still unknown; this environment alignment is not claimed to fix it. A fresh managed and engine attempt was executed with this hard gate. All thirteen subprocess logs had zero ERROR/SCRIPT ERROR lines; the retained engine VSync warning is not hidden. No C# logic, display-server settings or original result is changed, and no error type is suppressed.

The existing display's extension query identifies major opcode 130 as MIT-SHM. XAUTHORITY was already present in that session, so the empty-value fallback was not a behavioral difference in the failed run. The one subsequent independent reproduction completed with clean error-health recording. This does not establish that the platform was fixed or that XAUTHORITY caused the earlier failure. Repeated errors would stop this attempt sequence for platform diagnosis; no miscellaneous rendering flags were tried.
