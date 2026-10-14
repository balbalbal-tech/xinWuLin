# Explicit same-visit Player context

This is a bounded API correction to the isolated NEW PlayerLifetime composition. It does not recover the opaque segments, register a Host provider, add HP85, or supply a task/queue shortcut. Existing unavailable boundaries remain unavailable.

## Source reason

Region6ce6a4 samples time(NULL) once at6ced9e and passes that saved signed64 value as the second argument to each Player update4dc0c2 in that Region visit. Player saves it and passes the same value to conditional temporal work, including4e6e18/4e6ea8. The Player also resolves NPC once at4dc274 and saves that pointer in a local used by later Work4dc368To4dc640. Independently resolving a new NPC per opaque segment or calling Now changes the source contract. The checker later performs its own source-required fresh NPC lookup; that separate recheck remains unchanged.

Source evidence: player-prechecker-prefix-study/REPORT.md SHA256 b0132f70b1c3acba2be1655cbe44169e3334a5222d3c3b94c2e42b6b34cc1e01; narrow Region/Player instruction excerpts and full-source hashes retained. Original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. No original GS executable ran.

## Breaking compatibility explicitly

Visit(long regionTimeSeconds) now requires the actual caller-supplied Region sample. There is no parameterless overload, optional default, clock provider, wall-clock lookup or fallback. Existing known callsites in GsPlayerLifetime and GsPlayerCallbackBinding were updated to explicit fixture time values and both projects are compiled/executed in Debug and Release. Providers now implement Execute(segment, New_PlayerVisitContext); old Execute(segment,Player) implementations fail to compile until updated.

Each Visit creates a new context. Player and RegionTimeSeconds are get-only. Before NPC resolution HasSavedNpcAt4dc274 is false; reading SavedNpcAt4dc274 throws rather than returning a fabricated zero NPC. Only the runner can bind the successfully resolved nonzero NPC once. Every later opaque segment receives that same object, timestamp and saved NPC identity. Provider mutation is not exposed. No old context can be supplied as an input to a later Visit.

OfflineLive is a separate non-visit lifecycle operation. It now has its own mandatory ExecuteOfflineLivePrelude(Player) boundary, so it never fabricates a Region timestamp or NPC context. Default Unavailable and invalid-outcome guards remain unchanged.

Context carries only values actually saved by the source visit. Flags, counters, links, global frame and checker pool lookup remain live at their original program points. A callback may alter current pool state while later Player work still uses the saved local NPC; the checker independently observes its later fresh pool state. The tests exercise this distinction.

## Limits and remaining work

The context is borrowed for synchronous externally serialized/non-reentrant execution. It is a data-carrying interface, not an authorization token or lifetime proof. A supplied fixture timestamp does not demonstrate a real Region visit. The NEW context type does not certify validity of a native pointer or prevent unrelated source state mutations.

No task339=0, empty local queue, cleared flag, fake manager state or other default is installed to bypass opaque work. Actual task setter7e6212, queue processor4e72c0, temporal callbacks/date environment and other reached dependencies remain required. The previous callback and binding production components are unchanged.

## Tests

The lifetime suite preserves38 prior cases and adds10 for exact signed64 min/max timestamp carriage, same-visit identity, per-visit freshness, pre-resolution NPC access refusal, saved NPC versus later checker re-resolution, unavailable prefix, independent OfflineLive boundary, absence of parameterless compatibility/public setters/optional timestamp defaults. The binding suite retains its38 cases with the explicit API update.

Compiled negative controls discard the supplied timestamp, omit saving NPC, and substitute a zero NPC before resolution. Each must fail the new behavioral assertions; restored final Debug/Release runs follow. Test execution, complete source and PE/PDB closure are recorded in TEST_EVIDENCE.
