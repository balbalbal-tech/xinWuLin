# NPC1267 Snapshot presentation scene

Production change is limited to Snapshot status, objective/next-action wording and disabled button labels. State, request correlation, Pending/OutcomeUnknown, committed feedback and operation gates are unchanged. NotAccepted, Active, Ready and Completed are taken from the correlated server reply; total experience is the reply value, not inferred650 reward. This is an NPC snapshot, not a persistent task-history entry.

## Actual QA
16 cases: four phases × publisher/verifier × actual960×540/1280×720 viewports. Each viewport is set and checked before interaction. Actual headless Controls and viewport PushInput passed;483 assertions include helper checks,48 pointer observations and16 layout observations. Exactly one explicit Begin is enabled only for NotAccepted/publisher or Ready/verifier; repeated disabled clicks send nothing, close does not send, Inspect signals no committed ledger refresh. Logs are byte-identical; hashes and labels are in evidence/RESULT.json.

Actual compile contains16 originals,41 measured generated sources and57 measured embedded PDB documents. New component identity is recorded in source-contract.json. These numbers describe this build, not required future generator counts. Same recovered Shared272-doc/11-resource build; official Godot4.6.3 Debug API/source generator and .NET8.0.34 CoreLib with LatestPatch-only host policy.

First native attempt exited1 before Probe because the external contract copied an old top-level InputIdentity hash. Its0-scene log is retained. A separately authorized successor corrected the alias, added equality/negative tests and used the unchanged compiled View/Probe/SceneIdentity. No gate was bypassed. Old terminal4 tests remain historical and unmodified.

## Reproduction recipe (packaging, not executed here)
prepare.py --help lists explicit repo, SDK8.0.428, official Godot4.6.3-mono directory, pinned Shared DLL/PDB, font and fresh output inputs. It verifies all16 sources and dependencies, then writes an isolated project/rsp without launching tools. With independently budgeted execution, compile the generated rsp using that SDK csc, then run bind_contract.py OUT to validate raw PE/PDB and bind the newly generated identities. The recipe and identities are location-dependent: do not reuse historical MVID or loaded receipt for rebuilt output. bind_contract.py creates the fresh contract. This portable packaging flow has not itself been executed; the actual evidence came from a separately bounded isolated run using the same pinned16 source bytes.

Run Python test_package.py for published log/source integrity and strict parser negatives. Unchanged production dependencies must match source-contract.json; no giant SDK/font binaries are included. Existing repository font/page assets are reused.

Scope excludes real Main transport, Host/store persistence, actual ledger Read, OS pointer/focus, GPU rendering and human legibility acceptance. No completed-history guarantee. Raw loaded receipt contains run-local paths and is not published; its unmodified hash and controlled-mapping limitation are retained in RESULT.json.
