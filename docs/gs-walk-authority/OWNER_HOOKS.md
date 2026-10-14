# Finite owner/dispatcher hooks

Separate integration candidate; frozen dispatch and planner publications are unchanged.

## Recovered source behavior

The five-slot queue still uses the same cursor/physical-slot operations: successful pop clears only kind, reset clears count/head only, full and empty operations keep their prior return values. No native slot pointer escapes.

The default dispatcher path has identical semantic stages and far-target refusal. The opt-in clear path executes after actual current-copy/pop/dequeued-copy/dispatch-entry, reset18CC, mode clear, speed and C1/EFC/no-companion prefix. Request coordinates are those at this exact call boundary. Source call5e9ea4 at5b698e uses step10; its numeric return is ignored. Returned context resets only Word14; direction is stored unconditionally at5b699f through6005ae before existing install/refresh and notification stages. Opt-in near trace exposes that same-value direction store while the default trace remains unchanged. No resolver call occurs on remaining-count discard or source-speed failure.

## NEW managed boundaries

All public FIFO reads and mutations use one internal monitor. MutationVersion increases for successful store/pop and every explicit reset, including empty reset. Failed full/empty operations and reads do not increase it. Exhaustion refuses before queue writes. Capture reads version/head/count/logical pending values atomically. This is an ABA fence, not native GS state.

WalkState uses the identical FIFO gate. It has one exclusive owner claim; standalone dispatch refuses a claimed root. Internal DispatchOwned selects the same core implementation, retains the explicit reentrancy guard and does not deduplicate frame numbers. Existing Data is the only root. Snapshots serialize under that gate.

ReadOwned and ApplyPreparedRootEffects require exact private owner identity and the gate. Prepared commits can change only Context, Location, Flags1448, Counter18B0, Idle18C4, Action140, Callback148, Callback150 and DispatchFlag158. Attributes must retain the original immutable reference, and all other root fields remain unchanged. The authority must prevalidate ordered effects and preallocate records before calling this hook. Revisions, supplemental root observations, trigger cache, tickets and authoritative world live in the WalkStep owner, not in a second state authority.

The resolver response is sealed, typed and bound to the exact dispatcher-created request. Dispatcher checks unchanged root object and queue version and direct-clear context/direction/probe profile before writes. Authority additionally proves private owner/world/visit binding and uses only its source-backed resolver. Public custom resolver observations remain host attestations, not proof of native memory. Reflection or hostile same-process code is outside this guarantee.

No timer, heartbeat, acceptance counter, source NPC stamp, actor admission, live occupancy API, WalkDispatch-to-WalkStep reference, GS execution or emulation was added. Same-frame real boundary visits remain the upstream sampler's responsibility.

## Integration

ActorCommands grants internal access only to GsFoundation.WalkDispatch and GsFoundation.WalkStep. WalkDispatch grants access only to GsFoundation.WalkStep. Existing compile globs include the added files; project files need no edit.

HOOKS_MANIFEST.json outside the overlay records exact source baseline and candidate hashes. At handoff this candidate has not run SDK validation; the combined authority integration test owner must reproduce frozen tests and exercise the owner/resolver fences.
