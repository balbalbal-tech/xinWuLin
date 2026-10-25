# Remove redundant runtime row literals after source closure

The completed source closures now assemble supported rows directly instead of constructing a parallel hardcoded row and checking numeric equality on every first read. Frozen numeric equality has moved to the verification tool.

## Runtime changes

- Remove Luohan `MainX`, `ChildX`, `SubP` and `SubF` arrays entirely.
- Four root providers use a shared pure row factory from already-verified scalar/vector/table parameters: root35 levels1–7 and roots36/38/39 L1.
- Child177/178 levels1–7 use the same factory family with the already-sealed embedded snapshot.
- Table-owned UseAR/range/missile-wait fields are read directly for all12 existing provider IDs, including the six remaining rows whose other fields are not yet closed here.
- Remove runtime numeric old-row equality checks from root, child and table binding. Keep all cryptographic seals, schema/shape restrictions, source/catalog identity checks and closed provider-level gates.
- Move the unchanged `LuohanSourceRow` record declaration to its own source file so the actual row factory can be compiled and checked without Host/signature stubs. Namespace, property order, types and serialized shape are unchanged.

The source pins for all four root scripts are fixed by their existing server-table-default runtime templates, even under NEW-test-variant. The child snapshot has its existing exact SHA-256 seal. The table catalog retains its original sealed coverage identity. Therefore no arbitrary numeric profile is admitted by deleting redundant baseline comparisons.

## Retained boundaries and unresolved defaults

All original provider invalid skill/level guards and error messages remain. Ownership, registry topology, costs, learning requirements, RNG/arithmetic, receipts/save identity and NEW clocks are untouched. Arithmetic/selection tails and the entire Jiaye NEW-clock declaration were compared byte-for-byte.

Root subskill P/F remain the existing explicit zero values under the recognized root record shape (no subskill records). Child burst/next-wait zero and missile count1 remain explicit legacy values because this child snapshot has no such overrides; they are not generalized blank-cell defaults or newly claimed source mechanisms. Other child179/180/182/184/185 and Fuhu46 fields without the full scalar/vector closure remain in their existing bounded provider code. This cleanup does not convert unknowns into invented source rules.

No new resource, raw-source copy, project entry or deployment dependency is added. The learning-experience tranche is a separate prerequisite and is not mixed into this cleanup's changes.

## Verification

`tools/source-row-factory-integrity` links the actual production row type, source factory and existing source readers, without Host or signature stubs. It evaluates pinned source data and the existing sealed child resource, constructs all24 fully covered rows, and compares every field plus exact JSON serialization with frozen pre-configuration expressions. Baseline arrays exist only in this verification tool, never in Host runtime code.

All24 rows and serialized bytes match. Standalone compile: zero warnings/errors. The six remaining rows' three table fields were already proven against original master cells by the preceding table-parameter integrity tool; their remaining algorithms/parameters are unchanged here. All bind-call sites were enumerated and migrated. Actual Host integration compilation in an isolated copy of the parent semantic-integration tree, with the learning prerequisite and this overlay applied, passes with zero warnings/errors (2m01.31s). The root binder lazy factory is named `CreateLazy` to avoid a return-type-only overload collision; child/table binder signatures were also reviewed. The standalone verification project alone does not compile these integration binders. Publication remains parent-coordinated.

```sh
dotnet run --project tools/source-row-factory-integrity/SourceRowFactoryIntegrity.csproj -c Release -- <repository-root>
```

No gameplay, RNG, cast, Host entry point, original GS/Lua execution or learning transaction was run.
