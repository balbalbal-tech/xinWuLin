# Actionable .NET SDK startup diagnosis

The shared Windows launcher previously used the same “.NET SDK8 is required” message when the dotnet command was missing, its SDK list was empty, or other SDK versions were installed. This made a runtime-only installation and an already installed newer SDK look like the same missing-command problem.

Require-WindowsBusiness now distinguishes command absence, SDK query failure, no reported SDK, reported SDKs without version8, environment-query failure, and a current environment not reporting win-x64. The original Windows/x64 PowerShell gate, SDK8 requirement and win-x64 requirement are unchanged. The successful path still performs only dotnet --list-sdks followed by dotnet --info. No automatic install, PATH/config changes, tool selection or save mutation is introduced. The helper prints no guessed path; users can inspect their actual selected command with where.exe dotnet and dotnet --list-sdks.

The existing Godot check already requires version4.6.3 with mono and gives that explicit diagnosis when a regular Godot executable is selected. It is not changed in this batch.

Actual local checks on2026-10-17:
- Eight isolated PowerShell mock outcomes passed on the first run, natural exit0.
- Both changed/new PowerShell files parsed with zero syntax errors.
- The existing local dotnet executable was queried read-only: --list-sdks reported8.0.426 and --info reported linux-x64, both natural exit0. The executable path and raw outputs are recorded in the validation receipt. These Linux observations are not Windows acceptance.
- Source and fixture required no repairs. No SDK build, native library or game process ran.

Await the original writer sequence for publication. This source batch does not publish itself.
