# Offline, bounded equipment-selection CLI

This is a new tool under `tools/EquipmentSelectionCli`, not a modification or security certification of the older all-table `tools/EquipmentCandidates` exporter. Both use the already-authorized friend assembly name `Jianxia2.Tools.EquipmentCandidates`; run the executable from the intended project directory. No production consumer, friend declaration, deployed selection or grant behavior changes in this batch.

## Contract

Build `tools/EquipmentSelectionCli/EquipmentSelectionCli.csproj` with .NET 8. The normal project reference points to the repository's actual BusinessHost. A `HostProject` property override supports an isolated, verified Host checkout; it does not copy the production parser.

Generate one inert selection:

    dotnet tools/EquipmentSelectionCli/bin/Debug/net8.0/Jianxia2.Tools.EquipmentCandidates.dll generate --source-root /absolute/CombatTestItems/Resources --output /absolute/existing-parent/new-selection.json --revision 7 --tuples 0/5/29,0/14/10001

Independently verify a candidate through the formal production consumer:

    dotnet tools/EquipmentSelectionCli/bin/Debug/net8.0/Jianxia2.Tools.EquipmentCandidates.dll verify --source-root /absolute/CombatTestItems/Resources --selection /absolute/existing-parent/new-selection.json

The source root contains `original/settings/item/{cap,cloth,ring,shoe,usable,weapon}.txt`. The production assembly's embedded canonical source manifest fixes all six full-file hashes, Git blobs, header identities and thirty-column schemas. A caller cannot replace the manifest or supply their own trust anchor. This is a selection generator, not an all-table exporter.

Inputs are 1–32 distinct, canonical nonnegative `genre/detail/particular` tuples, in requested order. Unknown, ambiguous, duplicate or noncanonical tuples fail. Each entry copies the verified original row and origin, then calls the actual `ParseSelection` and its private `Derive`. Only the exact `configured_equipment_model_unproven` result permits a second attempt with the existing source-only unmapped profile. Unsupported fields, numeric errors, known-model conflicts and other failures are never caught as appearance fallback. Finally the complete selection passes `ParseSelection` and `VerifySources` again before any output is created. No stat derivation algorithm is duplicated here.

Output is bounded to 1 MiB. It is not appended to or substituted for the deployed 28-item selection. It grants no inventory and proves no historical model, original skill, or playable appearance. A requested tuple must still satisfy the existing bounded NEW capability profile. The production selection limit stays 32; the bag remains 64 cells and CombatTest capacity remains 100000. Generation does not imply a nonempty bag can accept a selection.

## Linux filesystem safety

Only Linux is supported. The platform guard runs before native APIs. No Windows behavior has been executed or certified. Linux requires libc `statx`, `openat`, `linkat`, `O_TMPFILE`, and, if unprivileged empty-path linking is unavailable, `/proc/self/fd`. Unsupported filesystems or unavailable facilities fail closed; there is no named-temporary or overwrite fallback.

All user paths must be absolute canonical paths, without empty, dot, or dot-dot components or a trailing slash. Every ancestor is opened from `/` using a directory FD and `O_NOFOLLOW`; source and selection leaves also use `O_NOFOLLOW`. `statx` requires a regular file; FIFOs are opened nonblocking and rejected without reading. The anchored directory FD is retained for the operation, so a path rename does not redirect an already opened ancestor.

Each read takes exactly one `Length` snapshot, validates it against the budget before allocation, reads exactly that fixed number of bytes, then checks one trailing byte. Growth beyond the snapshot and shrinkage fail; changes preserving size still must pass the canonical source hash. The earlier multi-Length allocation race is not reproduced.

Publication creates an anonymous `O_TMPFILE` inode with mode 0600 in the already-opened output parent, writes and flushes it, then uses `linkat` to claim the output name atomically without replacement. Concurrent writers have one winner. Existing files, directories and symlinks are not overwritten or removed. The empty-path fallback links only the process's still-open kernel FD through `/proc/self/fd`, not any caller-provided symlink.

Failure cleanup closes the anonymous inode. It never deletes a path by name and cannot delete a replacement created by another process. File and directory handles are disposed on success and exception paths. This provides atomic visible publication, not a guarantee of directory persistence across power loss. After an interrupted process, inspect the output rather than assuming a nonzero process result proves no publication occurred.

## Tests and boundaries

Run `tests/EquipmentSelectionCli/test_cli.py` with `--dotnet`, `--cli`, `--source-root`, `--scratch-parent` and `--report` absolute or resolvable paths. The script creates a fresh private directory and retains evidence; it never opens a user save.

The black-box checks cover source-row hashes and all thirty columns, mapped and unmapped selection, a separate process's formal consumer, unsupported/unknown/duplicate/noncanonical tuples, 33-tuple rejection, whole-source drift, forged rows, model concealment, oversized inputs, FIFO rejection, source/output/selection symlinks, private output mode, no overwrite, six concurrent publishers with one winner, absence of named temporary residue and an unchanged default selection.

The diagnostic `self-test --input /absolute/private-probe-file` tests a fake stream that throws on a second Length call, growth, shrinkage, oversize and empty reads, the parser's 32/33 input boundary, 256 successful and failed file reads, and 16 failed publications to an existing name with no FD growth. It does not claim 32 arbitrary tuples are all supported, or perform gameplay/GUI/deployment tests.

## Verified result (2026-10-24 UTC)

- Linux black-box suite: PASS 39 checks, including one-tuple generation and regeneration of all 28 currently selected tuples followed by independent formal consumption.
- Six concurrent writers: exactly one winner; every loser reported the actual no-overwrite collision (EEXIST), not an unrelated parse failure.
- After warming the same runtime success/failure paths, FD count remained 36 before and 36 after 256 read cycles plus 16 failed publications. No allowance or forced garbage collection was used to suppress growth.
- The single-Length stream, trailing growth, shrinkage, empty and oversized cases all passed. All user-path symlink cases and FIFO input were rejected.
- Final build: zero warnings and zero errors. Python syntax compilation passed.
- CLI portable PDB: 6 current documents, no mismatch or unmaterialized document; PE CodeView and deterministic PDB SHA256 linkage passed. The referenced Host DLL/PDB exactly match the independently verified 584-document production Host copy.
- Only these six new tool/test/document files are deliverables. No source tables, deployment JSON, production C#, saves, generated selections, SDK or binaries are included.

The Linux suite is not a Windows execution result. The old all-table exporter is unchanged and its older filesystem handling is not covered by this verification.
