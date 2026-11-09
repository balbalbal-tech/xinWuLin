# Task 1267: separate isolated and same-root level authority

The old GuideOnly 1267 VisitRecovery is intentionally strict. Its original
NewGuide 1267 VisitStore permits only position changes in the source root after
acceptance and hashes the remaining source body. A level/XP change is outside
that isolated adapter's policy, so relaxing the old helper globally would be
incorrect. Both original files remain byte-identical to their recorded pins.

Schema 16 is different: the same authoritative Store owns the level ledger,
quest journal, live map owner and exact prior root. Its 1267 visit was reusing
the isolated helper, rejecting a legitimate manual upgrade after acceptance.
This slice introduces a private combined-Store 1267 visit validator with the same
source/identity/phase/hash/radius/root-proof checks, but permits monotonic level
progress from that actual shared root. The old helper and its callers are not
changed. Only the combined journal dispatch selects the new private validator.

Validation compiles all actual Store and Core source. A fresh real character
earns 1207's 70 XP, upgrades to level 3, accepts 1267, then spends actual available XP
to reach 4 before native timed movement to original landmark 8. Visit must persist
Ready with zero guide rewards, preserve equipment and exact level receipts, and
survive complete cold history validation. A negative reuses the real resulting
transaction against the old helper and requires its old level-scope rejection;
this does not supply a fake positive world authority.

No old save is edited, no profile/manifest identity changes, no GS 261–267 hook is
opened, and no task 650 XP is granted. Full Host/client/TCP/UI are outside this
component validation. Guard remains 120 s/1024 MiB group/768 MiB process, serial with
the other lanes. The equipment lane's new fresh profile is on its own fixed
branch and is not implicitly included here.

## Results

Before the combined-only repair, the actual source build passed in 8.78 s and the
fresh run passed 22 checks, including the real 3→4 upgrade, before visit validation
latched the Store fault. The ordinary failure took 28.58 s; no guard fired.
After repair, all actual Store/Core sources built with 0 warnings/errors in 6.27 s.
The real upgraded visit, preserved old isolated rejection and full cold recovery
passed 32 checks in 29.07 s. Peak groupRSS was 372392 KiB for build and 276352 KiB for run.
Both original independent source files still match their SHA 256 pins.

The new helper reports its pre-publication validation failures as Store conflicts,
consistent with the combined 1268/1269 validators. It is private to the combined
Store and is never selected for an old independent journal. Test data is kept
outside Git; only code and validation logs are committed.
