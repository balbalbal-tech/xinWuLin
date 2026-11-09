# Equipment cache lifecycle: current-source candidate

Current status: focused current-source PASS, 60 pure client contracts. Historical
results remain separately identified and are not substituted for this new run.

This test-only integration preserves the 16 assertions from historical commit
9b4edb63e629ec98c0a6a2d1115252c41cdcd359 and adds its three previously missing
real source dependencies to the current project. Existing current tests remain
intact. No production gate, cache, protocol, persistence or recovery code changes.

The synthetic fixture covers confirmed worn gear, character-generation rollover,
old full/unchanged reply rejection, a required new full snapshot even when item
hashes match, no cursor publication after rejection, new-generation cache reuse,
saved-dead/saved-alive protocol snapshots affecting item gates, and clear followed
by a required fresh full reply. It does not simulate actual server death/revival,
network loss, saved receipts, native UI input, or mutation-unknown recovery.

The previous source revision passed 60 pure contracts (44 existing and 16 added),
after two ordinary compilation failures. All three original logs and results,
disk records, runners and original report are preserved byte-for-byte under
`evidence/historical-20261108/`. These records refer to their historical source
path, which has since been retired with a verified standalone recovery bundle.
They are historical evidence, not current executable launch instructions. Do not
rewrite their absolute paths or infer that current main was tested then.

Current f7bb worn-item validation and the uncommitted FillEmpty candidate remain
unchanged. The historical fixture has quantity-one worn equipment and is
compatible with the current gate in the new focused run.
The separately prepared bag-quantity rule has not been applied here.

## New current-source focused run, 2026-11-09

60 assertions (44 existing + 16 lifecycle) passed with zero compiler warnings or
errors. The wrapper compiled current production component sources and the current
test, reusing a pinned existing Shared DLL rather than rebuilding Shared. All
prepared inputs were hash-checked unchanged after the run. The exact wrapper,
input hashes, assembly identity, log and guard/disk reports are in
`evidence/current-20261109/`. This wrapper contains explicit local paths and is
run evidence, not a portable clean-checkout launcher.

The original resource guard, runtime lock and disk thresholds were retained;
90s / group 768MiB / process 512MiB and total output 10MiB limits applied. Actual run:
3.52 seconds, group peak 352044KiB, process peak 201648KiB, final output 4841472 bytes,
minimum free 10538668032 bytes, exit 0 and no bounded failure. No optional real-Host
fixture inputs were supplied. This is not full Shared/Client/Host rebuild, live
transport, durable persistence, native UI or rendering validation.


Source-version boundary: the 60-contract run recorded here used worn-only
ItemGate SHA256 e67fe6822ba1afea2c020441b90d28b4597d90c2b72317768c8acf3a7c825d3a.
The later bag-quantity Gate SHA256 18650ed2d16b0c7a83e258c751e9653dd9c6079c6cd1f9e7e843e63ff3eb8871
was separately exercised by the 3672 ItemGate/FillEmpty checks, not by this earlier
WorldSync run. Do not promote this earlier run into testing the later Gate hash.
