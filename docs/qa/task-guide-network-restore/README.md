# Explicit restore protocol v7

Parent:3658d887998e8fee2c88ccd764a0b6c9d34d7aa9. Production changes are limited to
New_RebindGuideProtocol and NewRebindGuideFrameRoute. Restore=18 and Restored=11
are negotiated by a new v7 mode and the route's updated capability identity.
No Store, UI, client, login, movement or default registration changes are included.
The existing v6 client intentionally cannot negotiate this route until separately
reviewed and explicitly adapted.

Restore carries the same nonce, request watermark and complete root CAS as other
operations. Its action fields must all be zero/empty. No client position, reward,
qualification, operation ID or source evidence is accepted. It invokes only the
already verified explicit service restore on the actual selected map owner.
Ready never calls restore. Restored acknowledges the committed root only and must
not contain reward receipts, pages or task state. Only Submitted may report the
actual persisted reward receipt. Duplicate restore cannot append a second binding;
wire sequence replay permanently retires that reader. Existing faulted-Store
OutcomeUnknown handling is unchanged, with no retry or automatic replay introduced.

The test compiles the actual changed protocol/route, service and full Store/Core
sources, Directory, WorldSave and CombatSession/MapEntry dependencies;86 remaining
formal DLL hashes were rechecked unchanged. This is not a full Client/Host build.
It uses actual original1207, manual upgrades, native timed paths and original1267
ACKs to create Active. A real Directory cold open and same-TLS authorization enter
a new actual MapJournal. The one TLS reader then restores, visits the original
landmark, submits at the original NPC, rejects another payout/replayed restore,
and cold opens again to verify history and exactly one650XP reward.

This fixture binds Directory authorization to the real encrypted connection but
is not a production wire-login-prefix test. Preparation and movement use actual
server operations, not new playable client endpoints. It does not claim network
recovery after a lost response or fresh-join UI support.

## Verified result

69 checks passed in41.37 seconds with0 warnings/errors. The unchanged120-second,
1024MiB aggregate,768MiB per-process guard reported bounded_failure=null and peak
RSS554300KiB. The shared runtime.lock was held for the whole build/run. No failed
attempt, timeout, permission denial or resource protection occurred in this slice.
More than22GiB disk was available. `actual.log` and its result JSON record the full
build/test invocation and outcome. No generated credentials, private keys, DLLs or
test save roots are committed.
