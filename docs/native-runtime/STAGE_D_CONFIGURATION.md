# Runtime consumption of CSV configuration provenance

This small checkpoint consumes the compiler contract from `docs/config-tables/README.md`. It does not change the CSVs, compiler, original Unity export JSON, native combat numbers or skills.

## Verification at startup

The existing `server/config/sources.lock.json` is copied by the server build to `data/unity_sources.lock.json`. There is one source-lock authority; no duplicate hand-maintained hash list was created.

- A raw baseline directory without a compiler manifest must match all nine locked original export SHA-256 values exactly
- A compiled directory must have the expected source commit and source-lock hashes, exactly the nine known output filenames, valid configuration identity and a consistent authority/change count
- Every output byte digest is checked against the manifest. Every edited JSON must carry the same configuration hash/authority and the correct baseline-file hash and manifest filename
- An unchanged compilation must be byte-identical to the original locked exports; it cannot claim `Unity-unmodified` while changing output bytes
- Loaded JSON bytes are checked again when consumed, protecting the startup interval between initial verification and parsing
- Unknown paths, missing output entries, forged baseline hashes, mixed configuration metadata, missing edited manifests and manual output changes fail closed. File and metadata sizes are bounded

SHA verification establishes agreement with the committed baseline and the supplied compiler artifact. The manifest is not a cryptographic signature of its author's identity. Field origins are compiler-declared differences; this runtime does not run a second independent implementation of the CSV compiler or infer that every loaded edit is currently reflected in existing saved inventory records.

## Protocol

`AuthResult.Configuration` and `WorldSnapshot.Configuration` contain the same startup-fixed `RuntimeConfigurationProvenance`:

- `ValueAuthority`: `Unity-unmodified` or `NEW-over-Unity`
- `SourceCommit`: original extraction source, not a claim that edited values are original
- `ConfigSha256`, `ManifestSha256`, `Verification`
- `ChangedFieldCount`, `FieldOriginsTruncated`
- `FieldOrigins`: at most32 `{Table,Id,Field,Origin:"NEW"}` records
- `Notice`: explicit explanation of original versus edited source values

The complete field values/reasons remain in the verified compiler manifest. Private edit reasons and potentially long original/effective text are not broadcast in game snapshots. A truncated origin list explicitly reports its total size and incompleteness instead of claiming all fields were included.

`RuntimeMode="unity-source"` still identifies the host implementation; it is not proof of unmodified data. Demo fixtures report no configuration object. `Unity-unmodified` concerns the nine Unity exports only: rebuilt combat defaults remain separately marked `NEW_RECONSTRUCTION` by `NativeCombatInfo`, even when the source exports are unchanged.

No hot reload or saved-item/quest migration is introduced. Use a separate test save when checking authored edits, as the compiler documentation already requires. Repeated claims remain blocked even after a reward value changes.

## Fresh evidence

`tests/RuntimeConfiguration` invokes the real compiler in isolated temporary directories and uses real TCP servers. It verifies:

- Raw and unchanged-compiled baseline labels in authentication and world snapshots
- Exact NEW field identities for prototype1116's name and quest1201's reward
- Actual77 Exp reward through the original accept/dialogue-token/claim flow, and actual edited NPC name on source map25/client10025
- Bounded32-field detail with an explicit truncation flag for larger edit sets
- Rejection of tampered bytes, forged baseline, mixed config hash, false unmodified authority, incomplete file list, path traversal name and missing edited manifest

Focused result: **3/3 scenarios,103 assertions passed**. The initial fixture used a character name longer than the established20-character limit; it was corrected without relaxing the server rule. Final regressions also passed: native combat **6/6 scenarios,520 assertions**; native A/B **5/5,738**; demo fast suite **29/29,2,409**. Logs are beside this file; the existing real-clock timeout scenario remains excluded by `--skip-timeouts`.

```
dotnet run --project tests/RuntimeConfiguration -- "$PWD"
```

No new client UI provenance display or skill execution is claimed by this server-only checkpoint.
