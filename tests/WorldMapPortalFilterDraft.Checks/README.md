# NEW portal destination filter draft

Typing a destination filter and explicitly zooming, fitting, sorting nearby portals or refreshing the same map now retains that text. A Close/reopen, map/catalog/epoch change or retired owner does not restore it. Current text is read at the action, including an explicitly empty or newly retyped equal word.

Evidence is deliberately split:
- The two complete real filter/explicit-draft partials, real Catalog/WindowState/matching code and new helper were compiled and run against explicit managed UI spies. Both 30-row matrices matched their prior oracles; 8 rows/32 fields changed as intended.
- Both controlled compiles emitted one informational CS9258 diagnostic. Their original strict **empty compiler log gate failed**. The matrices and four exit-0 stages remain observations, not a retroactive all-pass.
- A later known-Client compile against actual GodotSharp and its generator passed on published e61a8e34 plus only Filter4: 1,534 Client sources + compiler wrapper, 2,480 generated files, 12 existing informational messages, zero warnings/errors. It preserved Map24 and NPC27. This did not execute the output Client DLL, Main or a native UI.

The controlled host is not the whole View. Its spies deliberately emit programmatic/equal Text writes, probing handler-binding order rather than claiming native Godot signal behavior. The complete View was separately compiled, including zero-argument BuildWindow/BuildDetail bridges and the preserved portal-intent refresh bridge. Actual layout, focus, keyboard/IME input and native event delivery remain untested.

## Read recorded evidence
`python3 -B tests/WorldMapPortalFilterDraft.Checks/validate_recorded.py`

For an integration checkout, optionally pass `--repo /path/to/repository` to require all pinned production and preserved Map24/NPC files. This is intentionally a fixed-source check, not a general latest-branch claim.

## Prepare a new controlled run
`python3 tests/WorldMapPortalFilterDraft.Checks/prepare.py --sdk /path/to/dotnet-8.0.428 --output /fresh/output`

This only writes response files, runtime configurations and four argv arrays. It never runs or supervises processes. Use the pinned offline .NET 8.0.34 reference/runtime pack and capture each stdout/stderr file yourself, then invoke the printed comparator. The portable preparation and replay were not executed as part of the recorded evidence. A new run will have different paths and may have different artifact identities.

The full known-Client compile is recorded evidence, not reproduced by this small helper recipe. It additionally required the actual Godot API/generator and retained compiled shared/protocol dependencies. No SDK, PE/PDB, asset or private runner is included here.

## Historical source identities also apply to the default command

The default `validate_recorded.py` command is not a log-only reader. Before checking the recorded outputs, it verifies the four pinned production files under the repository root derived from the reader's own location, then the controlled fixture sources, including the recorded matching-helper copy. It therefore requires a source tree matching `SOURCE-BINDING.json`, for example the published db8584b2 tree before the exact-destination-ID extension. The optional `--repo` checks are additional; omitting that option does not disable the default source-identity checks.

The later exact-ID extension changes the PortalFilter tooltip/partial identity and the production matching helper. On that candidate, this historical reader's default invocation is expected to reject the changed partial identity before reaching the logs. This is a source-provenance rejection, not a C# behavior failure and not a change to the original matrices or failed strict-empty-log gate. Do not change this reader's old hashes to make it accept new code. For current exact-ID regression evidence, use `python3 -B tests/WorldMapPortalExactId.Checks/validate_recorded.py --repo .`; retain a matching historical checkout when validating this older package.
