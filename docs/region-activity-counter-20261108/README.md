# Dynamic region activity at the finite missile creation boundary

The recovered signed region+1F80 is not a permanent boolean or a countdown in seconds.
5d6e20 sets values<=18 to19, otherwise adds1 with int32 wrapping. 5d6e60 decrements
only values>18; otherwise it calls a diagnostic without changing the value.
The reached tail at6cee74 decrements only1..18. Transition1→0 enters further cleanup.
No claim is made that every tick reaches this tail or that18 means18 seconds.

`RegionActivityCounter` owns that field and implements these three reached slices.
The remove false result denotes the diagnostic boundary; native logging is not run.
The tail zero result denotes the cleanup boundary; member/template filtering,
0xFA1 allocation and queue delivery are not performed. Callers must handle that
boundary before claiming to have completed the source function. This is not a
resumable full region-update machine or an automatic scheduler.

`MissileCreationSlice.BindRegionActivity` holds the same field owner, and each
creation reads its **current** nonzero predicate. This replaces a fixed observation
for that region's creation gate without changing existing snapshot callers.
Negative signed values remain nonzero for creation, even though the tail skips them;
int.MaxValue add wraps to int.MinValue. No normalization to bool or positive count.
The private membership list remains the existing finite list owner. Its migration
readiness snapshot is not updated; no migration API is exposed through this creation
owner, and this addition does not claim dynamic readiness for the separate migration
component. Single-threaded explicit-owner discipline remains required.

No NPC event is inferred: source6ceffc/6cf0d2 call getter6d8688 on NPC+1924 and only
nonzero values trigger activity add/remove. These runtime entry points are untouched.
Initial field values remain explicit observations, not implicit world activation.
The test's explicit reactivation after a zero-boundary is a separate function-call
fixture, not a simulation that skipped and completed cleanup.

Validation: 24621 checks covering signed thresholds/wrapping, 4099 input values,
creation blocked at0, enabled at19, decay through18..0, no synchronous object release,
and subsequent explicit reactivation. Existing creation1625, release8588 and
initialization6556 regression checks passed. All four standalone builds had zero
warnings/errors. Fresh full derived hash/FDE/function pins:6 functions2936 bytes.
No original binary execution or full Client build; no frozen runtime file modified.

Evidence copied from research commit2f0a2400fb435243228be792eed787e4824de46f.
This component is connected to the finite creation owner, not Host or the live world.
