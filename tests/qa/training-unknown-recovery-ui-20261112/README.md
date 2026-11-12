# Real training-equipment UI: Unknown recovery boundary

Actual isolated Godot result: **1 case, 8 business assertions, exit 0**. Production code was not changed. This is the explicitly NEW single-item training weapon panel, not the original GS multi-slot equipment form. The complete actual native log is in case-output.txt.

## Tested boundary

Setup uses real Equip and Confirm mouse input. The supplied authenticated owner and initial snapshot produce Read1, Prepare2 and Confirm3. Setup, identity, font, geometry and cleanup gates are separate from the eight business assertions:

1. At a supplied clock value of 29,999 ms, Confirm remains pending without optimistic equipped display or Unknown.
2. At 30,000 ms, actual Tick enters sticky Unknown. Read, Claim, Equip, Unequip, Confirm and Return are disabled; Close remains available.
3. Actual mouse attempts on disabled Read and Confirm emit neither Pressed nor a request.
4. Real Close hides the panel. An explicit Open in the same session remains blocked, with no Cancel or retry.
5. A correlated synthetic receipt, representing a timely server commit delivered late, can settle Last but cannot clear Unknown, restore VerifiedSnapshot or reopen the panel.
6. Exact Main session retirement followed by supplied replacement authentication clears the old lock without an automatic request in this limited composition. The view stays closed.
7. Explicit Open issues only the new owner's Read4. Old-owner Confirm3 arriving during that read cannot promote current state/proof or revive Confirm. The old button is freed; actual input on the new disabled Confirm sends nothing.
8. Independently supplied current-owner unequipped revision20 data is shown. The actual Read button issues Read5. Another old equipped revision11 receipt changes neither current Last/proof references nor display, causes no Confirm replay and adds no stale success wording.

Exactly five requests occur: Read1 -> Prepare2 Equip -> Confirm3 Equip -> Read4 -> Read5. New-owner Read4/5 carry epoch22/world41, not old epoch21/world31. There is one mutation attempt, no Cancel and no implicit retry. The synthetic new owner's state is deliberately different from the old committed state; no ownership transfer is inferred.

**Unknown does not mean “reopen this session and Read.” The same session remains locked even after a valid late receipt.** The subsequent read is admitted only after the explicitly supplied new authenticated session.

## Real code and controlled suppliers

The unchanged complete NewTrainingEquipmentView and NewTrainingEquipmentClientState run in the engine. NewConfiguredWorldMain.UiMethods.cs contains exact production OpenTrainingEquipment, RefreshTrainingEquipment, CloseTrainingEquipment and RetireTrainingEquipmentSession spans. dependencies.json binds the whole Main source and each span. The other Main partial is explicitly a fixture, not a full Main implementation.

Input uses Viewport.PushInput mouse motion and complete press/release events, exact GuiGetHoveredControl checks, a real 960x540 viewport and full-button containment. No EmitSignal or direct state.Confirm/Prepare call replaces button input. Disabled controls are never temporarily enabled. The original SimHei bytes and FontFile metadata are verified without system font fallback. All owned nodes must be freed after the case.

TimeProvider, authenticated owner/world admission, send recorder, reply ingress, route/menu actions and appearance counters are controlled suppliers. The clock advances through the real reducer threshold; the engine does not wait thirty wall-clock seconds. The late receipt does not claim acceptance of an expired server capability. New transport/local/receive/character/connection/epoch fields are supplied, not obtained through a real reconnect or character-selection UI.

The fixture's appearance path is an invocation/retirement counter and real appearance-state binding, not an Actor. “No automatic request” concerns this isolated composition only; it is not a claim about full Main background appearance reads. Supplied committed replies prove client correlation and presentation, **not Host or Store persistence**.

## Non-overlap with earlier evidence

At the inspected source revision, inventory-ui-return-20261112 had actual UI7/196 but its Unknown case directly drove state Prepare/Confirm/TransportFailed while real mutation callbacks were disabled/fail-fast. Reducer/Main-excerpt and memory-stream suites covered sticky Unknown and old-owner replies without this actual mutation-button flow.

