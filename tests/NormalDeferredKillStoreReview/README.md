# Independent deferred kill Store review

This project compiles the unchanged NormalGenericKillDeferredSmoke/Program.cs
against an explicitly verified formal Host output, without rebuilding Host.
The test creates only a new isolated Store fixture and exercises real Core and
coordinator APIs with permissive geometry and an explicit fixture clock.

It covers a durable kill while task credit is pending, owner death, no fake-alive
write, same-connection map entry/revive/roster ACK, exactly one reconciled credit,
and duplicate reconciliation preserving the root. It is not a replay of the
career3 TCP timeout, a live Host, or proof of full UI/navigation/submission.

Supply VerifiedHostAssemblyDirectory at build. Runtime arguments are repository
and a nonexistent isolated Store directory. Never use a real player's data.
Verify matching dependencies first, coordinate the runtime slot, and retain the
existing guard limits120s build/runtime,1024MiB total/768MiB process. Stop on a
protection failure rather than changing limits or repeating the operation.
