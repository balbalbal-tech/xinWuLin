# Independent proximity pilot peer review

Result: no release-blocking defect found in the six exact candidate sources recorded in AUDIT.json. This is static review and hash reconciliation, not a new runtime/Main pass. Existing server pure-gate log reports 34 tests; those are not independently rerun here.

## Default and authority

- Factory and ordinary WorldSave optional policy defaults are null. Acquisition returns before reading roots when null. No launcher switch, protocol, skill configuration, persistent target, marker or schema change is introduced. Published default constructor call sites remain off.
- Factory Identity deliberately remains the existing persistent-data identity. Equal Identity does **not** mean equal runtime behavior. Any opt-in test must retain explicit trusted internal factory/policy provenance; clients cannot supply policy or acquisition coordinates.
- TickOrdinaryChase runs under the existing host gate and session gate, only after the synchronous complete Roster ACK flow returns. The pure acquisition helper does not itself enforce ACK; its actual production caller scheduling does. Travel/revive await Roster before resuming the loop. No concurrent acquisition timer is added.
- Existing ValidateOrdinaryScope checks live player, connection/map/epoch/instance/life; target generation, alive and exact source eligibility are checked. Before admission, actual current map journal ownership is required and root/position/snapshot are rechecked under the same gate. Dispose clears timers and faults the session. A new scope does not carry old targeting timers.

## Exact behavior

- Only map3/prototype1183/model4058 may be acquired. Original 40 source placements are unchanged; registry, packed population and retained policies are byte-identical to the Goal baseline.
- Acquisition requires the **entire** existing retaliation table empty and returns at most one candidate. This is not a global one-monster combat cap: subsequent explicit player attacks retain the old multi-retaliation behavior.
- Acquisition requires current target-to-player distance <=6m, original source-home-to-player distance <=6m and native ContainsSegment. Home6 is an acquisition check, **not** a new continuation leash: existing NEW chase leash12, speed2, tick200ms and stop1.2 remain unchanged.
- Scan interval is 500ms without catch-up. Empty scans consume the interval. Existing nonempty table is not scanned or reset. Retirement backoff is 2000ms for the same entity/generation/player life. New generation or scope does not inherit the old backoff.
- Admission sets original first damage delay1000ms and original chase delay200ms. Existing entries/cooldowns are never replaced by repeated proximity scans; original committed positive manual-hit admission remains intact.
- Finite player/live/home coordinates are required. Squared-distance overflow becomes infinity and is excluded by finite-radius comparisons. Invalid clocks and checked time overflow fail closed. Duplicates and >40 source candidates fail closed; retirement map is capped at40.

## Complexity and limitations

Production first obtains the already bounded map combat snapshot, then filters its targets and materializes eligible-prototype poses. For current map3 this means scanning164 source monsters, at most40 candidate pose lookups, sorting <=40 and <=40 LOS checks per eligible500ms scan. The pure helper's Take(41) occurs after the production delegate materializes its filtered array: it is not an unbounded-input allocation defense by itself. Current registry/owned snapshot bounds, not arbitrary external collections, supply that guarantee.

Retirement keeps at most40 entity keys rather than an indefinitely growing history. Invalid/corrupt >40 populations fault closed. Scope fields omit an explicit character string but the session owns an immutable authenticated WorldSave/lease/journal; current map ownership is checked before mutation. This is not a client-selectable multi-character helper.

No original hostility inference is made from Race2 or camp0; source1183 sense settings remain unknown in retained projections. This is a NEW opt-in acquisition experiment, not recovered original AI/skill fidelity. Actual passive Main and server off/on results must be assessed separately before activation; no such success is asserted by this packet.
