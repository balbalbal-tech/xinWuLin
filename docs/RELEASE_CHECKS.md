# Release verification

Verified runtime code/data commit: `b805f1844cb43e467bde3f546e12b6f2de1bcf16`. Later delivery commits add documentation/evidence only.

## Passed

- Cloud Linux, Godot 4.6.3 .NET, .NET 8.0.425
- Standalone TCP: 29 fast scenarios / 2,409 assertions; separate real 30-second / 120-second timeout case retained
- Rendered Godot all-map tour: 29/29 maps / 585 assertions; every viewport visually reviewed; three camp corrections and HUD collision rechecked
- Rendered gameplay/UI + actual server process restart: 209 assertions; no skipped cases or engine errors
- Source environmental audio: 75 emitters / 694 assertions; Dummy-driver decoding, gains, loops, mute and cleanup
- Independent tracked checkout, empty import cache, clean builds/import, documented run-local.sh launchers and restart: 198 assertions; no errors/warnings; tracked checkout remains clean
- Source Unity repository remains at 10997606fbcb870f23762487239e6a5fa9f7db72 without tracked modifications
- No credentials, saves, runtime logs/caches, executable reference server, external glTF URIs or over 95 MiB files included

The native cloud graphics driver warns that VSync mode cannot be changed. This is not hidden or treated as a gameplay failure. No ObjectDB/Ogg shutdown leak remains.

## Delivery scope

This is a playable online development version with source-derived art and newly designed server rules. It is not a commercial-MMO completion certificate, original-server compatibility result, mobile/Windows runtime validation, public deployment, or production capacity/security assessment. Default loopback, plaintext-development transport, 16-tested-user scale, original-road rather than decoded-NavMesh navigation, missing source assets and unimplemented legacy stubs are documented in FEATURE_MATRIX.md and SECURITY_AND_OPERATIONS.md.

The first import scans tens of thousands of files and can take many minutes. The clean acceptance run reused package caches but no Godot import cache; immutable asset bytes were physically hardlinked to fit the cloud disk, with independent editable sidecars.
