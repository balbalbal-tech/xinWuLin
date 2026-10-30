# Normal-profile source task client adapter (2026-10-30)

## Scope and dependencies

17 client source files, based on main `d0786d8`. Includes both new family-neutral original TaskForm sources; they were previously component-only and not published. Requires the separately reviewed server normal-generic/schema12 foundation and normal-manual-ledger shared protocol constants. Do not deploy this client against the old schema11 host.

Default client loads canonical `talk-family-source-deployment.v1.json`, `npc-readonly-source.v1.json.gz`, `talk-family-source-dialogue.v1.json` and negotiates exact `DefaultGenericBindingIdentity`. It does not enable the old standalone family profile, change default Career1 or map25 birth, add a BAT or map whitelist. Existing typed 1201/1202/1203 authorities remain unique. Canonical 1204 requires lawful Career2; a menu entry is only an inspection entry, not eligibility. No new skills, fake QUEST_DESC, reward grants, item commands, original Lua/GS execution, or old-save compatibility.

Main uses the actual transport/receive generation, authenticated character, server connection, current map/epoch/revision, published roster ACK, real NPC and player life. Source/scope/root/nonce validation remains in `NewTalkFamilyClientState`. The renderer never creates a capability. Authenticated normal manual ledger accepts only schema12 + physical normal profile + exact NormalUiContractId; unnegotiated/standalone paths retain their distinct contracts.

## Action and failure semantics

Original TaskForm shows canonical title, conditions, known source XP, and explicit missing-description notice. Server capabilities alone select Accept/BeginTalk/Submit. Original DialogueForm renders exact source text with NGUI formatting and requires explicit visible-page confirmation with the actual server nonce. Final page ACK means Ready, not rewards; only durable matching Submit receipt reports earned XP. Generic cumulative earned and root available balance are separately labelled.

Execute/ACK pending, send uncertainty, timeout, close, map/death/owner retirement stay uncertain and do not allow reopen/retry. Exact old adapter/snapshot request proofs govern presentation latches. A proven `state.Execute()==null` before request creation can settle that exact never-sent display; wrong action callbacks, issued requests, socket failures and timeouts cannot provide this proof. A new connection re-reads authoritative state and receives new capabilities, never reuses old capabilities.

Only typed local UI resource construction failures close local presentation and preserve Main's world. Protocol/source/owner errors remain outside this resource catch, including malformed owner plus missing resource. No original resource bytes are modified in production.

## Evidence and limits

- Full client rebuild: 99.38 s, 0 warnings, 0 errors; Client DLL `bbc1b6f83072376682542e5aa5a7e63fcc6d32ce44dd2d7d671f0ba2aff48985`.
- Production-source-linked pure coordinator: 22 assertions, canonical binding, synthetic admitted contexts/replies. Tests exact send-once, nonce, receipt, no-send, timeout/transport/close/epoch and malformed-owner boundaries.
- Actual full-DLL Godot retained TaskForm/DialogueForm controls: 18 assertions; real pointer clicks through Accept/Talk/ACK/Submit and resource recovery, unknown Close/reopen, protocol+resource dual fault. Synthetic server replies, **not real TCP/Main**.
- Neutral original TaskForm: 38 regression assertions, including direct Show replacement, owner/adapter proof identity and all unresolved snapshots. The sole prior harness expectation change is the new typed local resource exception; malformed model remains InvalidDataException first.
- All final native logs have zero ERROR/WARNING/leaked markers. Initial fixture failures are retained privately: Reflection int/long mismatch, local Visible vs IsVisibleInTree, comparing NGUI encoded bytes to parsed visible text, and nullable/Expression build errors. No failed fixture is claimed as production regression evidence.
- Server's separate normal-manual real TCP suite linked the exact ClientState/ViewModel sources and checked four admitted replies, duplicates, three wrong ledger identities and 70 earned /10 spent /60 available. This does not prove the new Main UI flow; real Main validation is a separate lane and must be reported separately.

## Reproduction

Build full `client/Jianxia2.Client.csproj` first with the project's supported Godot 4.6.3 Mono/.NET8 toolchain. These harnesses reference the resulting full closure; they are not a replacement full-project build. Use one runtime/build at a time in constrained environments.

`tests/NormalGenericCoordinatorReview`: `dotnet build`, then pass canonical `config/new-configured-world` directory as the sole argument to its DLL. Optional MSBuild `ProductionClientDirectory` defaults to repository `client`.

`tests/NormalGenericNativeReview`: `dotnet build`, then change the working directory into that harness and run Godot `--headless --path .`. `JX2_NORMAL_QA_CONFIG` can point to canonical config; default is repository `config/new-configured-world`. `tests/NormalSourceTaskRegression` is the neutral original-control regression. Optional MSBuild `ClientAssemblyDirectory` defaults to repository `client/.godot/mono/temp/bin/Debug`.

Copy the already-published original `client/assets/ui/source` resource closure into each native harness's `assets/ui/source` (do not symlink the files fault-injected by the test). Required original closures are documented in the resource manifest. Harness fault injection is private and restored in finally. No new assets need publication.
