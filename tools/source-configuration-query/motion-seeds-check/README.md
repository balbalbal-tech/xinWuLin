# Focused NPC motion source-view integration checks

This directory checks the additive `npc/motion-seeds` forwarding interface, not live movement or a broad regression suite. It references the real prebuilt Host and does not copy/redefine its configuration readers.

`Program.cs` authenticates the exact NPC catalog and table, then reads five source rows directly through `SourceMonsterMotionSeeds.ReadTemplate`: descriptive/default row2, source-kind5 row9, duration-max row13, hurt-duration-max row3340 and movement-max row4803. It retains the complete returned immutable objects. A separate placement key is exported only for unchanged placement-view parity.

`check_queries.py` compares both standalone HostReader and Python dispatcher payloads to those direct objects, checks missing/malformed/name-versus-template/placement-versus-template identities, and compares all six old NPC views plus both placement views against the prior adapter built against the same actual Host. Map7 and map22 envelopes are compared against the latest map7-based dispatcher, preserving its reader PIN and all non-NPC views.

`check_checkout_bytes.py` uses a disposable no-remote Git index fixture (no commits or project Git writes) with `core.autocrlf=true`. Five exact static evidence paths change without their narrow `-text` declarations and remain byte-identical with them. The compressed direct snapshot is an unchanged binary autodetection control; it does not need a new attribute. No broad file pattern is added.

## Reproduction

Build the real Host and adapter per the parent directory's instructions, then build this checker. Run the selected direct checker against a trusted repository root containing the retained original table and complete authenticated NPC config bundle:

```sh
dotnet build tools/source-configuration-query/motion-seeds-check/MotionSeeds.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-configuration-query/motion-seeds-check/bin/Release/net8.0/MotionSeeds.Check.dll /absolute/root
```

For integration harness reproduction, `PACKET_ROOT` has `src` (current sources/adapter build), `base` (exact previous files), `baseline-reader` (previous adapter built against the same Host), `query-input-root` (ordinary copies of authenticated NPC/map inputs), `verification/direct-api.json` (direct checker output), and `protected-paths.json` (five exact native evidence paths). Both Python checks take that packet root as their sole argument. The committed `direct-api.v1.json.gz` is the deterministic compressed direct output, not a substitute for invoking the source API.

Source semantics and the full new-field integrity proof remain in `docs/source-monster-motion-seeds/`; this integration does not rerun that unchanged all-row checker. The constructor call operands are conditional declarations, not actual actor observations. Kind-5 globals remain null; no current movement, timing units, animation binding, AI, original GS/Lua, startup or gameplay is executed.
