# V16: weapon source bounded-length pin refresh

This is the configuration-preflight closure for the separate one-file weapon loader repair. It does not add a skill, item tuple, prototype parameter, cost row or runtime observation.

## Exact boundary

`GsWeaponSourceCatalog.Load` now captures `FileStream.Length` once as a `long`, applies the existing 1..1,000,000-byte budget, then allocates with that same captured value. Its old second length query could allocate beyond the value just checked if the file grew between the two queries. `File.OpenRead`, `ReadExactly`, the extra-byte probe, SHA validation, `Parse`, and every existing error string/type are unchanged. Truncation can still throw `EndOfStreamException`; additional bytes still reject with `weapon_source_sha`. This is not an atomic-file/same-length-write or concurrency guarantee.

The exact original weapon table remains 671,894 bytes, SHA256 `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`. No source records or tables change. The provider's focused evidence compares all 2,772 rows, raw hashes, physical positions, cells and header with the prior parser and checks five pure length boundaries. That evidence was reviewed, not rerun by this closure packet; its thin extracted-method scope is not a race stress test or full-Host runtime test.

## Versioned closure

`expected.v16.json` differs from V15 only in its version, base commit, and the existing `server-business/Online/GsWeaponSourceCatalog.cs` source hash. The runner differs only in expected-file name and expected-file SHA. Exact inverse substitutions recover the prior runner and entire prior manifest bytes. All 84 reviewed source entries remain in the same order; exactly one hash changes. The 43 embedded-resource pins, 29 runtime-source pins, 26 cost rows, 14 independently deployed original seals and every other JSON value remain unchanged.

There are no new observations or deployed pins. All 89 V15 output lines, including `checkpointPins`, are expected to remain byte-identical. The preflight's existing `weaponShippingCatalog` observation uses the shipping catalog; it does not become a new invocation of the path-based `Load` method. This closure proves source identity and existing configuration observations, not dynamic file-race behavior.

V1–V15 manifests and dated results are preserved. The only new checkout raw-byte protection needed is `tools/configuration-startup-preflight/expected.v16.json`; the weapon source is already protected. Publish this delta together with the weapon source repair, never the source change alone under the old active V15 lock.

## Evidence and pending integration

The runner compiled against the immutable, previously verified V15 Host with zero warnings/errors. Exact remote preimages were verified at base `f6e4c2cdc07c50906b3694c53a67c3c2d079bad2`; the source patch, original table bytes, all unchanged pins and historical lock bytes were independently checked. This local step did not run the checker, service, gameplay, RNG, Cast/Tick, replay, Lua or GS.

Root separately built the integrated weapon Host (`4bc5fb67707966edb9dce254caaaa392fb91c1f62fe8424fd48414fa2f05a462`) with zero warnings/errors and 687 PDB documents / zero mismatches. Its other four medicine/NPC guards belong to a separate predecessor batch, not this delta. Actual V16 preflight build/run and exact 89-line comparison remain pending root integration; their eventual result must be added as new evidence, not substituted into historical V15 artifacts.
