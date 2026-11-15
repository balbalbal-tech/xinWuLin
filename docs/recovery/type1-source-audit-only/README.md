# Runtime row and Type1 source-audit comparisons

Three sources remove only source-provenance value comparisons from admission: runtime template row digest, Type1 table/helper/source pin audit values, and Type1 registry source/row digests. Type1 pin matching retains non-null objects, non-empty local/upstream paths and exact Ordinal equality. Existing audit-field schema remains where required; the runtime row digest remains optional audit metadata under its existing schema.

The closed skill/level sets, actual table-line indices, display/source identity, profiles, costs, exact damage records and coefficients, provider/contract/snapshot/defense bindings and dynamic configuration/entry replacement checks remain unchanged. No new execution authority, protocol or persistent receipt change. Other metadata gates, including Type1 originalGsCommit, remain; this is not a repository-wide removal.

Independent source reviews passed. Necessary csc-only checks:
- Shared: 2026-11-15 10:19:11.593899 UTC, 9.506 seconds, 292 C# / 459 pins, exit 0, one pre-existing informational diagnostic. INPUTS `768a8dec7a3426b46a7fb7686897cd575633998df6b016358cad9a99f436c050`; output `a69c65a5456ecd7af1db30f832f37aee20be3cc3fcf1fef8568bd6d52c0d3739`.
- Online: 2026-11-15 10:20:40.197372 UTC, 33.345 seconds, 987 C# / 1243 pins, exit 0, two pre-existing informational diagnostics. INPUTS `1406996e9f13a8552bb547ad479f6b22b4a804fc25318bf1e0b33850a6bb9a78`; output `504f69ce849dbf0b912e4793f3264bb0078c1cccaf94a28eaafc5e8b8e84da8f`.

Both checks retained all pinned inputs, had no warnings/errors or remaining process-group members, and did not execute their outputs. The Online runner's scope label was inherited from the source-location metadata predecessor; the listed manifest identifies this exact graph. Unchanged Client/API was not recompiled for this body-only Shared change. No original resources/templates were read or executed for this patch; no applications, Store, native runtime or Lua were executed. These are type checks, not full-application, resource-loading or saved-state acceptance tests.
