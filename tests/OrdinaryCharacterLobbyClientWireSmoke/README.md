# Actual lobby client-state TCP evidence

Links the frozen actual `New_NamedLobbyClientState` and `New_NamedLobbyWireClient` plus their three pure UI contracts/policies. All requests are emitted through their real Creator/Selector/Outcome interfaces, serialized onto the real loopback lobby, and real replies enter the unique Shared decoder and actual wire adapter. No fake admitted response, manually assigned state, root token exposure or additional server production modification is used.

A real sent Create loses its reply through transport disposal. The same reducer retains its exact unknown operation, authenticates a new transport, queries that operation, admits the original committed receipt, refreshes the listing, and creates a second real Name/Career. The real selector admits its handoff, rejects old-transport consumption and repeated consumption, emits the same-stream empty-token world Join, and observes actual selected-character roster/life entry.

**Main completion is intentionally not claimed.** This console checks selected-server fields but does not run Main's full normal capability admission. It therefore does not call `ObserveAdmittedGameplayJoin` or falsely unlock the pending Select. The actual Main admission/visual flow remains a separate required integration test. Unknown Select reconnect recovery is also not implemented by this evidence.

The suite reads maps/config only and generates fresh named roots. Credentials and raw authenticated packet bodies are not logged or published. The private incremental Host dependency setup is inherited from the server lobby slice; a final whole-source Host/Client build is still required.

```text
dotnet run --project tests/OrdinaryCharacterLobbyClientWireSmoke -- <repository-root> <fresh-suite-root> <existing-map-assets-directory>
```

Requires the frozen server lobby and actual client wire-state source slices in the same repository. The portable project references the normal Host project; private DLL-reference build scaffolding is not published.
