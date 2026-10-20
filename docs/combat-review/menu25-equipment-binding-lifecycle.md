# Menu25 equipment attachment ownership

## Correctness gap

ActorView's equipment duplicate fast path previously accepted an equipment identity and the sum of child counts across both hand roots. That does not prove the actual source binding still exists: a detached root, a root under the wrong source socket, a root or model awaiting deferred deletion, or zero models on one hand plus two on the other all retain the same aggregate count. Reapplying the same authoritative equipment then left the malformed binding unchanged.

The source contract is already finite and recorded in CombatTestEquipmentAppearance: original PlayerController lines 918–932 assign independent PartInfo instances to the two source sockets for handType3. This change preserves that existing contract rather than adding weapons, guessing sockets, changing inventory admission, or introducing combat rules.

## Change

A duplicate is reusable only when each expected hand root is live, not queued for deletion, has exactly one live Node3D model, and is parented to its corresponding exact source socket. Unused hand roots must be absent. Otherwise both old roots are retired before rebuilding the existing registered appearance. A retiring source socket fails closed rather than accepting an attachment that will disappear with it. Cleanup avoids invoking native methods on an already-invalid root handle.

Normal duplicates still preserve instance identity and animation phase. Hand0/model0 remains an equipped identity without a model; null remains unarmed. The fix does not reset an authoritative equipment class merely because loading fails, and it does not cancel an active skill lease, change position, invent an animation, or alter server validation.

## Verification and limits

Run tests/EquipmentAppearanceBinding/EquipmentAppearanceBinding.csproj with the recovered .NET 8 SDK. It compiles the actual changed equipment leaf against deliberately small Godot, model-loader and binding doubles. Thirteen checks pass: healthy duplicate, detached root, wrong socket, queued root, queued model, malformed per-hand counts, dual-to-single, hand0 duplicate/no-load, unequip, invalid root handle, untouched leaf-level skill/position sentinel, and rejecting a retiring socket. The aggregate-count setup is separately checked.

The identical probe compiled against the pre-change leaf fails at the detached-hand reproduction after the healthy-duplicate check (exit 134). Patched probe exit is 0. This proves the leaf's control flow only. Doubles do not verify real Godot native lifetimes, mesh/material registries, imported assets, rendered appearance, timing, or complete skill ownership. Full client compilation and engine scene validation remain integration work; no live server, client or user computer was used. This is a defensive recovery case, not a claim that malformed ownership was observed in a live menu25 session.
