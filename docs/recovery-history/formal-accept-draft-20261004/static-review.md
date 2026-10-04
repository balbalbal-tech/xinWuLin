# Static review only

The exact restored before hashes matched before any reconstruction. Eight draft
files were reconstructed in a new isolated staging directory; the restored
target was read-only throughout. The lost pre-replacement draft was uncompiled
too; no earlier test claim was carried forward.

The independent read-only review found no concrete double-close or repeated
decrement in the fixed intended chain. It confirmed the immediate rollback
UnInit-return journal, transfer of old closing/ordinary borrowing authority,
registration's explicit successful-epilogue retirement bypass, and the matched
cleanup-only session after acceptor shutdown. This is code review, not a claim
that the code compiles or runs.

Two qualifications were retained:

- The first review found that the old arena knownness-copy method still read a
  transferred body. The reconstruction now adds an entry-specific installed
  refusal; underlying RequireLive and the Release identity checks are unchanged
- The unchanged internal Release-journal primitive has no independent guards.
  Its sole production caller remains the fixed Release implementation. This
  draft does not claim security against arbitrary friend/internal callers

Recovery-time corrections include the independent rollback return journal,
skipping the entire registration RetireAll epilogue after successful commit,
explicit preservation of initiating exceptions while cleanup proceeds, distinct
source-local fd/initialized observations, actual buffer/data/source-prefix
validation before transfer, and the cleanup-retry method's internal visibility
for its separate public fixed service. No prior runtime result proves any of
these changes.

The original allocation address0x1355000 is shared by _Znwm/_Znam. The source
deallocation address0x13543c0 has free/cfree/__libc_free/_ZdlPv/_ZdaPv and nothrow
aliases. A direct call to those addresses does not uniquely prove new[] or
delete[] syntax; the draft preserves addresses and observed order only.

The source return and direct-call evidence is pinned to the complete original
ELF SHA, small region bytes and whole-function hashes. The source helper only
stores -1, -2 and1 into its return local; the separately named NEW cleanup retry
count is not a recovered helper return.
