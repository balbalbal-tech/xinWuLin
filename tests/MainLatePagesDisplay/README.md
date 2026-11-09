# Retire an expired bound dialogue presentation

Base main153022340fa997fe64f188e251cb7d87e473fa72. Three production changes: NewRebindGuideDialogueView.cs, its Lifetime partial, and the root's Bind call in NewRebindQueuedSessionRoot.Guide.cs. No main worktree was changed by validation.

## Actual defect and fix

The first static assessment considered only creation/rebinding after an awaited Begin. That gate correctly blocks a new view after cancellation, but it does not protect an already bound view. An old DialogueForm can have no visible panel while retaining its controller/lifetime binding. Its _Process reads controller.Current and can recreate the panel when late Pages arrive, even if the root refuses to call Bind again.

The view now accepts an optional presentation-validity predicate when bound to a lifetime. Refresh checks it before reading confirmed controller facts. False or an exception permanently detaches that presentation through the existing Retire method: panel and binding are removed, but the session/controller is not disposed and no Cancel/ACK/Accept request is sent. Making the expired predicate true later cannot revive the detached view. Explicit new Bind replaces the old predicate. Thus an old cancellation cannot detach a later valid binding.

The root now passes its existing Current predicate, containing its guide generation, exact display lifetime and current cancellation token, into Bind. This is a one-line source-reviewed hookup. No late cancellation callback directly removes a possibly newer view. Null predicates retain the previous standalone-view API.

## Independent actual component validation

This new target follows the previously successful29-source native dialogue-component fixture, updated with the current INewRebindTaskPresentation interface. It compiles30 entries: actual production view/controller/lifetime and dependencies, Probe, and two exact main153022 old-view files with only their class name changed for the baseline. The control's exact source equality is checked. It uses actual Godot DialogueForm and actual production controller/lifetime, not a stub view. The exchange is deliberately controlled, not TLS or a real persistent server.

One run passed30 assertions. It first opens a real old view, closes the dialogue through the real lifetime (panel hidden, binding retained), starts another Begin and holds its result, retires the presentation intent, then releases Pages. The baseline actually reopens the old panel. The fixed view stays detached while the production controller retains the confirmed Pages and root observation supplied by the controlled exchange. There is no additional Cancel or Dispose. Further checks cover permanent detachment, valid new binding, stale cancellation not affecting that new binding, current predicate false, a throwing predicate evaluated only once before detachment, and null-predicate compatibility.

The component test supplies the intent-generation predicate directly. It does not execute the root, an Actor click, a network handshake, or a durable Genesis commit. Root Bind(session,Current) is static integration review only. This result must not be described as another full Actor/TLS regression or proof that a persisted server mutation was rolled back. Confirmed facts are preserved, not rolled back.

Runtime checks validate the actual fixture MVID/PortablePDB and source SHA for Probe, both production view partials, controller, lifetime and both baseline files. All33 execution inputs and4 reference identities remain unchanged. Existing component donor files match their historical successful hashes; Shared/Mobile use the separately verified current donors. The145 existing asset files are unchanged. Nine current runtime output hashes are recorded.

## Resources and evidence

component-01 exited0 in5.53s under the unchanged120s /1024MiB group /768MiB process guard:421116KiB group,313920KiB process. Monitored allocation8,126,464B remained below the independent12MiB limit. Original2.25GiB preflight/2.125GiB early stop/2GiB reserve and the shared nonblocking runtime lock remained enforced. No run failed and no resource limit was changed.

The preceding218-check target's exact Probe, project, manifests and Test DLL/PDB were preserved before this standard build. MSBuild pruned unreferenced output-cache copies when changing this successful stage to its independent small component project; their prior hashes are listed. The original Host/Shared/Mobile donors and preceding Store/Core build outputs, sources and logs remain intact. No source assets or prior validation logs were deleted.

The accompanying text files and result manifest retain exact cloud paths and require pinned existing resources/dependencies; they are not a portable one-command package. They contain no keys, credentials, synthetic saves or compiled binaries. The earlier synchronous-detach design was only a draft and is not the delivered patch. This is not a retry/repackaging of the restricted login scene or directional-v2 target. Publication is delegated to the sole main integrator.
