# Offline configured equipment candidates

This tool does not create a server, grant inventory, change the embedded deployment,
activate a skill, or edit the GS checkout. Run it against a complete GS checkout:

    dotnet run --project tools/EquipmentCandidates -- /path/to/gs /existing/parent/new-output

The executable has its own assembly name and an explicit Host friend declaration.
Its production Host reference supplies all embedded source/selection resources.
The six source tables must match the existing full-source manifest SHA, Git blobs,
header hashes, encoding and 30-column shape. Wrong or missing input aborts the batch.
At most 4 MiB per source file is read; each source table has the existing 20,000-line
limit. The final report is bounded to 32 MiB. There is no external network access.

For each unique weapon tuple, the tool calls the existing source verifier and the
actual production ParseSelection method. It does not reproduce the admission
algorithm or introduce an item-ID allowlist. Existing legacy, appearance and
configured items are classified separately. Production errors identify unsupported
fields, numeric/range violations or missing proven appearance. Unsupported fields
include the original column index and header, not an inferred mechanism name.

The output contains assessment.json and zero or more candidate-page-NNNN.json files.
Each page has at most 32 entries, at most 1 MiB, and at most the existing 100,000
weight allowance. Every whole page is passed through production ParseSelection.
These pages are inert alternatives, NOT files to append to the current deployment
or to bulk grant. They do not automatically retain the existing two configured
weapons. Activation requires a separately reviewed selection plus appearance
proof and capacity/grant design. Existing receipt identity and idempotency are not
changed. Nonempty inventory may lack space even when a page meets these bounds.

All validation finishes before output creation. A fresh staging directory is written
with CreateNew files and moved to the requested final path under the same parent.
An existing final file/directory is refused and never overwritten. Failed staging
is left for diagnosis; it is not a completed export. There is no resume or overwrite
mode. Native/game execution is not needed by this CLI.

## Current evidence and verification limits

An independent Python static analysis of the exact six pinned files found 15,710
source rows. With the current nine proven appearance bindings, there are zero NEW
fully admitted candidates beyond the existing two configured weapons. Another 87
rows satisfy the static base weapon field/range profile but lack proven appearance
bindings; 2,632 rows fail the unsupported-field boundary. The remaining rows fall
outside the weapon profile, are nonnumeric, or are already in an existing group.
This is NOT production C# parser execution and does not certify those 87 as usable.

This CLI has not been compiled or executed in the cloud task. No gameplay, issuance,
equip, unequip or save acceptance was run. Next work must prove resource mappings
and design selected-item issuance before enlarging the active configuration; it
must not silently grant thousands of source rows.
