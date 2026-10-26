# NEW medicine index snapshot consistency

`ConfiguredMedicineCatalog.Active` now captures one parsed index for active hash and archive mapping. `ArchivedDefinitions` captures one index for its lazy enumeration; policy/source reads remain lazy and authenticated. Explicit `Archived(hash)` still reads the current index once. No global cache is introduced, and no historical policies are eagerly loaded.

Previously a sequence created under valid index A but enumerated after valid index B replaced it would pair A hashes with B mappings and fail `configured_medicine_policy_archive_missing`. The component check deterministically reproduces this with disjoint synthetic policy archives; both complete snapshots individually load successfully. This does not authorize removing archives needed by existing saves.

Default source bytes, hashes, descriptor JSON and archive JSON remain unchanged. Policy hash verification still precedes unique-JSON/schema/source checks. The removed second index read means a concurrent replacement no longer substitutes a different mapping or its index-read errors inside that call. Missing/tampered policy/source files still fail closed. This is **index-only** capture, not filesystem atomicity, immediate disable revocation, or a cross-request snapshot guarantee. UI, Stage, request-definition guard, ownership, saves and gameplay are unchanged.

## Reusable component check

Build against an independently retained pre-change Host whose hash is supplied at execution. From repository root:

```sh
dotnet run -c Release --project tools/medicine-index-snapshot-check/MedicineIndexSnapshot.Check.csproj \
  -p:BaselineHostDirectory=/path/to/baseline/output \
  -- /path/to/repository/server-business/Online/MobileMedicine/Resources BASELINE_HOST_SHA256
```

`RepositoryRoot` defaults to two directories above the tool; override it when using an isolated overlay. The checker compiles the edited catalog against baseline dependencies (a **catalog component**, not an actual integrated Host or full service test). It writes synthetic index/policy fixtures only beneath its own build output. Do not point output at a production directory. No Stage, grant, persistence, or gameplay is invoked. Production whole-Host compilation/PDB/preflight evidence is supplied separately by the integrating parent.

Checks: default full descriptor/archive JSON parity, two independently valid complete snapshots, deterministic old lazy-enumeration failure, new captured A enumeration, next-call B visibility, and policy tamper hash rejection. `Active` reuse is additionally established by the narrow source diff; no nondeterministic race stress is used.
