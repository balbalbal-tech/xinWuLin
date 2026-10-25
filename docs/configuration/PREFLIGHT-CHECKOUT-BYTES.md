# Offline preflight/query raw-byte checkout pins

The startup preflight hashes `expected.v1.json`, `expected.v2.json` and the 19
reviewed source/project files listed in v2. The combined skill query also pins
three documentation JSON inputs and its input catalog. They are outside the
existing `config/**` and runtime Resources byte-preservation rules.

Against main `2b01c7891b8ddfe89ca8066c746787f267db49e8`, all 21 startup inputs
and all four query inputs changed in an isolated `core.autocrlf=true` checkout.
The incoming query catalog is identified by SHA-256 in the adjacent report;
the other 24 inputs were fetched as exact base64 GitHub blobs and verified by
Git object identity. The 19 reviewed source hashes also match expected.v2.

The regression seeded a temporary repository with `git hash-object
--no-filters` and `git update-index --cacheinfo`, then byte-compared every
`git cat-file blob` result with its input **before checkout**. Thus fixture
staging did not normalize LF, CRLF or mixed data. With 25 appended exact-path
`-text` rules, the same checkout produced **zero mismatches**. Existing
attributes are preserved byte-for-byte. No source, manifest, runtime hash
checks, user Git configuration, compiler or gameplay behavior was changed.
No game tests or rebuild were needed or run for the attribute-only fix.
This verifies checkout portability of integrity-check inputs, not Windows game
or runtime execution.

## Existing worktree caution

Pulling attributes does not guarantee already checked-out files are rewritten;
a clean `git status` is not a raw-byte integrity check. Compare working-file
SHA-256 values read-only with the adjacent report (or a newer reviewed pin
manifest after deliberate source changes), then run the appropriate startup
preflight/query. The older runtime-resource checkout verifier is scoped to
config/Resources and does **not** cover these additional source/doc pins.

Do not normalize these inputs or weaken their checks. For a mismatch, inspect
and back up meaningful edits first. A fresh separate checkout of the correct
commit is the safest optional comparison/recovery path. Any targeted checkout
repair must be optional and performed only after preserving edits and verifying
the intended committed blob. This change performs no repair, mass checkout,
`git add --renormalize`, reset or global Git configuration change.

The adjacent JSON records exact paths, raw hashes and before/after results;
it is audit evidence, not authority to overwrite a later intentionally updated
source file. The new query catalog path may precede its tool's publication.
