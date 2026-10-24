# Shared fixed shop contact regression

This is a separate one-production-leaf fix, not part of the literal-text preview freeze. It depends on the unpublished literal-text candidate's `SourceWorldPopulation.RequireFixedInteractionMembership` and, for the offline integration test, its explicitly internal core-init entry and the owned-stream transport candidate. Do not silently publish it over a different dependency revision.

The original shop handler required private-shim ownership even for a formally committed shared fixed session. The change delegates that membership branch to the same read-only validator used by formal shared membership. It retains all target origin, root/FIFO, creation, player lease, epoch, pool, native coordinates, liveness, navigation and two-metre contact gates. Private membership still requires the original private owner equality; unknown profiles fail closed. The wire, client and catalog are unchanged. Transactions remain disabled.

The red integration run used the exact original shop leaf from main 5796748803e88989d5baa368e1bdab805bd65e6f (Git blob f8bfd659978e189aa02c4da76c8efa72c2db7516). Actual framed register/create/select/44/45 committed both source rosters. The far pharmacy request was refused. Four real navigation segments using 47/49 brought the authoritative player within two metres and idle; the same near request was wrongly refused. This was reproduced before the production change, not inferred from an if-statement.

The green test uses the same formal Host and protocol facade, original navigation and fresh disposable test save. It verifies far refusal, near read-only success, wrong UI-owner refusal, both pages and all 24 pharmacy offers, and close. No peer, business identity or position is injected. No listener, original GS program, original Lua script, Godot GUI or pre-existing user save is used.

## Reproduction

Build tests/SourceFixedShopSharedContact/SourceFixedShopSharedContact.csproj in Release with .NET 8, single MSBuild worker and UseSharedCompilation=false. The test assembly takes seven absolute paths: prepared launch JSON; maps_s.pak; client25 navigation; mobile map8 navigation; compatible bootstrap projection; business npc-learning data directory; fresh nonexistent test-save directory. The launch must have both the published five-shop input and the guard literal-text input prepared by the formal preparation flow. The text input is needed only for the explicitly bounded offline initialization entry. Use the reconstructed business Lua library as with other Host tests. The default path uses bounded duplex streams only. Never substitute a listener or fake authenticated peer.

This is protocol/authority validation, not visual GUI acceptance and not trading support. Existing published shop configuration closure alone did not establish this near-contact runtime behavior.
