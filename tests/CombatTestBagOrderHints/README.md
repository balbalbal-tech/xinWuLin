# NEW inventory sort availability hints

The existing sort button now explains why it is disabled: pending server state,
invalid/unknown inventory, dead actor, unverified item type, empty bag, or an
already sorted bag. Ready and already-sorted states retain the NEW ordering rule
and its no-merge/no-use/no-equipped-item-change warning. These are local read-only
explanations, not original-game behavior or new server authority.

The original `TryIntent` method is byte-for-byte unchanged from b40e2c8. Both
button activation checks still use it. Hints update from the current inventory
state and busy flag, use the existing disabled-control tooltip renderer, and
are retired with the panel or hidden behind item details. No inventory command,
server policy, source asset, protocol or save format was changed.

Run the standalone component checks with .NET 8:

    dotnet run --project tests/CombatTestBagOrderHints/CombatTestBagOrderHints.csproj -p:UseSharedCompilation=false -m:1

On 2026-11-08, all 18 checks passed against the real Shared project and linked
production gates. They cover precedence, dead/empty/equipment-only inventories,
invalid item classifications, sorted and disordered bags, unchanged intent
fields and no snapshot mutation. A direct source comparison also confirmed the
original TryIntent method remains identical. `git diff --check` passed.

No Godot scene, Main session, pixel inspection, Windows launcher or actual sort
transaction was run. The previously blocked scene suite was not retried or
replaced with a smaller scene run. Component tests do not prove hover placement
or input behavior in the running UI.

The complete Client Debug build also passed using
`dotnet build client/Jianxia2.Client.csproj -m:1 -p:UseSharedCompilation=false -v:minimal`:
exit 0, zero warnings/errors, elapsed 1m55.22s. This compiled the UI callback and
all referenced Shared/MobileWorldProtocol/MobileAttributeProtocol projects.
