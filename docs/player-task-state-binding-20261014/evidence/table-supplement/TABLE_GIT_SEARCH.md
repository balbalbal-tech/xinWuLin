# Task configuration: independent Git lookup supplement

Completed 2026-10-14 UTC. Read-only Git connector lookup and local byte verification only. The earlier sealed `REPORT.md`, `PINS.json`, and its bounded local-search finding are unchanged. This supplement closes availability of a fixed source table; it does not establish live GS loading or current Player task state.

## Found and verified

Repository identity was obtained from the existing restored `docs/gs-checker-cadence-20261013/PROVENANCE.json` (`native_gs.repository`), not guessed. It records `balbalbal-tech/gs`, fixed commit `5988037fa7f800370581c30c23d3b12a37655a9c`, and the already-known GS executable blob.

Official connector directory lookup at that commit found:

- Source: https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/player/taskid_status.txt
- Path: `settings/player/taskid_status.txt`
- Git blob SHA1: `c9d93bd498498e5870c5fec3647bc56a99939987`
- Size: 139423 bytes
- Exact local file: `git-table-input/taskid_status.txt`
- SHA256: `703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd`

Both size and Git's complete blob hash (`SHA1("blob " + size + NUL + bytes)`) were independently verified. No large repository/package download or binary execution was used.

## Connector encoding caveat, preserved rather than hidden

`github.fetch_file(encoding="base64")` returned base64 of its decoded UTF-8 text: 139709 decoded bytes, which did NOT match the official blob. Those bytes were rejected as original-file evidence. `fetch_blob` failed UTF-8 decoding, and the generic Git-blob fetch reported its UTF-8-only format limit; neither was an authorization denial.

Re-encoding the official connector's Unicode text as GBK yielded 139423 bytes and exactly matched the official blob SHA1 above. GB18030 re-encoding produced the identical bytes. This exact hash match establishes recovered bytes without accepting a lossy conversion or merely assuming an encoding. The original connector response and transport hash are preserved in `TASK_CONFIG_CONNECTOR.json` and `TABLE_OBSERVATIONS.json`; the verified source file is the separate `taskid_status.txt` file.

## Narrow static table observations

- 5902 logical rows: header row1, empty row2, then 5900 records with contiguous TaskId 0..5899, no duplicates or out-of-range TaskId.
- All first-five-column nonempty cells contain plain ASCII signed-decimal syntax; no high bytes or nonnumeric tails occur in these fields. Other text columns contain original GBK data and are retained byte-exact.
- Header order: TaskId, RecycleVersion, AccessCode, ClientModify, ClearFlag, _belong_system, _remark.
- AccessCode for task 0x339 (825,row828),0x33a (826,row829),0xa25 (2597,row2600),0xa26 (2598,row2601) is 0 in this fixed source file. Their RecycleVersion/ClientModify are 0 and ClearFlag cells are empty.
- 5652 listed keys have AccessCode 0; 248 listed keys have nonzero access codes. Thus the full real source table cannot be replaced by all-zero access configuration.
- Under the recovered loader rules, unlisted keys 5900..65535 remain -1 after loading this table; this is a static derivation, not an observed running-server snapshot.

Full counts and row observations are in `git-table-input/TABLE_OBSERVATIONS.json`. No task values, mission mappings or runtime owner identities were inferred from this configuration.

## Main-repository search scope

The fixed main root at `ba3ee95f840c21762610032d084eac8ac1a353b2` was listed. Its `config` tree `617bf5d09a224355c29254ab510625b9018c0903` was read recursively; it returned one entry, `truncated=false`, with no matching taskid_status path. Connector code search for `taskid_status` in `balbalbal-tech/xinWuLin` returned no results. That search targets the default branch, not an immutable fixed revision, and an empty search is not repository-wide absence proof. No exhaustive main/docs/research tree scan is claimed. Finding the exact originalGS file completed this bounded resource lookup.

## Read-only support for the existing configuration project

At the binding author's request, four additional existing main files were fetched at the fixed main commit and exact Git-blob verified: `Recovered.GsConfiguration.csproj`, `Recovered_ByteContract.cs`, `KIniFile.cs`, and `Recovered_KIniResources.cs`. They are under `git-table-input/main-configuration/`, with full blob/SHA256 metadata in `CONFIGURATION_PROJECT_FILES.json`. The already-pinned `main/Configuration/KTabFile.cs` completes that source set. No file was changed, compiled, or wired into Host by this lookup.

## Boundaries retained

The source table can now be supplied explicitly to a fixed-source configuration fixture/provider. A source table's availability and the prefix keys' access 0 do not prove that the current Player is loaded, its task slots are zero, the live server loaded this revision, or mission callbacks may be skipped. The actual file is no longer unavailable; live binding, parsing/load environment and runtime state retain their separately documented requirements.