training-confirm-close-ui-20261112 remains an independent 2-case/12-assertion result. It covers duplicate actual Confirm clicks and normal close/late settlement with a fixed zero clock. This increment does not rerun those two cases, Manual3/8 or Form4/20. Earlier real Main/Host/Store equipment and appearance audits retain their original binaries and scope; this fixture does not upgrade those historical claims.

## Actual compile and native evidence

- Three compile/metadata commands exited 0/0/0 with no compiler diagnostics; total 6.449 seconds.
- New PE: 251d6f28df47ed7804b4bd83fd8ced26aec0e2b819b40c5c57524f41a8307d1a.
- New PDB: 9282de575e0c6e463c7b11288d40904ba2c7a06bc00fdb1d5f86a71a6a44850e.
- MVID: af7bd777-8843-49ac-9728-be7e0452b5f5. Actual closure: 16 SHA256 input documents + 26 official-generator SHA1 documents = 42 embedded documents. Generated bytes also have independent SHA256 and unique file/embedded-byte equality checks.
- Recovered Shared has actual 272 PDB documents and 11 resources, not the older 271-document identity.
- Official Godot 4.6.3 mono headless exited 0 in 2.113 seconds; total guarded window 5.546 seconds.
- Both full logs are byte-identical, 6,019 bytes each. The external verifier independently rechecked eight ordered assertions, one case, five requests, seven pointer records, three controlled-boundary markers, current hover/full geometry and the final summary in both logs.
- Typed pre-case loaded identity and deployment were checked against this new component and Shared. Raw PE resource bytes, every InputIdentity contract alias and the absolute report paths agreed.
- All 412 recovery-source files, 4,778 tool files, 65 fixed native inputs and 64 frozen compile files remained unchanged. Three empty owned-process scans and outer singleton reacquisition/release confirmed cleanup.
- Full hashes, resource observations and limits are in result.json. Machine-specific guards/contracts/paths, binaries and font payload are not bundled.

## Reproduction recipe, not a one-command runner

1. Compile exactly the eight repository-relative complete production files in dependencies.json plus the eight fixture C# files here. Do not also compile full Main. Verify its complete hash and four exact method spans before using the excerpt.
2. Use SDK8.0.428/runtime8.0.34, net8.0 reference assemblies, the official Godot4.6.3 Release API/generator and verified Shared. The executed direct Roslyn reference set has165 entries. Use C#12, nullable, deterministic, portable PDB, embedded sources, SHA256 input checksums, no optimization and tools/platform symbols. No normal MSBuild/restore or clean-checkout runner is claimed.
3. Configure the official generator with a fresh bound project root and the res:// script paths in dependencies.json. Discover the new generated/PDB closure instead of assuming historical26/42 counts or copying this build's MVID.
4. Embed a fresh TrainingUnknownRecovery.InputIdentity resource. Verify PE/PDB links, original/generated embedded bytes, unique canonical generated paths, recorded checksum algorithms, references/resources and script registrations.
5. Deploy the scene/project and runtime metadata with the new component/Shared PE/PDB, official Debug resolver inputs and exact original9,753,388-byte SimHei at assets/fonts/simhei.ttf. SourceIcons is linked but not exercised; no atlas correctness is claimed.
6. Generate and validate a fresh absolute-path contract for SuccessorIdentity. Match the top-level InputIdentity hash, actual PE resource and module-resource alias. Loaded receipt and engine log must be explicit unique absolute paths, not inferred user:// or XDG locations.
7. Use the official tools-enabled engine with its GodotPlugins runtime configuration, fixed8.0.34 and DOTNET_ROLL_FORWARD=LatestPatch. Observed Debug runtime API locations do not prove blanket Release/Debug API equivalence. Component and Shared are checked in the official noncollectible PluginLoadContext through controlled deployment/resource mapping; their actual backing paths and every loaded IL byte are not proven.

A fresh run needs its own bounded execution and identity evidence. Historical artifact hashes do not certify a relocated new build.

## Deliberate limits

No full Main/background scheduling, actual authentication/socket reconnect, Host, persisted Store, TCP, Actor attachment, atomic bag/equipment join, server capability TTL, actual character-selection/map-travel UI, OS-input injection or GPU/pixel acceptance. No unknown-result unlock, readonly/identity gate relaxation, automatic mutation retry or production fix was introduced.
