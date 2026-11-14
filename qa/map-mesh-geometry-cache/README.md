# NEW per-load raw mesh geometry reuse

The actual synchronous `MapLoader.AddSourceRenderers` consumer now shares decoded raw vertex/UV/index/color arrays for the same mesh ID during one renderer build. Different material/tint combinations still create their own Godot mesh/material variants. Coordinate reflection, UV conversion, tint, sort order and animation handling remain at the original consumer.

The cache is bound to that invocation's mesh table and is not retained across maps, owners or loads. It returns read-only spans; Godot index input gets a separate array. Only raw arrays are shared, never tinted/reflected arrays or Godot objects. The already-published native preparation boundary is preserved; this package does not introduce any background-loading behavior.

Additional retained raw arrays are limited to 16 MiB and 1,024 entries. These are cache limits, not source admission restrictions. A miss decodes once and returns that result to the current consumer even when retention is refused. Existing Base64 conversion/byte alignment exceptions remain. The original sidecar decoding still supplies its existing 64 MiB expanded-JSON bound.

Finite values, attribute dimensions and index ranges are checked only to decide cache eligibility. Nonfinite or nonstandard geometry is not newly rejected, clamped or rewritten; it reaches the original Godot consumer without caching. UV remains a required field, including an empty value; optional colors distinguish absent from present-empty. No stricter original-format claim is made, and no source exporter was recovered for this change.

Constructed pure checks cover reuse, original numbers, optional/empty colors, empty UV and nonfinite fallback, the entry-count bound and independent copied indices. The byte-budget fallback is source-reviewed, not a large-allocation performance test. A narrow type check compiled the complete actual ten-part MapLoader class with the new cache and real internal dependencies, using published Client/Shared plus official Godot references. Expected CS0436 diagnostics select local source types over imported duplicates; no access modifiers or facades were introduced. It is not a new full Client build.

No API artifact, Godot, Main, Host or Store was run. No new resources were fetched. This proves code/type integration and constructed cache behavior, not measured loading speed, native rendering or actual-map acceptance.
