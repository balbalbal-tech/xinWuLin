# Manual form: real input, authoritative display and session recovery

Accepted on 2026-11-12: **4 cases / 20 business assertions** using the real SceneTree Control/View and original form resources. No production changes. `case-output.txt` is the complete captured native log, unchanged. `result.json` binds accepted compile/native identities and the independent post-exit validation. Six published C# inputs are byte-identical to the accepted compile.

## Coverage

1. Open and explicit confirmation (12): original 11-node form, initial available/cost fields, original UTM primary and explicit SimHei fallback, both textures, display sends no Confirm, real mouse Confirm sends exactly once, pending does not optimistically level up, a second real disabled mouse press/release sends no duplicate, correlated commit rebuilds display, complete authoritative100/10/90 ledger with durable receipt, no capability reuse.
2. Close without confirmation (3): actual close background sends only Cancel, frees form, matched cancellation keeps ledger unchanged.
3. Stale entry (3): old-scope prompt cannot display; no Confirm; current-scope read and recovery reopen work. Real sends are Read3 then Cancel4/Open5 with scope26/22/32 and empty capabilities. Matching Cancel reply precedes matching Open prompt.
4. New authenticated session (2): old commit cannot project, replacement owner independently reads and opens.

Viewport960×540, frame waits, exact hover/hit-test/containment checks, full subtree cleanup and five recovery-handshake setup checks are separate prerequisites, not added to the20 business assertions. Input uses real InputEventMouseMotion and press/release. No direct callback or EmitSignal substitutes. Current live visual roles are selected independently of expected receipt text; actual rebuilt names are logged.

Sender, context, permissions and supplied replies are doubles. No complete Main, Host/TCP, live-server persistence, OS-focus or GPU-pixel proof. Original six resources are pinned in dependencies.json, not copied into this test directory. No binaries or large fonts are published here.

## Portable source recipe (not executed)

This is a reproducibility recipe, not a tested one-command runner or normal MSBuild/restore result. Use the15 production inputs from dependencies.json plus these6 C# sources,21 total. Keep bytes exact. Map New_ConfiguredManualLevelClient.cs to client/Business/NewConfiguredManualLevelClient.cs in an isolated project; this test filename mapping is not a repository edit.

Compile ManualFormControl with .NET SDK8.0.428/net8.0 runtime8.0.34 references, C#12, nullable, library target, optimization disabled, deterministic output, SHA256 source checksums, portable PDB and embedded sources. Use the pinned official Godot4.6.3 source generator and165 references (163framework + Release GodotSharp + real Shared; no GodotSharpEditor compile reference). Preserve Shared's271-source/11-resource closure. The accepted build generated47 files and68 PDB/embedded documents. Validate each new output rather than reusing historical hashes.

Derive one canonical absolute project root for compiler arguments and all generator settings, including plaintext ProjectDir/GodotProjectDir and decoded GodotProjectDirBase64. Embed exact input identity as ManualFormControl.InputIdentity. Verify generated ScriptPath registrations, PE/PDB linkage, source bytes and references independently. Assemble supplied scene/project/runtime metadata with newly verified component/Shared artifacts, official Debug runtime modules and all6 asset targets. Construct the exact absolute-path SuccessorIdentity contract for the new deployment and externally bind its inputs and compile receipt. Historical result hashes are not a reusable admission contract.

The official tools-enabled engine initially hosts through official Debug GodotPlugins.runtimeconfig with LatestPatch against8.0.34. Keep official files unchanged. A new isolated command has the form:

`godot --headless --rendering-method dummy --rendering-driver dummy --path "$PROJECT" --log-file "$LOG" res://Bootstrap.tscn -- --identity-contract "$CONTRACT" --identity-sha256 "$CONTRACT_SHA256"`

Run under an independently bounded window:120s total; prepare/native/finalize30/60/15; managed GC256MiB; sampled single/group RSS512/640MiB; new output48/64MiB; logs64KiB. Historical accepted cumulative accounting is in result.json. Require exact ordered CASE lines,20-assertion summary, loaded identity, preserved inputs/assets and clean final process/lock state. A different deployment needs fresh compile and native acceptance.

## Identity and retained failures

Component and typed Shared use controlled-deployment metadata/resource mapping in the official noncollectible PluginLoadContext. Their actual backing path and every loaded IL byte are not proven. GodotSharp/GodotPlugins/CoreLib retain actual-location checks.

Earlier attempts remain failures: stale analyzer identity, mismatched generator Base64 root, headless64×64 viewport (0CASE), rebuilt fixed-name lookup (0CASE), and an overly strict recovery helper (2 complete CASE/15 assertions plus2 third-case assertions before failure). The final fixture sets the actual viewport, locates unique current visual roles, and requires the legitimate Cancel→Open recovery sequence. It does not change production, clear pending state or weaken input gates. Portable relocation has not been run.

Remaining independent coverage: committed original slots90/20 when Earned100 differs from Available90, and no-current-receipt display after read/reopen. The accepted ledger/metadata checks do not imply those tests passed.
