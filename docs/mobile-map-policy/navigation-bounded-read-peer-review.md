# Navigation bounded read: peer review

Reviewed on 2026-10-26. **No source-review blocker found.** This is a read-only review; no build, checker, service or engine was executed.

## Exact scope

Input manifest `navigation-bounded-read-20261026/manifest.json` has SHA-256 `015fdb24ccc35e5233ea986f3cf4d663f2d36bf5cd4cae57a441f6e7e5714eb2`. All five explicit output hashes, byte counts and Git blobs were checked.

The only production file is `shared/NavigationMesh.cs`, output SHA-256 `b04d0e521ce52164c483ff118b10e1a1d87bd0cc48793fe63d71b3ea8012830a`, Git blob `a7de27426d92f1fc13d60162c49b432550dbc300`. Its retained preimage exactly matches the required radius revision: SHA-256 `19d3405e214c18429ee1623b41f85c2eca3263eada1faa0e9f4885e365de2d74`, blob `66405d19dde5cae8f0e3f0c0fa9763e4df410918`. Everything from `DecodePayload` through the end of the class—including the radius correction—is byte-identical.

## Findings

- `ReadPayload` opens one read handle, captures Length once, rejects an initial length outside 0..64 MiB before allocation, reads exactly the captured length and checks EOF. The validated upper bound makes the Int64-to-Int32 allocation safe. `Load` removes only its redundant independent FileInfo check.
- Zero-length input remains allowed by the byte reader and reaches the unchanged decoder. Plain `ReadPayload` still returns an empty array; JSON-consuming callers subsequently reject invalid empty JSON as before. The gzip branch is unchanged. Missing files still fail at open, rather than becoming empty content.
- Initial oversize retains `navigation_payload_too_large`. Truncation and observed extra bytes now fail with `navigation_payload_changed` before decoding; truncation preserves its inner EndOfStreamException. Other open/read failures are not swallowed. Opening now precedes size checking, so identical error priority for every permission/path/race combination is not promised. The handle remains held through decoding and is disposed on return or failure.
- Case-insensitive `.gz` selection and the decoded-output 64 MiB `navigation_expansion_limit` remain unchanged. These are input and logical expanded-byte limits, not a promise that total process allocation is at most 64 MiB. Same-length rewrites and changes after the final EOF observation remain outside the guarantee.
- No navigation identity, scene selection, supported-map admission, movement authority, geometry query or save behavior changes. The file does not intersect the reviewed-source pins in active V19.

## Consumer and evidence boundary

The existing shipping chain was checked in the exact source inputs retained by the final complete-client build: `BusinessMain.MobileBootstrap.cs:483,493` → `MobileOnePathState.LoadNavigation:31` → `NavigationMesh.ReadPayload`. Both caller files match their recorded source-input hashes. The loader still verifies the configured scene/native-navigation identity before constructing navigation; this is not merely an unused API or QA helper.

The recorded 16 checks comprise deterministic injected Streams, bounded temporary-file/gzip reads and two real navigation configuration loads. They cover single Length access, partial reads, growth, truncation, pre-allocation oversize rejection, the inclusive 64 MiB boundary and unchanged decompression limits. They are byte-reader/configuration component evidence, not engine, network or gameplay tests. The recorded isolated Shared compilation has zero warnings/errors; full integrated Host/client source correspondence and publication remain separate parent evidence. This reviewer verified source and artifact bytes but did not rerun those checks.
