# Selector API and original / NEW boundaries

## Original control semantics carried forward

- `0xf75ea6 -> 0xf56b28`: selector config open; failure leaves initialized false and can retry
- `0xf75f0d`: Switch getter; only present value 1 enables. Missing Switch preserves existing mode, initially false in a proved cold state
- `0xf75f69`: Count default 0; indices 1..Count. `0xf75fdc` reads X_i with 256-byte capacity, retaining at most 255 data bytes. Missing/empty entries skip, not break
- `0xf760a3`: successful initializer marks initialized even for disabled/empty list configuration
- `0xf761af -> strcmp`: exact original query-path bytes, no case fold, separator normalization, extension, prefix or whitespace interpretation
- `0xf5a13b / 0xf5a159`: factory lazy init and fixed selector flag
- `0xf5a604`: stream lazy-init retry; it cannot recompute or upgrade the factory flag
- Target open failure / writable branch precedes readonly init. Zero-length stream returns before stream retry; short read also returns early

The static Python model remains the oracle, not an original GS dynamic execution. C# behavior matching that model does not remove the original static-evidence limits.

## Observation projection

`Recovered_SelectorObservation` is immutable. Its opened-byte factory:

- bounds and clones input, checks caller-supplied expected SHA256, and uses KIniFile
- keeps Switch status/value, defaulted Count, nonempty allowed X_i values after original byte truncation, and source SHA256
- does not keep the KIniFile instance, original buffer, unrelated settings or comments
- provides defensive copies for permitted path values only
- throws on wrong hash, malformed unsafe INI, unsupported NUL/overflow or budget violations; none are converted into KnownOpenFailure

`KnownOpenFailure` means the caller actually observed all applicable open attempts fail. `Unknown` means evidence is unavailable. These are distinct from a valid empty file: an opened empty file initializes with Switch missing / Count 0, while failed open remains uninitialized. No filesystem provider or callbacks are part of the API.

## Stateful load decisions

`Recovered_TableSelector(initialState)` requires an explicit initial state; there is no default constructor or imported warm-state snapshot. `Recovered_GetState().StateKnown` distinguishes whether diagnostic booleans may be interpreted. UnknownWarmState blocks readonly selection, even when the caller supplies known failures.

`Recovered_EvaluateLoad(pathBytes, observations, tableOpened, writable, byteCount, readSucceeded)` consumes observations in original lazy-init order. Input arrays are defensively copied; observation objects are immutable. The factory flag is nullable in diagnostics: null means classification stopped before it was established.

| Route | Meaning |
|---|---|
| PlainParserSelected | Proven state/observations select ordinary parser; content validation is still required |
| UnsupportedTransform | Original nonempty/full-read path would invoke unsupported pre-transformation |
| TableOpenFailed | Requested table did not open; selector initialization was not attempted |
| EmptyTableSuccess | Original stream returns early for zero length, even if SelectedTransform=true; conversion is not invoked |
| StreamReadFailed | Original short-read failure precedes stream-stage retry |
| UnsupportedWritable | Separate writable loader is outside scope |
| UnsupportedUnknownState | Caller cannot establish original cold/warm state |
| UnsupportedUnknownObservation | Required source observation is unknown |
| UnsupportedObservationBudget | A required observation was not supplied; not silently interpreted as missing |

Examples covered by tests: config absent twice yields original cold plain fallback with initialized=false; first absent / second present-enabled keeps this table's flag=false, caches enabled state, and permits next table to select UnsupportedTransform. After a successful init, new observations are unused and cannot silently hot-reload state.

The module returns Missing/OpenFailed diagnostics separately rather than claiming every plain route is healthy input. Empty/short-read routes likewise do not imply a runnable gameplay table.

## Internal-only audit edges

Two semantic helpers are internal and exposed solely to the friend test assembly: initializer and null-path selector. They reproduce the prior Python audit's direct-call edges, including repeated init appending paths and missing Switch preserving prior mode. Production code has no public reset/reinitialize/reload operation. The tests invoke this internal edge to cover Python case 19; this is not an automatic hot-reload feature.

## Explicit NEW safety choices

- input and query byte arrays <=8 MiB; NUL rejected by existing safe INI reader / query guard
- Count <=10000; cumulative retained paths <=10000; at most 32 distinct retained source hashes
- at most two explicit observations per readonly load; no observation supplier callback or hidden I/O
- missing observation / unknown source / unknown warm state fail closed instead of assuming cold missing
- invalid expected hash or unsafe malformed INI is an error, never an open failure
- per-instance lock serializes whole load decisions; this is NEW synchronization, not a claim about original KAes locking
- nonnegative observed byte count; no allocation or stream read is performed based on it
- diagnostic attempt count can increase for a rejected internal-budget attempt, while active mode/path/hash state is not partially appended

No keys, cryptographic parameters, transform bytes, original library calls or full-config export API exist. SHA256/SHA1 use in source integrity checks is unrelated to the unsupported original cipher. Test-only original package extraction stays in memory and verifies the same Git blob as the loose source.

## Regression scope

36 synthetic oracle cases / 39 steps cover: cold defaults, pinned Switch0 control, exact enabled matching, extension independence, case/slash/space differences, repeated failure, missing and non-1 Switch, missing/zero/negative Count, holes/empty paths, 255-byte truncation, cache/no reload, fixed factory flag, open failure, empty/short reads, writable, direct null and repeated internal init. Additional C# checks cover safety guards from Python case 20, proven source bytes, omitted/unknown observations, unknown warm state, input/output ownership, cumulative budgets and 100 serialized concurrent callers.

Actual original tests compare 38 allowed path values and two control fields using the committed projection. The full original xx_config body is neither embedded in oracle.json nor written to any test output.
