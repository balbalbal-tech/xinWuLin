# Pinned offline skill configuration query v1

One read-only `sourceSkillId` / `level` lookup combines the **published V1 baseline, Int32 V2 shards, helper V3 cohort/audit and duplicate-key V4 cohort**. It reads only their already-exported JSON/gzip bytes. It does not fetch, parse or execute original Lua, execute GS, merge native table defaults, start a listener, or change runtime admission.

Python 3.10+ standard library only. From the repository root:

```sh
python3 -B tools/skill-configuration-query/query.py .
python3 -B tools/skill-configuration-query/query.py . --id 1793 --level 1
python3 -B tools/skill-configuration-query/query.py . --id 23 --level 1
python3 -B tools/skill-configuration-query/query.py . --id 118 --level 1
python3 -B tools/skill-configuration-query/query.py . --id 2444 --level 1
python3 -B tools/skill-configuration-query/query.py . --id 18 --level 1
python3 -B tools/skill-configuration-query/query.py . --id 713 --level 1
```

No ID/level prints the denominator summary. Both ID and level are required for a query. JSON is written to stdout. A declared-input integrity failure writes a JSON error to stderr, exits 2 and serves **no query**, including queries for unrelated IDs or older source versions. Unknown ID, missing script, unsupported level and outside-domain results are explicit non-readable data responses, not loader failures.

For repeated in-process queries, import `query.py`, call `load(repository_root)` once, then `index.query(id, level)`. The normalized index is immutable and each query/summary returns fresh JSON-ready data. There is no runtime Host integration or admission path.

## Versioning and intentional absence

`input-catalog.v1.json` is immutable and SHA-256 pinned in the reader. It identifies publication commit `d1e1b43dceaef920399412d5f3c6933dc2812647` of `balbalbal-tech/xinWuLin`, with original GS source commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Each file has its path, role, version, Git blob, stored SHA-256/bytes and canonical SHA-256/bytes. New inputs require a new reviewed catalog/reader version; directory discovery, latest-file selection and unpinned replacement are not supported.

The default profile `v4` declares **all 51 inputs**: master coverage, source index, 22 disjoint V1 files, 22 V2 files (pilot plus 21 shards), V3 cohort, V4 cohort, baseline closure, V2 shard catalog and V3 rejection audit. Every declared file is checked before an index is returned. The 22-file V1 closure deliberately uses cumulative batch-03 and disjoint inventory-04 through inventory-24, not duplicate cumulative batch-01/02. V2 batch-02's historical lineage hash remains checked; its four identities are checked against cumulative V1 batch-03.

`--profile v1`, `v2`, or `v3` explicitly selects an earlier prefix catalog and does **not** declare later layers. Later absence/corruption is irrelevant only when that earlier profile was explicitly selected. By contrast, `--version 1` requests historical results inside the selected profile and still validates every file that profile declares:

```sh
# Deliberately excludes later inputs: V4 may be absent.
python3 -B tools/skill-configuration-query/query.py . --profile v3 --id 1793 --level 1
# Still requires all V4-profile inputs; never falls back on a broken V4 file.
python3 -B tools/skill-configuration-query/query.py . --version 1 --id 1793 --level 1
```

Each returned observation carries `sourceVersion`, parser, artifact path/SHA-256, status, reason and records; `history` exposes earlier observations. A record unchanged since V1 retains sourceVersion 1 even in profile V4. V2 has an explicit normalized data-only success status because its published rows omit status fields. The V3 source audit supplies explicit rejections for unrecovered scripts (notably ID 2444's current curve-result-domain reason); V4 does not repair the remaining invalid levels.

## Counts and boundaries

| Profile | Readable master-row levels / 29,985 | Readable unique-script levels / 24,210 |
| --- | ---: | ---: |
| V1 | 27,326 | 21,776 |
| V2 | 29,767 | 24,032 |
| V3 | 29,906 | 24,151 |
| V4 | 29,946 | 24,191 |

All **2,895 master rows** are directly queryable. **2,835 indexed master rows** reference **2,420 unique script paths**, giving 415 extra alias rows; aliases are preserved, not collapsed. The level denominators above cover indexed rows/scripts only. There are 30,602 known-maximum master-row levels overall, including 617 levels belonging to non-indexed rows; five rows have unknown maximum and must not be assigned a fabricated level count.

The other 60 master rows retain original classifications:

- **41 `no-level-script`**: the pinned master's LvlSetScript field is literally empty. Five of these also have unknown maximum (IDs 18, 19, 20, 669, 2006). This does **not** claim default-only behavior is implemented or playable; native table-default precedence remains unestablished.
- **19 `missing-exact-path`**: nonempty original paths absent from the pinned source index's exact-path resolution. No alternative path is guessed.

Both classifications include original raw path, raw-row SHA-256, source line, maximum and separate `levelDomainStatus`. They are distinct from the **19 unsupported unique-script levels** still present among indexed scripts: 11 curve-result-domain levels and 8 malformed magic-record levels. Alias expansion makes these 39 unsupported master-row levels (30 Dragon alias levels, one ID 2444 level and eight ID 222 levels). None are repaired or promoted. All results state `grantsRuntimeAdmission: false`; the existing 26 runtime-cost rows and runtime admission are untouched.

## Fail-closed and resource bounds

- At most 64 files; at most 2 MiB stored bytes / 12 MiB canonical bytes per file; at most 12 MiB stored / 40 MiB canonical total. Actual V4 inputs are 6,276,400 stored / 28,252,576 canonical bytes.
- Bounded reads and bounded single-member gzip decompression; no unbounded `gzip.decompress` in the consumer and no decompressor flush. Reject truncated, concatenated or trailing gzip data and canonical/hash mismatches.
- Reject duplicate JSON keys, non-finite JSON numbers, symlink/nonregular inputs, relative traversal, partial rows/cohorts, duplicate master/layer/level identities, missing declared files, altered source identities, conflicting readable overlaps and inconsistent aliases across every declared historical version.
- Validate master/index/reference closure, baseline closure, V2 shard closure, V3 audit closure, parser lineage, original master/helper/index identities and V4 native semantics pins. Each record is category-ordered, bounded to 63 per category and 319 characters, with signed Int32 decimal fields.

The root argument is a caller-selected repository root; this is an offline data-integrity tool, not a sandbox against hostile concurrent filesystem mutation. It opens only catalog files beneath that root. It requires no network, Lua interpreter, .NET runtime or original scripts.

## Verification

```sh
python3 -B tools/skill-configuration-query/test_query.py . --report /tmp/skill-query-tests.json
PYTHONPYCACHEPREFIX=/tmp/skill-query-pycache python3 -m py_compile \
  tools/skill-configuration-query/query.py tools/skill-configuration-query/test_query.py
```

`verification-report.v1.json` records the cloud-only run: exhaustive stored-record comparisons for all four historical versions both through the full index and their explicit profiles, every master ID, alias equality, remaining-invalid reasons, physical pin/missing/canonical corruption, partial/duplicate/overlap failures, optional-profile behavior, gzip/JSON/path/budget bounds and immutable query results. These are configuration integrity checks, **not** original execution, gameplay validation or production/runtime acceptance. No existing source artifact is rewritten.

Existing `tools/skill-configuration` indexes master fields and the 26 admitted costs; `tools/skill-literal-levels` and cohort tools export/validate artifacts. None provided this complete offline V1–V4 consumer. This tool reuses their published artifacts rather than duplicating their evaluators or changing those tools.
