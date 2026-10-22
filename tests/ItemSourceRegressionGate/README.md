# Production-source item regression gate

This independent test project links the repository's actual Catalog, Pins and Models source files under server-business/Online/CombatTestItems. It is not part of the Host project and changes no gameplay behavior. No frozen production reference copies, original item tables, SDK or binary artifacts are included here.

The two source-directory helpers retain the whole-source schema, immutable rows and disabled capabilities. Current legacy verification remains exactly 22 source mappings, not every item appearance or gameplay implementation. Source lineage is GS commit 5988037fa7f800370581c30c23d3b12a37655a9c. SOURCE_PINS.json identifies the existing production/resource leaves at xinWuLin commit b761e6f320a68d0e44b9b3f3cc6c5291931d9bec; all are checked before and after each run. Source files must retain their Git bytes. Use a raw-byte checkout (for example core.autocrlf=false), not a newline-converted copy.

## Reproduce

With Python 3 and an installed .NET 8 SDK, run:

`python3 tests/ItemSourceRegressionGate/run.py --dotnet DOTNET_EXECUTABLE --repo-root REPOSITORY_ROOT --work-dir NEW_EMPTY_OUTPUT_DIRECTORY`

The output directory must be outside both source roots. The runner refuses existing output, copies only this small test project, verifies the fixed production/resource pins, runs seven extraction-bridge tests, builds the small project and executes the linked-source probe. Original tables remain in the repository. Logs, generated constants, binaries, actual SDK/binary hashes and RESULT.json stay in the separate output directory. An SDK built or installed elsewhere may have different binary hashes; those are recorded, not compared to a cloud-machine-only allowlist.

## Exact boundary

Models depend on Policy.Id and Policy.MaximumWeight. After verifying the actual Policy SHA, the extractor copies its unique literal constant declarations. Missing, duplicate, nonliteral or differently shaped declarations fail closed. This is not a second maintained constant table and does not execute or validate Grant, Equip, Use or any other Policy gameplay behavior.

The original source-linked execution passed 182 C# checks and seven Python checks with zero build warnings/errors. Its nine code/schema inputs are preserved byte-for-byte. The repository-path runner is a distinct entry point and needs its own execution record; do not reuse the original result as proof that a changed runner was tested. See VALIDATION.md for this distinction. Neither result is a full Host build, runtime activation, Client build or GUI acceptance test.
