# Main integration: explicit NPC role menu

Fixed base fa22bba332f87079801ed615b8ccc10fa809585b plus unchanged single-View patch 349803b130ec31927851fdaeaa6bd8d0134b955e59656a822df4c22352d13920 (client/UI/NewRebindNpcRoleMenu.cs). External test only; this worker did not write or publish main.

The old component's 85 actual Compile inputs were retained and mapped to main. Of its production inputs, 81 were unchanged; Lifetime now includes ActionGuard's before/after-lock presentation predicate and Coordinator owns roles/actions. The new test adds the actual Coordinator.Roles partial, giving 86 actual Compile inputs including Probe. The unchanged View is the only new production file. Current Completion, Visit/Submit, roles/actions, Lifetime and Coordinator are compiled, not replaced with old component DLLs. The old 210 checks are historical and are not counted as this result.

## Complete native component result

All three original 70-check modes passed on their first attempt, with no failed runs or resource guard event in this new target:

- normal-01: 70, exit 0, 41.38 s, group 713936 KiB / process 712008 KiB.
- cancelled-01: 70, exit 0, 37.11 s, group 724464 KiB / process 722536 KiB.
- unknown-01: 70, exit 0, 36.88 s, group 724764 KiB / process 722836 KiB.

These 210 checks include setup/identity checks, not 210 separate scenarios. The original business assertions are intact. Probe changes are the precise new Store/Core donor hashes and an additional strict PE-to-PDB complete ID check; no business expectation was weakened.

This uses real Godot Control/Button/Label, the complete original SimHei font (9753388 bytes, SHA aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8), inherited 22px Theme, disabled system font fallback, actual child font identity, and an actual 1280x720 viewport. Mouse press/release events use Viewport.PushInput. A supplementary Pressed emission checks duplicate-handler refusal during a real mouse-triggered pending Submit; it does not substitute for the real click.

The fixture prepares level requirements through real services, then uses real TLS selection plus frame route, Begin/ACK/Accept, legal movement and Visit. This is not Host.Open or a production PKI test. It explicitly binds the role menu to the original group holding Verifier1267 and Publisher1268. The Publisher click forwards the original row, but the server precisely rejects it while1267 is Ready rather than Completed: Rejected, empty dialogue, no Submit, unchanged root and refusal feedback. It is not successful1268 acceptance or a mounted DialogueView test.

Verifier1267 first obtains a distinct SubmitReady confirmation. A separate explicit confirmation click is required for the real Submit. A held Ready from an old Bind cannot populate a newer menu. Choosing Publisher withdraws the previous exact confirmation and hides its button before the refusal. Repeated pending clicks cannot issue another Submit. Other Verifier quests remain disabled; this does not test positive1268/1269 completion.

Normal verifies one confirmed reward and hides the confirmation. Cancelled holds an actual committed Submitted response, removes the menu from the tree, then releases the response: the authoritative receipt survives and the old display does not revive, while the owner remains alive. Unknown changes an actual committed Submitted response code to OutcomeUnknown; the connection retires and UI warns that rewards may already have arrived, with no automatic retry. This is a specific post-commit transformed-response test, not an exhaustive network-loss test.

All modes check exactly one650 experience reward, one persistent Submit root commit and receipt bytes preserved after closing and reopening the Store via factory.Open. This is not a Directory or process restart.

## Inputs and actual output identity

Actual Shared61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf contains the role DTO once; the role codec is not source-linked. Successful main-roles Store cf47bfe49cac76975683f6c9d1e7ba1939a083e3f102059cfbc8b3fbcea9ef5b and Core14483eed777649bb5c0c2cfc437a6a491371734b036b85a68e9b902e972edc25 are reused, not rebuilt. The 50 production/project/resource inputs are individually identical to their successful donor source and fixed fa22 main source; see store-core-source-equivalence.json.

Runtime checks bind loaded assembly MVID to actual PE and verify Shared/Store/Core SHA. Probe checks the test PE CodeView GUID, debug-entry Stamp and Age against the complete 20-byte Portable PDB ID, plus actual Probe/View/Completion source hashes. Independent read-only parsers verify all86 actual Compile source hashes and the normalized full-file PDB checksum. Their output explicitly names Jianxia2.BusinessHost.Tests.dll/.pdb, not the similarly named Host dependency. Current test DLL SHA26232609b72e24e3664a74c1c3a4b230e47bfe2def26a0c1ec601ec2b20d7cec; PDB SHA0c47b3169554c0d40732a067b0488d712c24ad04328af4280285908e61af4bc3.

All execution, postcheck and packaging scripts were checked for new-root anchors and exact multi-dot filenames before use. No old stage report was overwritten. Fixed source/reference/asset pins were checked before each mode and again at packaging. Historical component base metadata is explicitly labelled historical.

## Resource and scope limits

New independent24MiB cumulative target, unchanged120 s /1024MiB group /768MiB process,2.25GiB startup,2.125GiB early-stop and2GiB floor. Each mode acquired the common nonblocking lock and passed its own space gate. Runtime ended at17707008 allocated bytes; final package allocation is in results.json. Lock is released. No XML copying/deletion or copy-rule/GC change was made during execution.

No Root or Actor is instantiated, no SourcePrefab/login/ordinary Main scene is run, and this does not claim an Actor-to-menu or ordinary-player entry. No fourth-model, v2, audio, OOM or other frozen target is retried. Publisher dialogue presentation and later Root wiring remain separate candidates. This is the explicit component, not narrow-screen/responsive certification or broad Host/Shared ABI certification.

Only text source/project/pins/log/results are delivered. No DLL, font payload, synthetic Store/account or authentication secret is included. Absolute workspace paths identify retained provenance, not a portable clean checkout build.
