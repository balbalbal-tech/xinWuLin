# Reviewed task interaction cancellation

Base a5d52deeaf8b21574a94bb4a1a09608d6db997e4. The combined Store exposed Prepare/Confirm but lacked a cancellation operation, unlike its ordinary Generic task adapter. The new CancelReviewedGuide1267(owner,expected) requires the current authenticated lease, exact root snapshot and entered reviewed session, then clears the contact issue-root binding and calls the real Core's CancelContact, which also cancels the pending GuideVisit proof.

This is transient interaction cancellation, not task abandonment. It neither changes root revision/hash nor deletes task progress or grants rewards. Repeated cancellation is safe. Normal fresh preparation can continue after cancellation. Existing profile/schema/manifest and old independent helpers remain unchanged.

The actual test covers absent-session rejection, contact cancellation and repeated cancellation, old contact rejection, fresh accept, stale-root cancellation rejection, visit cancellation, old visit rejection and fresh Ready completion. Existing actual manual upgrade, original NPC/landmark/native timed movement, equipment/XP preservation, cold history and rehashed prior-root negative remain covered. The same original120s/1024MiB/768MiB guard applies; results are in build/run logs.

All86 formal DLL pins matched. Actual Store/Core and source binding are compiled; unchanged formal dependencies are verified. No fullHost/Client/UI/TCP integration or GS261–267 execution is claimed. No old stores were migrated or protected runs repeated.

Result: production component build8.53s,0warnings/errors; actual run29.33s,38checks pass. Peak group389996KiB for build and284616KiB for run. No guard trigger. Temporary fresh root was outside Git.
