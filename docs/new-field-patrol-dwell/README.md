# NEW idle-patrol waypoint dwell

Only the already-enabled narrow idle-patrol profile changes. A live idle actor pauses for 750 server-clock milliseconds after the authoritative mover confirms that it reached an admitted waypoint. This is a NEW presentation/behaviour choice, not an original GS patrol parameter. The existing 250 ms scan schedule remains, so movement resumes on the next eligible scan rather than promising an exact animation-frame time.

A blocked route skips the waypoint without pretending to arrive. Proactive sensing and player-hit aggro do not wait for the dwell; entering any non-idle mode clears it. A new monster generation clears it. The previously published player-death return-home behaviour remains intact. Default configuration, map/prototype scope, path/leash validation, damage, strike permits and cooldowns are unchanged.

Actual Online type compilation passed on 2026-11-15 at 04:54:58 UTC in 35.583 seconds: 961 real source files, compiler exit0, no warnings/errors and one existing informational diagnostic. The 1211 pinned inputs remained unchanged; the compiler process group ended. Output SHA256: d3acca22489a56b2ccbbcba7879ee2f34c3390175b7414b5b07c371588c4bb0f. The joint type graph also included an independent Gas-recovery candidate, but no Gas sources are included in this three-file package. No output application was executed.

Source review covered monotonic time, reached-versus-blocked paths, immediate chase acquisition, death return, generation changes and retirement cleanup. Native/server patrol behaviour has not been executed or accepted.
