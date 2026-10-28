# Independent portable recovery validation — 2026-10-28

This package is a portable collection of recovered GS fragments and explicitly bounded compositions. It is not connected to the production monster AI, and no original GS executable was run.

The frozen r2 package was rebuilt in a fresh independent directory with private SDK/NuGet state. All five builds completed with zero warnings and zero errors. Full result JSON, including traces, matched the previously recorded author results, not merely the check counts.

| Project | Scenarios | Checks |
|---|---:|---:|
| Mode0LookupCheck | 20 | 34 |
| FrameRetentionCheck | 11 | 44 |
| KSkillFieldsCheck | 22 | 74 |
| Mode0ConsumerCheck | 16 | 66 |
| KSkillConsumerCheck | 17 | 65 |

Three deliberately hostile ancestor Directory.Build configurations were not imported. A separate copy missing the required Mode0 source failed with CS2001 as expected; that negative build is not a failed product build. All 81 frozen payloads and copied inputs remained byte-identical before and after execution. The five projects plus negative check took 16.611 seconds, with 3,190,784 bytes peak allocated output under the 8 MiB budget. Both execution locks were released.

The marker != 0 branch means the original marked/skip-load branch. It does not prove that skill fields, scripts, or normal initialization succeeded: original helper early returns can still be followed by the caller writing the marker. Cache misses, allocation, initialization helpers, unresolved virtual calls, and downstream timing/position/RNG boundaries remain explicit requirements where documented. These tests do not prove normal original skill execution, original AI enabled in the game, or a GS-to-Unity prototype identity mapping.

The package's frozen manifest retains its preparation-time status. This later independent report records the actual portable runs without rewriting the historical manifest. Earlier local named-argument syntax failure and cold Frame fixture/read-order corrections remain documented in qa/BOUNDARIES.md.

Evidence identities:

- Package manifest SHA256: 30be438fbdfeab6d5fa4d001caa749eba4bce150bb327ac394bd754d65bae1f9
- Independent runtime receipt SHA256: a63c78caf39f68ac4b249dad6d245e9f5964c101d6029ddb64237ed1dcfff013
- Independent summary SHA256: 676acc177abf7c322f28947892ceed577f2debf4ea6227052282e7d6143852f5

See README.md for the self-contained project commands and qa/BOUNDARIES.md for the complete scope. C# tests require an installed .NET 8 SDK, not the original executable. Repeating original disassembly verification separately requires the identified original ELF.
