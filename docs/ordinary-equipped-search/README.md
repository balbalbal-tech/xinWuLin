# NEW ordinary bag: equipped-item search

The existing name / `#instanceId` search now has local Bag and Equipped scopes. Equipped means the current snapshot's weapon position 2 and headgear position 16. Results retain the original item objects, bag cells and equipment positions. Searching only locates/focuses an existing control; it does not invoke equip, unequip, headgear, use, discard or transfer actions. A later explicit click retains its original handler and eligibility checks.

Changing scope preserves the query and restarts result iteration. A new inventory context resets scope to Bag and clears the query. Existing panel/context identity, revision, expiry, busy and details-modal guards remain. This is a temporary NEW display convenience in the ordinary profile, not a change to Configured inventory or original GS item rules.

## Validation

- Source review: helper scope/order/object identity and UI exact-item focus paths reviewed.
- Pure check graph 0187: compile0/check0, six groups passed, 172 input pins stable, both process groups empty; 2026-11-15T18:25:09.897229Z, 1.081643 seconds. Tests use the actual helper and synthetic Shared DTOs, not inventory authorization or a legal saved root.
- Joint Client graph 297a: csc0, 1885 input pins stable, process group empty, 12 existing CS9258 informational diagnostics and no warnings/errors; 2026-11-15T18:26:08.458695Z, 67.519711 seconds. Output DLL aaaf18a9 was not executed. It also includes independently owned quest283, relative-position and reverse target-cycle candidates; those sources are not part of this package.
- No Host, Store, network, Godot/native UI, actual item mutation or full save validation was run. OptionButton layout and keyboard focus behavior still require native acceptance.

`tests/StarterBagSearchChecks` preserves the exact executed Program. Its small csproj links the production helper and requires `SharedAssemblyPath` to an already-built matching Shared DLL; it does not build Shared or the application. The csproj itself was not built or run; the recorded checks used a bounded direct-csc graph.
