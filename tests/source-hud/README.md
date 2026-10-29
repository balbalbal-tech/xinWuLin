# Source HUD regression sources

## State20 (portable source entry)
From repository root with .NET8 SDK:
```
dotnet run --project tests/source-hud/State/SourceHudState.csproj -c Release
```
Program.cs is byte-identical to the actual20 PASS test. This repo-relative project links the actual current state/ViewModel and builds Shared; this exact repo-relative project was also compiled and executed successfully in a fresh isolated repository layout:20 checks,7.21s,14,652,645 bytes, no Godot/Host. It does not use Godot or a server.

## Frozen HEADLESS94 source and assertions
Headless/source/HudSmoke.cs and Headless/expected.json are exact bytes of the actual94-check run. They assert historical accepted Client MVID e32599ac-de62-404c-88b7-7418ab9c9fa2 and Shared MVID43e91594-0276-42ce-ae73-98bc0b7e521c. Accepted DLL SHA256 values are in docs/qa/NEW_SOURCE_HUD_20261029.md. DLLs are NOT included. A local rebuild may have different MVIDs and must not be silently represented as those historical binaries; a new reviewed fixture identity binding is required before claiming its run passes.

To replay matching binaries in a NEW empty work directory: copy Headless/source files into app/, put the four actual matching assemblies Jianxia2.Client.dll, Jianxia2.Shared.dll, MobileWorldProtocol.dll, MobileAttributeProtocol.dll in sibling inputs/. Copy each assets.json repositoryPath to its specified work target, verifying size/SHA. Keep the original sources/expectations unchanged. With official Godot.NET.Sdk4.6.3 and Godot4.6.3 MONO/.NET8 available, execute these commands from that NEW work directory (GODOT names the executable):
```
dotnet build app/HudSmokeFixture.csproj -c Debug
godot --headless --editor --path app --import --quit
# Set HUD_SMOKE_OUTPUT to a new absolute observations directory before launching:
godot --headless --path app --audio-driver Dummy
```
Set environment in PowerShell with `$env:HUD_SMOKE_OUTPUT = (Resolve-Path .\observations).Path` after creating observations; in bash `export HUD_SMOKE_OUTPUT="$PWD/observations"` after creating it. `godot` is illustrative: use the installed MONO executable. Do not run import against a shared-assets symlink. A correct result requires exit0, observations/result.json statusPASS and exact94 ordered labels matching expected.json. No PNG is produced. Keep logs and failures. Budget used:256MiB private output,180s total/60compile45import60engine,2GiB processRSS,512MiB startingfree/256MiB reserve. Serial execution only.

These are independent actual View tests with explicitly simulated data, not actual Main/server gameplay. GUI97+6PNG was blocked before game execution by private display AF_UNIX EPERM. No workaround disables display access control. HasChar+Control bounds do not prove glyph ink fit; the player-name1px headless rectangle caveat remains. No Windows or raster success is claimed.
