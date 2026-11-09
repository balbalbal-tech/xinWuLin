# Equipment-to-bag persistence boundary: complete quick validated

This independent test addition is based on clean main b40e2c878. It does not
include the uncommitted bulk-unequip capacity hint candidate, and does not change
production gameplay code, Client code, scenes, assets or the denied candidates.

The existing `quick` phase now includes equipment-to-explicit-bag-cell cases:
occupied target and stale generation rejection; failure before replacement with
byte-identical memory/disk and same-intent retry; failure after durable replacement
with stale-view suppression and cold reopening; exact destination and single
item retention; observational replay and conflicting-target rejection; exactly
one durable operation receipt. Fixtures create a fresh isolated owner and obtain
equipment through actual level/grant commands. They do not edit an inventory or
forge successful receipts to manufacture the persistence case.

The shared QA service adapter previously omitted BagMove and EquipmentBagDrop
when forwarding requests to the production item policy. It now forwards both
optional fields. This is test-fixture wiring, not a production service fix.

## Original and NEW distinction

The equipment and bag contents come from the existing source-backed catalog.
Explicit destination transport, atomic save/replay and test equipment issuance
are the project's existing NEW implementation, not a claim of original GS
transaction semantics. This change adds regression coverage only.

## Verification on 2026-11-09

Complete existing quick phase passed 465 assertions, including the new equipment
bag persistence cases. All five test source files (57,150 bytes, including the
capacity source) were compiled unchanged against 86 authentic cached production
DLLs from baseline b40e2c878. The test assembly name and original language safety
options were retained. No production code was changed or substituted.

The cached production DLL/PDB identities were checked; 1,619 distinct
non-generated production source documents matched the candidate, as did all 86
resolved project files and 301 resource source files. See source-compatibility.json
for the recorded inspection scope and aggregate hashes, and identity.json for
all five test source and 86 DLL hashes. The full earlier PDB document manifest
was not persisted. This is not a newly rebuilt full Host.

First attempt compiled successfully with zero warnings/errors in 2.43 seconds,
but could not load Jianxia2.Shared: Private=false references omitted runtime
dependencies from the test deps file. No assertions ran. That failure is retained
under evidence/equipment-bag-quick-20261109/attempt1.

The second attempt reused the same test DLL and original read-only dependency
symlinks, using standard dotnet exec --depsfile with the verified original Host
manifest and --runtimeconfig with the test net8 configuration. No original DLL
or deps file was edited. Host deps has 90 entries for 86 unique DLLs. The complete
quick passed in 12.79 seconds with exit 0 and no bounded failure. Source hashes,
DLL hashes and symlink targets were unchanged afterward (post-identity.json).

The unmodified common run_bounded.py enforced 120 seconds, 1,024 MiB group and
768 MiB process RSS. Peak RSS was 642,248 KiB group / 640,332 KiB process. The
shared runtime lock, 2.25 GiB preflight, 2.125 GiB early stop and 2 GiB reserve
were retained. Total new output cap was 10 MiB including earlier evidence:
2 MiB build/logs plus 8 MiB isolated temporary saves. Measured total peak was
2,330,624 bytes, output peak 458,752 bytes and temporary-save peak 1,875,968 bytes
(peaks need not be simultaneous). Lowest free disk was 2,444,562,432 bytes;
free disk after was 2,446,495,744 bytes. Successful tests cleaned their own
synthetic saves. No DLL, source resource payload or temporary save is published.

Reproduction packaging, both attempt logs, guard results, disk measurements,
full quick report and hash identities are in evidence/equipment-bag-quick-20261109.
Paths in evidence identify this cloud run and are not portable install paths.

Scope: actual in-process production service/store quick only. Capacity source
was retained but capacity was NOT run. This does not validate TCP, shared outbound
races, UI drag, Godot scenes, full Client, or original native parity.
