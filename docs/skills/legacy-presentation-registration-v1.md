# Legacy resource-loading registrations

Scope: Tumo, Daxumi and Shanbeng source JSON loading paths and internal coverage labels only. This does not configure every skill field, add a renderer, change animation identity, or generalize dedicated curve parsers.

A common embedded catalog selects records by existing GS/client identity. All public const declarations are preserved, including ProfilePath as a legacy compatibility value. Production Load methods use the new RuntimeProfilePath property. MobileDaxumiVisuals also uses this property rather than bypassing configuration. Existing QA direct-path references remain compatibility checks, not runtime loading. Coverage is internal readonly data; all other timing, clip, gameplay-identity and capability fields are unchanged.

The original decoder verifies content identity, model, skeleton, key extent, stage evidence and complete source tracks, not the file's physical path. Moving the same verified source JSON to another allowed local SkillVisual/*.json path can therefore work without weakening those checks. MobileDaxumiVisuals retains its existing ReadExact implementation and all other behavior unchanged.

12 values across 3 records exactly match b761 source. All public const declarations and specialized Parse bodies match baseline. Source files fetched from b761: Tumo b9496f656a8bb7fdf89337c140f0210b4a9acce4, Daxumi 8ce4b31dcc5f1d347e1431b2c406321b1569e867, Shanbeng 8f5e8a1c9f2b8bfdbc43b5a61a0acd74c9fb2763, MobileDaxumiVisuals 65dd76ea06d40805b34169cd816f1382b245c0a6.

The csproj includes all three earlier skill resources plus this fourth resource. No static loader references a wrapper, so wrapper initialization does not recurse. Current environment has no dotnet command; no compilation, Godot run or game acceptance was performed. Publish only seven production files listed in MANIFEST and these two documents. Do not publish baseline or local checking script.
