# Mobile combat lesson lifecycle checks

Three temporal sequences,19 assertions, against real source-extracted client methods:

- Closing after an explicit Learn preserves its request correlation, rejects a stale button, processes a late matching reply without reopening the lesson, and requires fresh State on explicit reopen.
- Reopening before the earlier Learn completes preserves that pending request and sends nothing. Its late result does not queue another Open or Learn. A subsequent explicit reopen can request fresh State.
- The exact combat retirement method clears pending/deadline and cached state. A late old reply cannot reinstall learning or consume the replacement scope's new query. Fresh State precedes new Open; Learn is not resent automatically.

## Reproduction

From repository root:

    python 3 tests/MobileCombatLessonLifecycle.Checks/check_excerpts.py
    dotnet run --project tests/MobileCombatLessonLifecycle.Checks/MobileCombatLessonLifecycle.Checks.csproj

The checker regenerates seven excerpt files from 24 source spans in memory and rejects changes. SOURCE-SPANS.json binds complete source-file hashes and selected span hashes. Twelve checked-in C# fixture files are byte-identical to the successfully compiled/ran fixture. Two additional client sources are linked directly from the repository. Their baseline hashes are recorded in the QA note.

The portable SDK project is supplied for reproduction but has not itself been executed in this validation. The measured run used direct csc compilation with the same 14 C# inputs and separately verified Shared/Protocol dependencies. Changes to project packaging therefore do not imply a new SDK/MSBuild success.

## Boundary

SubmitCombatPractice, ReceiveCombatPracticeControl, Correlate, lesson Open/Close/Process/callback checks and RetireCombatPractice are real methods. Typed request/reply packets use real codecs. SendControl records requests instead of sending over a socket. Session/owner/scope/NPC state, deadline completion and Godot controls are explicit doubles. Unrelated retirement cleanup methods are stubs.

The retirement test calls the exact method directly, supplies scope retirement/replacement facts, and reuses the same NPC double. It does not execute the full 43/44 map dispatcher or prove new NPC incarnation identity. A synthetic accepted reply updates the actual client book; it is not evidence of server acceptance or a durable learning write. No Host/Store/TCP/native Godot/full Main execution or original-game parity is claimed.

No production changes, weakened pending guard, automatic Learn resend or new skill authority are included. See docs/qa/mobile-combat-lesson-lifecycle-20261112.md for the actual result and limitations.
