# Generic source-relation configuration index

This follow-up makes the all-row relation configuration queryable through the actual `SourceSkillConfiguration.Current.Coverage.Relations` consumer. It does not change generated source bytes, the Host project, execution admission, skill ownership, rendering, or launch modes.

`SkillConfigurationRelations` indexes all 2895 source rows, five raw relation fields per row, reverse references, and the existing generated learn-list declarations. Each relation is bound back to its exact column index, column name and raw cell before indexing. Positive numbers are explicitly candidate source references, not inferred native execution semantics. Empty, negative, nonnumeric and unresolved values remain represented; nothing becomes an invented ID or a zero-cost default.

The current pinned data contains 952 positive numeric candidates: 949 resolve to a master row and 3 do not. The unresolved values are FormerSkillID 35876 on source rows 38 and 39, and FormerSkillID 38951 on source row 42. Their raw values remain intact and unsupported; this does not assert they are malformed original data, because packed/special native semantics have not been established.

There are 604 explicitly generated learn-list parent/derived declarations. `DeclaredRootCandidatesFor(id)` returns only directly declared parents already classified as root candidates. It does not infer cast chains, compute an execution closure, reinterpret FormerSkillID direction, or traverse cycles. Callers get read-only collections; unresolved references are available separately for diagnostics.

Configuration-only checks compile the actual Shared project and the real configuration compiler/consumer. Every resolved forward reference has its reverse entry and every declared learn-list relation has its reverse parent entry. The real embedded loader creates the index for all 2895 rows. These are schema/integrity checks, not functional skill regressions. The six Type1-primary L1 registrations and five source-primary visual registrations remain unchanged.
