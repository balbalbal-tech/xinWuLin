# Actual rendered heading on the configured minimap

The existing own-position dot now has a small heading indicator in the read-only configured-explorer minimap. The input is `hero.DisplayHeadingRadians`, the same actual rendered-heading observation already used by the big map. It is not inferred from velocity, a requested destination, a last click or a server state the client has not received.

This is **NEW indicator geometry**, not a claim that an original arrow sprite was recovered. The original circular self icon remains. The indicator is attached to that marker and inherits the existing clipped minimap viewport. No input handler, movement, turn command, travel or protocol was added.

## Lifetime and projection

- The existing actor/map/epoch and valid position checks still gate the entire minimap.
- A null, NaN or infinite heading hides the indicator. A new valid heading replaces it; no last-known heading is substituted.
- Owner retirement hides it before the old texture is released. It stays under the existing hidden parent whenever the minimap cannot present a valid current map/position.
- Source +Z points upward, so the already-rendered yaw is reflected as negative yaw, matching the big-map convention. The pure helper wraps the result to a finite display angle.
- The optional heading argument defaults to unknown, preserving safety for any caller that has not supplied an actual heading. The real Main call explicitly supplies `DisplayHeadingRadians`.

## Verification

- **4018** pure C# assertions passed: unknown/nonfinite rejection, cardinal orientation,2001 signed yaw samples across many turns, reflected orientation equivalence, bounded extreme values and valid→unknown→valid observations.
- **8 static production binding/lifecycle checks passed**, including the exact actor heading property, unchanged owner triple, retirement, clipped marker parent, no new input callbacks and existing Main visibility gates.
- The actual Godot minimap View plus its seven production dependencies compiled with the real Godot4.6.3 SDK: **0 warnings, 0 errors** in2.82 seconds. This is a component compile, not a full Main build. The one-line Main call-site binding was checked statically, not compiled as a complete game.
- Both scoped .NET operations used the unchanged existing guard:120 seconds,2048MiB group/1536MiB process RSS and the original GC heap limit. Each completed in3.01 seconds. Peak sampled group RSS was304888KiB for tests and330380KiB for the component build; neither hit a limit.
- No Godot engine, pixel screenshot, full Client, Host, movement, network or save mutation was run or claimed. Visual acceptance at viewport edges remains unverified.

Reproduce:

    dotnet run --project tests/ConfiguredMinimapFacing/ConfiguredMinimapFacing.csproj --disable-build-servers -v:minimal
    python3 tests/ConfiguredMinimapFacing/check_binding.py
    dotnet build tests/ConfiguredMinimapCoverage/ViewCompile/ViewCompile.csproj -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false -v:minimal

## Integration

This feature is intentionally stacked on minimap-coverage commit `39c1cc811bf759a58672c19814bb6d1ad32a256a`. Apply that dependency first, or review the branch as one small minimap chain. The separately published168/170 image resources remain optional for those two additional maps. No independent big-map, route, status, search or zoom candidate is included. See the sibling branch-integration note for the current static dependency inventory; no main merge was performed.
