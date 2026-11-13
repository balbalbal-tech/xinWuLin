# Ordinary movement Stop / active-cast ordering

Test-only, no production change or newly established bug. The recorded run passed
three groups, 15 behavior assertions and a separate real DTO gate with18 checks.
Both stages exited0 in1.583 seconds. All11 compiler warnings are preserved
(CS0649 x3, CS0169 x6, CS0414 x2); zero errors. These are unused/unassigned fields
in the selected controlled partial, not native-engine diagnostics.

- Stop sends movement intent, not cancellation of a cast already sent.
- A cast reply can advance the current ordinary owner from position1 to2.
  An admitted Stop projection at2 retains that owner; a projection at3 retires it.
- If Stop's newer position is processed first, an old valid cast reply cannot
  consume the new state-read request. Its own current response is a positive control.

Actual source was fixed4a58e6a3. The25 source/QA bindings remain unchanged through
the recorded publication chain to80cbb1f5, but that newer full graph was not run.
The15 fixture files are byte-identical to the actual compiler inputs. Eight are
whole production files; three assemble exact bound members/fields. The remaining
files are DTO inputs, Program, explicit facade and global usings.
Original source comments retain preparation-time wording; logs/RECORDED carry
the subsequent actual result. EXPECTED is an oracle, not a substitute for a log.

Read-only validation from a matching checkout:
    python3 -B tests/OrdinaryStopCastOrdering.Checks/validate_recorded.py --repo . --models

Without --repo, validation covers recorded files and assembly fragments only;
it does not assert that a checkout's production files still match.
COMPOSITION and SOURCE-BINDINGS check complete whole files and exact extracted
byte ranges against the25 version-bound repository sources when --repo is given.

Transport Send, UI, view, clock, gesture and unrelated observers are disclosed
facades. Real Match, both handlers, owner gates, tracking, retirement, cooldown,
event receipts and feedback are linked. Read-refresh is throttled; group3 current
owner setup is explicit, not a real refresh pipeline. See BOUNDARIES.md.
No Main/Host/native/engine/input/network/Auth/Store/original701/1267 execution;
no server-arrival ordering, skill cancellation, original11046/cast-ID equivalence,
or39/42 permission change is claimed.

## Reproduction preparation only

Supply an existing matching SDK8.0.428 and the exact Shared DLL/PDB identities in
RECORDED. No package/resource download or compiler invocation is performed:
    python3 -B tests/OrdinaryStopCastOrdering.Checks/prepare_reproduction.py --repo . --sdk /path/to/dotnet-8.0.428 --shared-dir /path/to/dependency --out /path/to/fresh-window

This writes a fresh374-pin csc/checks plan, not the historical411-pin window.
A preparation was verified; that portable plan was NOT executed. No generated
binary is distributed. The original successful Shared stage came from a window
whose later client stage OOMed and overall status remains FAILED. Reusing that
library is not a claim that the historical client compile succeeded.

history contains path-tokenized actual plan/receipt/calls. Execution-policy
request fields are omitted; original hashes remain distinct from projection
hashes. Raw versus projected warning-log bytes/hashes are listed separately.
The runner bounds stage/whole time and8MiB logs and reaps only its own process
groups. It is not an OS/network/RSS/disk sandbox or global cleanup guarantee.
