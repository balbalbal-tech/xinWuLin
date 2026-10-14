# PlayerPreCheckerSegments

Isolated source composition of the three pre-checker intervals behind the existing
PlayerLifetime boundary interface. See docs/player-prechecker-segments-20261014/
RECOVERY.md for source pins, exact scope, ownership and validation.

Supply the finite task/config objects, one strict shared external storage provider,
all reached business/date/task/queue providers, stable intrusive-list mappings,
remaining Lifetime boundaries, and an explicit queue iteration budget. Providers
are synchronous and mandatory. Construct `New_PlayerSegmentMemory`, then
`Recovered_PlayerPreCheckerSegments`; use both with the unchanged
`New_PlayerLifetime` and a real checker call binding. No Host wiring is included.
