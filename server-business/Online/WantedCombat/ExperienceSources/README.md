# Ordinary positive experience source

`settings/uplevel.txt` contains the **unchanged original 1,383 GBK/LF bytes** from
[balbalbal-tech/gs@5988037](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/uplevel.txt).
Git blob: `5bfe179827e1549ff43eb6aa71668dfb56fab64d`.
SHA256: `48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511`.
The file was copied from the existing verified static evidence, not re-fetched or
normalized. `manifest.json` records the provenance and finite evidence addresses.
Do not save it as UTF-8, normalize its line endings, or accept a changed table by
editing the manifest: the loader independently pins its length, SHA256 and Git blob.

## Exact catalog boundary

`OrdinaryExperienceCatalog.Load(root)` reads `root/settings/uplevel.txt` once, with
a 1,384-byte bound, and validates the bytes before decoding code page936. There is
no mutable parser entry or alternate table. All100 physical data rows are retained
in an immutable collection; row objects are immutable values. A level label is
checked against its physical position, not used to reorder the source.

For ordinary selector0, native loader `0xefaa76` reads physical row `targetLevel+1`:

- Threshold = column2 + 2,000,000,000 × column3
- Potential = column4
- Every column3 cell in this pinned source is empty and takes the requested zero default
- Column5 is absent; this catalog does not invent gate strings or other selector classes

Threshold access admits target levels1..100. Potential access preserves the native
accessor's1..99 boundary. Row100 remains inspectable and its threshold2e9 is the
ordinary EXP storage cap; it does not establish permission to reach actual level100.
`T(87)=477,764,379`, `P(87)=11`, and `T(99)=1,950,000,000`.

## Actor-EXP projection boundary

`OrdinaryExperienceProjection.Apply` requires actual level1..99, existing EXP0..2e9,
selector0, a finite **strictly positive** award, and explicit known predicate5,
predicate6 and signed32-bit configured global cap. Unknown state must be rejected
by the owning authority, never silently supplied as passing defaults.

The wrapper first clamps an award to2e9 and truncates toward zero. The result's
`Award` is the original double; `RequestedDelta` is that integer request before the
award gates and storage clamp. `AppliedDelta` is `After-Before`.

The configured global cap blocks when nonzero and actual level is at/above it;
predicate5 and predicate6 then block in that order. Negative nonzero caps also
block the admitted positive levels under this signed comparison. These known
native early returns preserve actor EXP, set `GateBlocked`, and are not exceptions.
The owning source execution can continue after an unchanged result.

Passing gates produce `After=min(Before+RequestedDelta,T(100))`. The result always
retains the actual level. The next-level threshold is neither consumed nor used
to reject the award; EXP may already exceed it. At the storage cap, positive
awards still correspond to the native add/write/clamp path even when the projected
balance is unchanged. A positive fractional award below1 receives the distinct
`ordinary_exp_actor_projection_fraction_truncated_to_zero` code. It is **not** a
claim of a complete native no-op: logging and shadow bookkeeping remain outside
this actor projection, and a native zero integer delta can reset that bookkeeping.

Zero, negative or nonfinite awards, unsupported selectors and balances/levels
outside the admitted domain throw explicit projection-domain exceptions. Those
exceptions do not assert general native rejection or semantics for those inputs.
The wanted caller separately checks its exact positive level×level×12 request.

These rules are static expectations supported by finite native bytes, **not
observations from running original GS**. No original binary runs in these tests.
No shadow EXP/level, logging, stat refresh, synchronization, callbacks, persistence,
or manual `LevelUp` is implemented here. The separate `LevelUp` helper increments
one actual level and has additional refresh/callback obligations; this catalog
must not be used to advertise that unavailable operation as complete.

## Tests

`tests/WantedExperienceRules` compiles only these two production source files. It
checks exact bytes, table indexing, immutable exposure, positive award vectors,
gate precedence, saturation and projection-domain errors. Its frozen JSON fixture
is copied from the existing static-evidence vectors. The harness tests only
`ModifyExp`; expected states following an explicit `LevelUp` are used as given
fixture inputs, never executed or simulated by this implementation.
