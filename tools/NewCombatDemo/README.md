# NEW isolated combat laboratory

This separate Godot 4.6.3 Mono / .NET 8 application demonstrates a synthetic, temporary unarmed profile through calculation, journal commit, displayed receipt, and process restart. It does **not** fix or activate the existing game's fixed 25/27 combat path, import existing characters, or claim original server attributes.

Create an empty directory you own, build from the repository root, then run this separate project:

```
dotnet build tools/NewCombatDemo/NewCombatDemo.csproj
godot --path tools/NewCombatDemo -- --journal-parent /absolute/path/to/your/new-demo-parent
```

Use the .NET-enabled Godot executable. Without an explicit existing parent the create action is disabled. The application does not create a parent, search for saves, or choose an existing game's directory. Each Create action makes a distinct NEW scenario rather than resetting the currently damaged actors. Copy the displayed store path to reopen the same committed state, either using the Open button or:

```
godot --path tools/NewCombatDemo -- --open /absolute/path/to/new-combat-journal-v1-SCENARIO
```

The levels and seed selector affect only a newly created scenario. The fixed seed options deliberately expose reproducible ordinary, critical and miss examples; the UI does not invent or randomize damage. For L1 versus L1 the initial results are 20, 30 critical, or 0 miss. L2 versus L1 with seed 0 initially deals 23. Later results follow the persisted probability stream and current HP. All values are read from successful journal receipts, not a client-side damage table.

Attack explicitly advances the fixture's logical time to the participant's next ready time. This is a step-through test control, not a live-server clock or a real-time attack-speed implementation. A replay is labeled as historical and does not apply damage again. The current HP display is separate from the historical receipt's before/after HP. Death flags never send rewards or events.

An unknown result disables new attacks and scenario switching. Verified recovery makes only the retained request eligible for retry: reading current HP does not prove that request's outcome. Lock unavailability or storage rejection during retry preserves that unresolved identity. Only a successful receipt for the retained request releases the gate. There is no unsafe abandon/reset fallback if a request cannot be resolved. That UI request identity is memory-only: after closing the app, opening the journal recovers committed state but does not invent or recover an unacknowledged client request. This is not a durable network outbox.

The journal requires an exclusively owned trusted local filesystem and cooperative writers. It is not authentication, a global owner registry, distributed CAS, hostile-filesystem protection, a disk quota or power-loss durability. Its separately documented limits, including no directory fsync or external rollback anchor, still apply.

`Qa.tscn` is an explicitly selected headless test scene, never started by the ordinary Main scene. It uses only caller-supplied new fixture/result paths, native Godot pointer input and real journal calls. Focus-loss notification is simulated; headless geometry is not a visual screenshot or device/OS-focus test. A second process reopens the first process's committed fixture. No Host, old save, real account, original item/skill authority or network operation is involved.

The target unknown-outcome test uses an internal, normally-null observation seam to obscure a real successful commit receipt at the local session boundary. It then exercises an actual held writer lock and a temporarily missing manifest in its own new fixture, restoring that file before recovery. This is deliberate acknowledgment/failure injection, not a real network or power-cut test. The seam is never populated from a journal or command-line data.

## Real-game integration still required

The existing 25/27 path needs an authoritative, versioned actor/target input producer and a proven mapping to actual equipment, skills and state. Unknown attributes cannot become zero or be borrowed from a display packet. The NEW factory is not that producer. The current item capability contract does not grant combat stats, and absent equipment proof is not proof of empty hands.

A live service additionally needs authenticated owner/scene admission, trusted time and costs, durable command identity, bounded resources, platform durability and atomic HP/RNG/revision/receipt/reward rules. A new explicit protocol or opt-in scene must keep NEW and existing data namespaces separate. This application adds no reference to the existing Host or Client and changes no existing data or gameplay.
