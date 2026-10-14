# Reviewed bounded mobile bootstrap integration

Final actual acceptance: Debug and Release each pass37 exact production BusinessHost/TCP/native-bridge tests and21 separately labelled synthetic protocol-fixture tests using the production GameConnection/facade. Both actual builds have zero warnings and errors. The independent review and raw receipts are archived here.

## Apply and reproduce

Apply the World, Movement and Attribute foundation batches, including their three staged Shared compile exclusions, and the GS stable-region foundation before this Host overlay. The Host overlay changes five existing files and adds the new Host partial, pure client facade, test project, guards and projection evidence. The sixth reviewed existing file, `shared/Jianxia2.Shared.csproj`, is an exact prerequisite, not repeated in this batch. Baseline4478d39 hashes and all20 final reviewed identities are in INTEGRATION_MANIFEST.json; untouched required files are in DEPENDENCIES.json.

The already-tested normal repository layout is retained byte-for-byte: test C#, frozen projection, expected-test collection, guard and formal wrapper stay under `tests/MobileBootstrapHost/`. This avoids changing either fixture lookup or tested source merely for publication. The wrapper derives the repository root from its own path and accepts explicit SDK/native/maps/output paths. No hardcoded `/tmp` path is used to find repository input files.

From the repository root, run `python3 tests/MobileBootstrapHost/reproduce.py --sdk-root <verified-dotnet8.0.425-directory> --native-library <verified-libbusiness_lua.so> --maps <maps_s.pak> --output <fresh-output-directory>`. It requires an authorized SDK/native execution environment. The pinned native hash identifies the verified NEW local build described in dependencies/NATIVE_BUILD.json, not the historical binary. A different build requires a fresh identity/ABI receipt.

For read-only packaging checks with no SDK, run `python3 docs/mobile-host-bootstrap-20261014/verify_bundle.py --repo-root <repository>`. `--overlay-only` checks only this package without requiring baseline/foundation files. The historical reviewer script and actual logs retain original run paths as evidence; they are not the portable reproduction entrypoint.

## Scope

This explicit NEW headless-only profile retains the existing plain LE16 frame and JSON authentication/character controls. Its world payloads follow the decompressed jian2Code packet layer. Profile selection is fixed per connection. Selection44, current local loader45,42/Hero82 and source-qualified one-time Creature82 follow the documented bounded adapter. Two receivers share one static Creature, with no mutual Player visibility or dynamic primary-chain membership. One receiver leaving does not delete another receiver's Creature;83 is emitted only for explicit fixture object retirement.

Mobile connections never start the old100ms ticker or bind the old movement session. The NEW polling adapter calls the recovered core Breathe and visits the stable sampler only on an accepted frame, preserving55/56ms gate behavior and the source's bounded long-run limitations. It does not restore a native network loop, NPC AI, periodic full snapshots or live movement.

The facade rejects mixed world profiles, stale local loader callbacks, unconsumed replies across reconnect and malformed JSON control metadata. Empty raw45 has no epoch and cannot identify an old packet arriving during a new valid selection; overlapping map loads are unsupported.

Hero prototype900 is an explicit unproved headless test input, not an original1011 mapping or renderable default. Main Godot UI has not switched profile. The new Godot project reference has static XML/path verification only; full Godot SDK build and rendering remain untested. Original GS and original Unity/mobile clients were not executed. See tests/MobileBootstrapHost/README.md for full scheduling/projection limits.

The preserved failed attempt and stale early manifest are labelled in history/. Only the final receipts and exact reviewed identities are acceptance evidence. No Git or Library operation and no SDK invocation occurred during this packaging step.
