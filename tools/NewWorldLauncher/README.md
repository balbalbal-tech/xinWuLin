# Explicit NEW world launcher

This launcher creates or resumes a separately identified NEW synthetic world and opens the independent Godot viewer. It is not an actual-game launcher, login, old-save importer or change to current25/27 damage. Use only trusted installed .NET8/Godot4.6.3 Mono and the exact reviewed NEW service/UI outputs. The launcher does not authorize running arbitrary software or infer original character attributes.

## Commands

Build app/App.csproj. The service App and viewer project must already be built. Supply absolute paths and an existing owned parent directory:

    dotnet NewWorldLauncherApp.dll create /owned/parent /absolute/dotnet /absolute/godot-mono /absolute/service/App.dll /absolute/viewer-project 1 1 0
    dotnet NewWorldLauncherApp.dll resume /owned/parent /absolute/dotnet /absolute/godot-mono /absolute/service/App.dll /absolute/viewer-project SESSION-GUID

Create arguments end in NEW owner level1..20, target level1..20 and an explicit uint probability seed. It prints the new session GUID and directory before opening the GUI. Resume takes that session GUID, not an arbitrary save filename. It always opens the same NEW world and client outbox. A missing or incompatible session fails; it never creates a fresh character on resume failure.

An optional final smokeFrames argument60..600 is only for explicit automated startup testing. It adds headless/maxfps60/quit-after flags to the same default scene and emits assembly diagnostics in the launcher result. Without it, the normal GUI is opened and the launcher waits for the user to close it. The source test fixture is not a successful run report.

## Creation, recovery and ownership

A new session has its own new-world-launch-v1-GUID directory beneath the supplied parent, a create-new claim, a creation-attempt record, an explicit NEW world and client subdirectory. The real service App creates the world and returns its verified Snapshot hello. The setup service is closed and its exit checked before the UI is started. The launcher does not calculate attacks or send HP/damage/coordinates/time.

The canonical session descriptor binds version/format, parent, session and world/map/owner/target identities, levels and initial seed. It also pins ordered selected service/UI inputs:8 service files and12 UI files listed in core source. These consistency hashes are not signatures, account authentication or a complete inventory of native/framework dependencies. The executable paths remain trusted-launcher prerequisites.

Resume reads the existing descriptor and verifies current state through a real service open. Identity mismatch, unknown/malformed data or changed selected files fails closed. Exact source/binary updates may therefore require a separately designed migration/rebinding procedure; this version has no automatic upgrade. The same client directory preserves durable pending requests. Current HP is not reset from descriptor levels or initial seed.

Creating a world can succeed before a later descriptor/GUI step fails. Such failures retain the NEW directory and evidence; they are never automatically deleted, overwritten, retried with a different world or treated as proof that nothing was created. If the descriptor exists and GUI start failed, resume refers to that same world. Pending descriptor files are not promoted. GUI stdout/stderr are new per-launch logs and are not silently rotated or deleted.

## Limits

Only trusted local executables, inherited pipes and cooperative filesystem ownership are supported. Directory/ReparsePoint checks are not POSIX-special-file, hard-link or hostile-race defenses. Flush plus no-overwrite rename is not directoryfsync, power-loss recovery or a trusted anti-rollback anchor. Session identifiers and hashes grant no permission to original accounts or worlds. No arbitrary-source installation, network listener, credentials or recurring purchase is added.

This does not add combat controls or original gameplay itself: it starts the separately described NEW viewer/client/service. Default-entry initialization tests do not replace13/14 native control evidence. Prototype levels and explicit seed are NEW fixture inputs, not original player records. Real Host/Store/pose/effective-attribute producers and actual25/27 replacement remain outside this module.
