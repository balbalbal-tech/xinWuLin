# Optional explicit recovery confirmation UI

Fixed parent:db291b95e3a7a178f1ddc19b43733ed7877e8c6e. This slice adds a NEW
recovery panel and a separate Lifetime partial. It does not edit SelectedClient,
protocol, Store, map entry, movement or default startup. The original game has no
verified corresponding recovery control, so the labels/layout are explicitly NEW.
It uses the project's actual font/theme helpers rather than substituting assets.

PrepareRestore captures an exact issued intent containing the current reply/root
and owning Lifetime. Confirm checks that exact object and state again inside the
transition gate, then delegates to the client's already tested serial-bound
Restore. A copied or replaced intent is not accepted. Existing dialogue and pending
TaskForm reads prevent preparing a recovery prompt. Idle dismissal sends nothing;
pending dismissal/focus loss/tree removal closes the owning session and never
retries an uncertain action. Successful UI text says only that the task connection
was restored, not that a task completed or a reward was paid.

The deterministic native fixture compiles actual UI, font/theme, client,
Lifetime/controller, service and Store/Core source. It retains the real cold-open
MapJournal and original quest preparation from RebindGuideRestoreClient. Only the
explicit successful restore trigger changes to actual Godot mouse clicks. It also
checks cancel/no-frame, dismissed panel deletion retaining the client, obsolete
reply disabling the button, forged intent refusal, pending duplicate prevention,
and success dismissal before the same real client visits/submits/cold-verifies.

This is headless Godot input plus real TLS/Store validation, not full Client/Host
build, a screenshot claim, or default playable entry registration. The production
fixed-pose login path is not misrepresented as a positive task/movement chain.

Retained ordinary failures: the first8.53-second build omitted Ui.cs's real
SourceIcons dependency; adding that exact source closed it without stubs or relaxed
checks. The second build had0 warnings/errors and the real task preparation ran,
but the34.10-second mouse probe stopped before sending Restore because the new
fixed-position button was outside the actual headless viewport. The panel is now
center-anchored instead of tied to1280 coordinates, and the fixture explicitly
sets the1280x720 logical viewport exactly as the existing TaskForm native fixture
does. Fresh stages/roots are used for each validation. Neither failure was a guard
trigger; logs are preserved and no limits are changed.

The centered34.35-second run passed actual cancel/no-frame and safe panel deletion,
then its obsolete-button assertion ran before the View._Process refresh. The
fixture now awaits the actual Disabled condition using the existing bounded UI
frame-wait helper instead of assuming a single ProcessFrame signal implies every
node has processed. No production permission logic or runtime limits changed.
The full centered.log failure is retained.

Final process-ready.log run:0 warnings/errors, exit0,39.12 seconds,
peak group RSS661764KiB/process659848KiB, bounded_failure=null. The original
120-second/1024MiB group/768MiB process guard and shared lock were unchanged.
More than22GiB disk remained. The manifest hashes the generated probe, actual
source fixture and included UI/Lifetime dependencies. No generated root, private
TLS key, binary or temporary asset copy is committed.
The final run passed72 checks, including actual mouse-operated cancellation and
confirmation, idle panel deletion, stale intent disablement, repeated-pending
refusal, exact owner binding, original landmark/650 receipt and cold history.
