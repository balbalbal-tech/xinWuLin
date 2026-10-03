# Map100 optional inspection: independent read-only review

Reviewed 2026-10-03 UTC. Read `Recovered_MapInspection.cs`, its Bootstrap composition, `GsConfigInspect/Program.cs`, C# inspection tests and CLI test source, plus the existing staged FileSource/PAK read boundary. No code changes, builds, test execution, original GS execution, original-data rereads, servercfg content access, or worlddb/derivative access were performed by this review.

## Result

Source precedence, selection, status separation and descriptor-only output are sound by inspection. One resource-work limit issue was reported immediately: repeated selected-source decode failures bypass the new cumulative region-byte budget. The initial reviewed implementation should not claim that its 64 MiB limit bounds decoding allocations/work.

## Material finding: decode failures bypass cumulative region-byte accounting

Initial locations: `Recovered_MapInspection.cs:118–126,154–162` and the unchanged `Recovered_GsFileSource.TryRead` / `Recovered_KapkArchive.DecompressMethod2` dependency chain.

The map loop invokes FileSource extraction before checking `MaxTotalRegionBytes`. Successful output is hashed, then charged to `totalReadBytes`. If extraction throws, `Read` returns a selected-source-decode-rejected observation with no byte array; the loop increments rejected count and continues without charging anything to the byte budget.

The PAK decoder allocates `new byte[expectedSize]` before compressed-stream validation. Its per-entry maximum is 32 MiB. Thus a small supplied package can declare large outputs and repeatedly fail decoding. The caller can encounter many such region candidates while the map integration's cumulative byte counter stays zero. For example, multiple mounted archives with tiny invalid compressed payloads and large legal declared sizes remain within input-byte limits yet incur repeated output allocations. Existing per-archive total-declared-output bounds and the candidate bound keep this finite, but do not make it a 64 MiB cumulative decode-work bound.

Similarly, the existing ninth-8-MiB-region test proves rejection before parsing the ninth member, not before its extraction or hashing; that output already exists when the limit check runs.

Narrow remedies: stop the inspection at the first selected-source decode failure with `Complete=false`, or introduce an explicit decode-attempt/allocation budget based on selected entry size before extraction. A successful-read budget can remain post-extraction if documented accurately. Do not conflate retained JSON limits, decoded bytes accepted for parsing, and total attempted decoding work.

Regression: a first region with an invalid compressed payload and a later region should demonstrate the chosen failure bound. Preserve `SelectedSourceDecodeRejected`, zero additional absence, no fallback to later packages, incomplete status when stopping early, and null aggregate digests for an incomplete scan.

## Confirmed constraints

- Optional inspection is absent when not requested. Map100, ServerCount, and already-effective indices must be supplied together in the CLI. First effective index must be positive; no servercfg read or startup default is invented
- Worldset suffix is ServerCount in 1..16. Duplicate matching assignments are retained. No assignment match yields an explicit nonmatch result without querying `.wor` or regions
- The same successful mount list and supplied-memory loose observations are used for GS version and map resources. Loose exact/lowercase lookup remains ahead of package lookup; first matching package wins
- Selected loose metadata parse failure does not fall back to package bytes. Selected package decode failure does not try a later package
- Only a true FileSource miss becomes `AbsentRegionMember`. Present malformed files become `RejectedPresentRegionMember`; selected-source decode failures have their own status. Present files of 51 bytes or fewer retain the LegacyShortFile distinction
- Candidate count, queried count, readable count, absence count and rejection count remain distinct. Partial fixed-record digest is withheld. Candidate digest is only returned when all candidate bytes required by that digest were available
- For the fixed original-source witness, expected census is 540 candidates = 301 readable + 239 absent, with 38 fixed records in 36 regions. Implementation counts actual selected bytes; these values appear as test expectations, not production constants
- Fixed records retain raw 80-byte bodies, script payloads, coordinates, unnamed fields and source evidence. WorldCreated, NpcCreated and ScriptValidatedOrExecuted remain false. The output explicitly excludes random/dynamic NPC totals and full runtime semantics
- Map paths retain byte-oriented stems and original Y-major/X-minor enumeration. `.wor` paths are validated before lookup; neither metadata nor region virtual paths reach host I/O
- Base input enumeration consumes at most 35 items before rejecting over 34; map loose enumeration consumes at most 33 before rejecting over 32. Map loose files are at most 8 MiB each; all supplied inputs share the 512 MiB aggregate cap. Repeated package references reuse immutable archive objects
- Candidate cap 2048 is checked before region scanning. Region parsing limits remain 8 MiB per present file. The cumulative successful-read budget is 64 MiB. The 4096-record cap is checked before copying records into JSON-facing output; a single region parser may construct more descriptors before that integration check, within its own existing bounded parser limits
- CLI validates all selection options and explicit binding counts before host reads; per-file/aggregate remaining bytes are checked before content allocation. Explicit host paths are independent of INI/PAK-derived virtual names. The documented non-atomic symlink guard remains a limitation, not a hostile-filesystem sandbox

## Test review boundary

The new source tests cover explicit/no-match/duplicate assignment selection, first-source decode rejection, malformed loose metadata without fallback, source overrides, 51-byte present members, true absence, 2049-candidate rejection, 4097-record rejection, aggregate successful region bytes, bounded input enumerables, and original witness counts/digests. The producer owns execution and any updated pass totals.

No broader reverse engineering, original-data access, or business implementation is needed to close the resource-work finding.

## Producer resolution after review

The final integration now stops at the first SelectedSourceDecodeRejected, records the rejected candidate, and returns Complete=false. A two-candidate fixture with a corrupt first selected member asserts only one query occurs; no later-member fallback or second decode attempt is made. The mechanical Unsupported list and README identify this as NEW fail-fast behavior. Known bytes rejected by the region parser still count against the cumulative byte budget and retain separate present-malformed status.

The64MiB limit remains explicitly a post-bounded-source-decode, pre-region-parse acceptance budget, not a pre-decode work/total-heap cap. At most one further bounded reader output can be obtained before a byte-budget rejection; the existing reader limits a member to32MiB. These statements replace any implication that all decoder allocation/work is inherently capped at64MiB. Refreshed final test output is recorded in evidence/.

Independent final confirmation (2026-10-03 10:41 UTC): reread the fail-fast return, mechanical Unsupported disclosure, README budget boundary, and two-candidate regression assertion; the reported resource-work finding is resolved, with no remaining blocking finding in this review's scope. This confirmation is read-only and does not claim an independent test execution.
