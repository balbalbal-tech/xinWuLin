# Inventory/equipment combination evidence

Tests: [two-suite entry](../../tests/qa/inventory-equipment-combinations-20261111/README.md). Exact source provenance and historical byte identities are recorded beside that entry.

- **Pure combination:**19 explicit C# sources,13 cases,202 assertions plus397 Golden. Real inventory/equipment reducers and exact Main async/return methods; a controlled GameConnection/TCS substitute. Covers identity, death, independent deadlines, close/reopen and readonly return behavior.
- **Owned memory stream:**25 explicit C# sources,14 cases,147 assertions plus397 Golden. Replaces the connection substitute with the unchanged complete GameConnection3partial, using its existing AttachOwnedStream seam. Real frames, writer semaphore, reader queue/stamps and old-generation protection are exercised. The stream itself and UI/server/admission/owner scheduling remain controlled test doubles.

Each historical compile/fixture/outer process exited0. Each compiler retained9 fixture warnings:8 CS0649 and1 CS0414, with0 errors and0 information diagnostics. Actual PE/PDB/embed identities and Shared271/11 were independently checked. No production defect was found or production file changed for these combinations.

The real transport test confirms that a write failure retires its generation. Inventory's finally Render observes the null owner and closes the old read. An equipment mutation remains non-retryable and its deadline preserves Unknown. A replacement reader or facade cannot be poisoned by an old writer. Typed death rejection and a late valid commit retain their distinct correlation/Unknown behavior.

No claim is made for complete Main compilation, Godot scheduling, actual authentication, Host, persisted Store, TCP sockets, FIN, successful graceful TCP close, schema22 UI or generic multipart claim dispatch. The45 missing Content inputs remain unresolved. Matching readonly roots are not an atomic transaction. A late client receipt is not server acceptance of an expired capability.

The repository candidate retains the executed C# bytes but adds a relocated Python recipe. Only Python mapping/provenance and pure recipe checks were performed for that entry. Its full prepare→compile→finalize→run sequence has not been executed. Older passes therefore do not certify a new wrapper run, and historical PE/PDB hashes are not expected to survive path relocation unchanged.
