# Actual NPC entity ownership boundary

NEW managed extraction, consumed by Registry Prepare/Resolve/Retire. No Host transfer path is enabled.

## Ownership

- `NpcEntity` retains the SAME `Recovered_NpcFreshConstruction`, SAME already-bound `FiniteWalkAuthority`, actual FIFO reference, and logical address token. It never constructs a replacement from copied attributes.
- The raw root owns its known-byte/reference stores, constructor children (core character/attributes, EF8, 1058, vector1228, 1240, 1388, queue144C, 14D8, 1928), self references and current child views.
- Current root values are also projected by `currentAuthority -> HeldCurrentBridge -> WalkState`. The authority owns the live attribute/action/location data, FIFO ownership, revision, trigger cache, pending ticket, native world/resolver and metric navigation/lifetime/ledger/membership. Retaining only the raw root would not retain this entire entity state. Rebinding a second authority is rejected by `NewAssertUnclaimed`.
- Entry still owns its current handle, Player wrapper, region, publication/freeze flags and last accepted frame. The original handle object identifies its exact registration; Registry additionally validates registry/slot/generation, pool root, Player and region references. The entity verifies the handle reference, root source ID, root slot and exact held FIFO ownership.
- Retirement permanently revokes the registration before unlinking pools, then destroys the actual authority/root. Existing old-handle behavior is unchanged. Ordinary NPC runtimes retain their existing private entity owners; this batch does not move them into a global pool.

## Identity and remaining transfer work

`SourceId`, actual root object, FIFO/children and Topology token describe an entity lifetime. Root slot and Player slot are presently coupled local registry indices, not global NPC identity. Hero addresses use one static serial across registries; ordinary NPC addresses use another sequence. Current ranges differ. This is not evidence of a current collision or global native pool.

Original GS 6406DA keeps the same P and NPC during local-server transfer. This extraction does not yet implement that operation. `InvalidateHeldRegistration` is terminal and clears pending/metric routes and membership; it must not be reused as a reversible transfer. Actual transfer still needs world/region/navigation ownership changes, source write ordering and a new registration capability without rebuilding the entity. `FiniteWalkAuthority` currently binds readonly world/root/resolver and metric lifetime to the initial registration.

Public diagnostic `RootLifetime` is typed `object` but refers to the real root. Current retirement destroys that root, so old child views reject. A future retained-root transfer must explicitly address such raw child views rather than assuming a stale handle fence alone revokes them. No transferable public root capability is added here.

## Validation

Small real Registry check covers two independent registries with equal local slot, distinct actual root/address, foreign-handle rejection, same FIFO/child owners, actual current resources, retirement, stale child reads, and replacement generation. It does not simulate or claim same-NPC cross-map transfer.

Actual result: driver 29694 exited 0. WalkStep and test Debug build: 0 warnings, 0 errors. 15 checks passed. The isolated compilation included the final nine Player children-owner production files byte-identical to that batch; these dependencies are not republished here.
