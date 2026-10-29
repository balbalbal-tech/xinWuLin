# Verification and interpretation

## Actual executions

All five final source/test executions built with zero warnings/errors, returned their complete expected JSON, retained source pins, terminated owned process groups, released both serialization locks and reported no cleanup errors. Tests use explicit fake backing/native-call boundaries to observe read/write/control order. They do not run original GS, a Host, a Client or a map.

The handler's first actual attempt failed compilation because a test UID lambda's conditional expression used integer `8` where `uint` was required (CS0266/CS1662). The next generation changed only that test literal to `8u` and passed 12/24; algorithm and assertions were unchanged. The failed attempt remains preserved in the author workspace and is not counted as a successful execution. A prior cold-only count-expression typo was corrected before execution. No failing assertion was removed.

Published product/test files match the successful build inputs exactly. New project wrappers only change source link paths and the relative empty NuGet location; their complete source closure was statically resolved. They were not rerun merely to repackage already tested C# files. No CI claim is made by this package.

## Meaning of each result

* **Selector:** reads signed score, signed-short modifier, wrapped DWORD multiplication then signed division before checking positive index. Strict positive maximum, first-slot ties, final selected-index reread. This is not proof of a complete general threat/taunt model.
* **Retirement:** preserves repeated GOT/pool/owner reads, original action predicates and index-then-score clearing. Source constants 270 and 800 are integer branch thresholds, not established seconds or metres. The observed direct consumer is in a death/kill settlement context; no periodic AI TTL is claimed. Distance remains required. Stamp/modifier are not cleared by this operation, but other original full-reset paths do clear them.
* **Target handler:** weighted winner supersedes the supplied event source only if the original pool lookup succeeds. Missing winner falls back to source, not the next ranked slot. Two UID calls, fresh clock reads, signed comparison/wrap and partial side effects on later failure are preserved. It writes target/time fields, not heading. `E09D90` in source comments is the inclusive RET address; the pinned evidence interval includes it.
* **Notice gate:** source/ownership/relation checks use required original boundaries. The final relation must equal 8, not merely contain bit 8. Normalization is not a permission bypass. Slot8 receives the original input source object, not the candidate normalized for relation checking. This layer does not require a positive HP delta; the current NEW ordinary-facing feature deliberately has a different positive-damage rule.
* **Router:** both inputs are normalized before rejection; virtual+8 precedes +10, unlike the outer gate. Owner F20 is written before unsupported event/null-member returns. Event0/1/2 pairs, repeated token/adjustment reads and direct/virtual call ordering are retained. Member dispatch remains required; token49 alone is not authorization for any class or receiver.

The five results must not be added together and described as one tested original AI chain. No recovered component is silently wired into production. Future composition needs the same admitted backing, exact class/vtable/member domain, live receiver identity, owner and epoch/lifecycle proof, not independently fabricated successful delegates.
