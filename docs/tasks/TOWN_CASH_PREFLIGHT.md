# Town cash preflight uses the verified reward plan

Only the existing 275, 276 and 278 cash-overflow preflight now reads the same StarterTown reward plan as actual granting and saved receipt validation. The city-tour 269, 270 and 271 preflight remains unchanged at its existing 50. Training273 retains the preceding published-plan migration. No admission, reward value, source file, task order or receipt schema changes.

The source is the already fully hash-pinned Town finish references. Current plans award 50 in all three cases; this change eliminates a duplicated data constant, not the task/capability guards. Missing Town plan fails closed rather than assuming a default.

The real Service test advances through the original journey, and before each of the three completions applies an explicit negative economy probe on its newly generated isolated fixture: cash=long.MaxValue-49. It persists through the normal Store validator, invokes Finish, requires the exact starter_cash_overflow rejection and unchanged in-memory and disk state, then restores the original fixture balance and persists before continuing the original reward golden. The injected cash is solely an overflow test boundary, not a legitimate earning history or game economy acceptance claim. Quest and source action history are not forged. Normal final Store reopen and all cold resource tests remain.

No listener, game, original GS execution, old user saves, or new task activation. Runtime copy has not been deployed.

Actual Release build completed with 0 warnings and 0 errors; the complete updated journey, nine new overflow assertions, Store reopen and cold children passed 104 checks. Earlier test attempts incorrectly treated Reply.Saved as a per-command write flag. The real rejection correctly returned Accepted=false, Code=starter_cash_overflow, Saved=true (existing state persisted). Only the assertion was corrected; failed logs are retained separately and not counted as success.
