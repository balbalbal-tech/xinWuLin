# Regression evidence

Final Debug and Release each pass 71 tests with zero warnings/errors. Tests execute the actual published task getter/setter against strict explicit byte storage and synchronous mission/configuration/diagnostic fixtures. They do not simulate a weaker task setter or execute original GS code.

Coverage:

- Manager getter: one GOT read, actual object-address result, no object-byte dependency, observed zero, fresh subsequent calls, and unavailable GOT failure.
- Scalar: exact read/store trace, equal/wrap/sign-boundary differences, captured global/counter identity, original Player address, no resampling after callback mutations, and exceptions at each read/store boundary.
- Counter wrapper: zero-only K1 guard; fresh live K2/K3; separate invalid signed getter/setter behavior; valid key0/65535; V=0 short circuit; negative/max/min wrapping increment; three distinct keys with separate destination old value.
- Cross-callback mutation: manager key changes between reads, getter-read callback changes K3 and source slot, unrelated GOT changes do not replace saved manager, config callback cannot replace captured K3/requested value, task owner changes do not replace saved P, mission callback changes destination/owner for subsequent live observations.
- Genuine setter effects: protected access0 mismatch and fresh second diagnostic config read; normal rejection allows caller continuation; needSync0 stores even equal destination, invokes eligible mission, skips change-event/send, and still loads late owner/link eligibility.
- Exception prefix: failures at K1/K2/K3, getter/destination/config/access/write/owner, missing task/mission/link mappings, diagnostic/log callback mutations, and mission callback throw. Stores and completed callback effects remain committed without retry or rollback.
- Explicit caller composition: an earlier queue-prefix fixture changes manager/task before subsequent leaves; an earlier conditional fixture changes scalar fields; normal setter rejection allows later scalar execution. These tests are not complete WorkA/WorkB or visit-qualification tests.
- NEW checked opaque-address formation occurs at its reached point after K2; K1 zero does not prevalidate an unreached Player address.

Eighteen production mutations each build successfully and fail a named semantic assertion:

1. Extra manager pointer dereference.
2. Positive-only K1 gate.
3. K2 cached from K1.
4. K3 cached from K2.
5. Invented K2 zero guard.
6. Invented K3 zero guard.
7. Positive-only captured V gate.
8. Checked increment instead of wrapping32.
9. Skipping setter when the increment becomes zero.
10. needSync changed to1.
11. accessCode changed to9.
12. Task owner substituted for saved Player.
13. Real setter bypassed by direct raw store.
14. Setter exception swallowed.
15. Accepted-frame +1c substituted for raw +24.
16. Checked scalar subtraction.
17. Invented division into seconds.
18. Prior sampled before raw counter.

`logs/negatives.json` records each mutated source hash, build exit0, run exit1, required test failure and all observed failures. Each mutation runs against the same 71-test harness. All fixed-main dependencies remain unchanged throughout. The original production file is restored in a finally block and checksum verified before final Debug/Release builds.

The static verifier checks the report/PINS, all retained bounded-study file identities, six contiguous ASM ranges totaling338 ELF bytes, and six fixed-main dependency blobs without executing the original binary. Portable-PDB audit checks actual DLL CodeView identities, embedded PDB SHA256 and every retained source-document hash, including generated sources. Final artifacts and the exact overlay are separately enumerated, so build dependencies and binaries are not mistaken for proposed existing-file edits.
