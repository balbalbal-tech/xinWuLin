# Background map post-install timeout

The non-staged background map path checked the existing 100-second preparation deadline before synchronous installation, but did not check it again before final roster acknowledgement. A synchronous install that crossed the deadline could therefore acknowledge after the deadline. The staged path already checked after its final mount.

This independent one-line production fix checks the same elapsed deadline after installation and before ACK. Expiry follows the existing recoverable failure, world retirement and prepared-resource cleanup path. It does not interrupt a blocking Godot operation, impose a hard frame budget, add retries, alter the threshold or grant new permissions. It contains no loading-stage notice changes.

Source review passed. A fresh full Client C# compilation includes the published portal directory-state filter and two independent candidates: this timeout fix and the skill-slot destination-label change. This batch contains only the timeout production change. Compiler exit 0, no warnings/errors; 12 pre-existing CS9258 informational diagnostics. No game output, Godot engine, resource or network scenario was executed. Actual long-install timing, engine cleanup and real admission remain native/online acceptance work.
