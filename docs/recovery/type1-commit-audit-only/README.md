# Type1 source commit label: audit only

`SourceType1PrimaryParameters.Parse` still requires `originalGsCommit` as a non-null string, but no longer rejects it for differing from a historical repository commit. This label was not retained in the parsed parameter object. Schema, purpose, source paths, six L1 capability bindings, actual damage-record checks, and current configuration identity remain unchanged. No Shared API, protocol, or persisted identity is changed. The separate Shared configuration field and other source gates are not changed; this is not a claim that every provenance gate has been removed.

## Verification

The exact production source SHA-256 is `855b64afecd1a2ded8460140e23b62c8bd696c669db12e573d6cb91e3f8782f9`.
A complete Online type compilation of 987 C# sources / 1243 pinned inputs began at 2026-11-15 10:40:12.219120 UTC and finished in 33.540547 seconds with exit 0. Diagnostics: zero warnings/errors, two existing CS9236 informational messages, empty stderr. The runner recorded unchanged inputs and no remaining process-group members.

Input manifest SHA-256: `cbaae12d6a3aa71d15ea239e3f4fc4ce4feacd1dc6b4363dcd442fb75fdfe6eb`.
Output SHA-256: `ed109dc22a347c757cf86fc6d80700c0394539f12d42d881a04df06e088bb20e`.

The output was not executed. Unchanged Shared and Client code was not recompiled for this change. No Host, Store, source Lua, game, native UI, real save, or network acceptance test was performed. This compilation does not prove runtime behavior or original-game equivalence.
