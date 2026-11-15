# MapLoader cached-texture wrapper release guard

Only MapLoader.cs changes. ResourceLoader.Load<Texture2D> results are recorded by managed reference identity before insertion into the texture dictionary. Non-staged cleanup skips these cached wrappers; directly created images retain the existing cleanup behavior. Staged cleanup still uses its existing owned-texture list. The borrowed-reference set is cleared during cleanup.

This avoids this loader explicitly disposing a potentially shared cached wrapper. It does not prove native resource destruction or measured memory reduction. The current MapLoader partials contain no TakeOverPath or other explicit cache registration of their CreateFromImage results. A borrowed dictionary-insertion failure does not transfer ownership or dispose the returned wrapper.

No Road168 or StagedNative source, parsing, resource input, authority, or admission gate is changed. The separate Road168 CreateFromImage/dictionary-insertion exception gap is not resolved here. Pending map batches are not included.

Primary API evidence: [Godot 4.6 ResourceLoader](https://docs.godotengine.org/en/4.6/classes/class_resourceloader.html) specifies default cache reuse. [Godot 4.6 managed object implementation](https://github.com/godotengine/godot/blob/4.6/modules/mono/glue/GodotSharp/GodotSharp/Core/GodotObject.base.cs) marks a disposed wrapper and clears its native pointer; this is not a guarantee that all native references have been destroyed.

Verification: independent source review passed. The combined actual Client type compilation started 2026-11-15 at 01:44:58 UTC and completed in 58.35 seconds, exit 0, with no warnings or errors and 12 existing CS9258 informational diagnostics. It included 1,647 C# inputs / 1,820 pinned inputs, with storage-search retention two sources, NPC journal one source, and this MapLoader source over the current integration baseline. Inputs were unchanged; no compiler process remained. This is combined type-compilation evidence, not an isolated runtime test. MapLoader SHA-256 ef0e4d1540fe7fc0a2abf9d4b9f1a904d024366693f970ce4273b95b241dfe3f was checked in the actual response file and input manifest.

Input manifest SHA-256: cd824469b4e7b8210891871624054554a97ef4fa6908783bcfbb6bfff982204b. Output DLL SHA-256: c6649075273248e417084260a9d7701417137d88b7a7783556b45eee89d3af58. No generated artifact was executed. No native resource loading, disposal experiment, or performance measurement has run.
