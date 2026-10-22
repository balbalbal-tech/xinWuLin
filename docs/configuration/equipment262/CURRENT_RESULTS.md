# Current configured weapon combat and complete source configuration

Production source frozen: 31 files in `EQUIPMENT262_CURRENT_SOURCES.json`.
Exact modifications against baseline 261 are in `EQUIPMENT262_CURRENT_HOOKS.json`
and the accompanying unified patch. Sequential hook replay against that baseline
recreates all 22 modified existing files exactly; 9 files are new.

## Final lane results
- Full Shared: exit 0, 0 warnings/errors, 5.01 seconds.
- Host and its dependency graph: exit 0, 0 warnings/errors, 28.53 seconds.
- Full Godot Client: exit 0, 0 warnings/errors, 1 minute 45.05 seconds.
- Final production Host checks: 34 passed.
- Actual TCP, original full source configuration: 62 passed.
- Actual TCP, changed complete source configuration: 64 passed.
- Both deployments contain the exact same 72 DLLs, including the final test harness.
- Current lane is catalog 45 / world 53. Catalog 46 / world 56 plus medicine owner 3
  remains an integration gate, not covered by these lane results.

The second deployment changes only the complete 671896-byte GS table and its
trusted registry. Original `(0,3,10005)` cell 9 changes `20;40` to `200;400`.
All other raw rows and cells are unchanged. Full source identity changes from
`6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`
to `6dfc271b0f86a438d12cefe692b01ee9408296782711e1de01b0c96c884189b2`.
The final real GS3 hits deal 28 versus 314 damage, leaving 1412 versus 1126 HP.
Both ordinary grants use production random seeds; this is not a same-seed claim.
The source ranges are disjoint. There is no C# source pin change or different DLL.
`same-dll-config-source-e2e-r2.json` records every measured DLL hash and hit identity.

Both scenarios validate actual grant, wear, authenticated source set, strict view,
NEW display, actual opcode 187 submission and impact packets, no double effect on
replay, pre-replace write failure with unchanged live/disk state, disconnect
cancellation without damage/RNG, and a fresh Host plus real client cold login.
The source offer is pure preflight, committed with the other authentication
features and cleared on disconnect. Tests reject self-consistent unoffered source
identities, duplicate/unknown/nested malformed fields, 65 members, oversized offers,
wrong digests, and partial state changes. Registry tests reject duplicate entries,
path traversal, changed visual mapping, digest mismatch, and even a correctly
rehashed complete table that changes level eligibility outside the declared cell.

## Exact scope and integration notes
- Attribute authority is the complete original GS weapon table at commit
  `5988037fa7f800370581c30c23d3b12a37655a9c`, original blob
  `3b72aac497c8687abc3d743d7547ceb8c5904b3e`, not worlddb.
- Arithmetic is the recovered managed equipment/player attack module plus explicit
  NEW GS3 rules. Original server machine code was not reverified; its supported
  retrieval route was format-blocked and stopped. No original GS binary executed.
- Client identity 900005 is NEW and uses the separately proven existing 1001 visual
  alias. This is not an assertion that it was an original Unity/GS item identity.
- The declared capability includes the temporary eligibility override, known-zero
  modifier domain, base 10, and exact existing Dacheng 30 modifiers. It does not
  implement unknown magic attributes, sets, scripts, or general armor equipment.
- Protocol/source support never grants or authorizes combat. Grant source/template
  allowance and actual-session account/character combat allowance are separate.
- Current registry is deployment configuration. Entries default to empty. Its
  source files are full server tables; registered entries retain every column.
- This phase wires server option `ConfiguredWeaponCombatAdmissionPath` and trusted
  grant APIs. It does not claim a new public client grant command or GUI playtest.
- Source configuration is process-cached; changing it requires a restart, not a
  recompile. A current persisted source binding absent from the deployed registry
  fails closed rather than silently reverting to the original source.
- Do not overwrite shared files in root. Preserve items' 16 allocator hooks and
  skills' current catalog changes. Those 16 hooks match this source uniquely and
  do not touch owner 5/hash. Equipment owner 5 and medicine owner 3 are different
  records. Real combined validation remains for root.
- Switching from the configured blade to legitimate glove 1005 stops matching
  `IsEquipped`; owner 5 itself does not bar legitimate fist skill dispatch.

The latest user direction removes development-time old-save/client compatibility
as a requirement. Earlier evidence remains, but no new compatibility gate was
added. Current configuration/transaction/permission correctness is the gate.
No user credentials, synthetic account passwords, tokens, or saved worlds are
included in the candidate or Library backup. No Git commit/push or Windows work.
