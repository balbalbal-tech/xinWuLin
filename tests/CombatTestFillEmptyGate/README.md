# NEW fill-empty equipment candidate gate

The client now applies the ordinary single-item equip gate's genre, bag-only
location and required-level checks before offering the existing NEW bulk
fill-empty action. The server's CanEquip flag is still required. A potion,
unsupported genre or too-high-level item alone cannot enable the action, while
an eligible later item can. Occupied slots are never replaced.

The client still sends only the existing action, without selecting authoritative
instances, changing equipment, constructing transaction fences, or saving data.
The Host recomputes its own candidates and validates every Equip on its private
inventory clone. This mirrors `CombatTestItemPolicy.FillEmpty`'s existing
non-potion / required-level filtering and the client single-item gate. It does
not restore an original GS bulk-equip algorithm or introduce new item eligibility.

## Focused validation, 2026-11-09

**121 pure assertions passed**, with zero compiler warnings/errors, using actual
production ItemGate and FillEmptyGate sources. Checks cover all five empty
slots, contradictory genre/level/server-permission facts, occupied slots,
eligible later candidates, malformed worn snapshots, no mutation, no invented
operation/CAS identifiers, and integer level boundaries. All inventory fixtures
are explicitly synthetic, not actual grants or authenticated snapshots.

The focused wrapper reused the already-built Shared DLL from the recorded
inventory work tree. The three relevant Shared source files (CombatTestProtocol,
CombatTestItemProtocol, CombatTestFillEmpty) match the current checkout byte for
byte; this is not a new Shared/full Client build. The source and assembly hashes,
wrapper and safe log are in `evidence/`. The wrapper has explicit local paths and
records this run; the repository-layout project is supplied but was not rebuilt.

The unchanged original resource guard and runtime lock were used with a 60-second
limit, 768MiB group / 512MiB process limits, 5MiB total artifacts, and original
2415919104-byte disk preflight / 2281701376-byte stop thresholds. The run took
3.51 seconds, peak group RSS 310172 KiB, process RSS 160164 KiB, no bounded failure,
and 4317184 bytes final artifacts. Minimum disk free was 2420891648 bytes.

No Host, network, save, Godot scene, original executable, renderer or native click
was exercised. No previous failed or resource-limited test was retried for this
new target. Source catalog and server policy were not changed.


## Later combined gate verification, 2026-11-09

The original evidence above retains its earlier worn-only ItemGate input hash.
After the separate bag-quantity rule, the exact same 121 FillEmpty assertions
were rerun against Gate SHA256 18650ed2d16b0c7a83e258c751e9653dd9c6079c6cd1f9e7e843e63ff3eb8871
and passed. The new combined run also passed 3551 ItemGate checks (3672 total),
with zero warnings/errors. New evidence is separately retained at
`../CombatTestItemGate/evidence/bag-quantity-20261109/`; no old evidence was rewritten.
This remains pure component validation with a pinned reused Shared DLL, not Host,
persistence, network, native UI or full Client validation.
