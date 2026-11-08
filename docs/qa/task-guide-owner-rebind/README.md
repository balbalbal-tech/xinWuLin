# Schema18 minimum cold-owner recovery

Fixed integration base:0b89a272ab23b0a215cc7b11b43c0f528a933fa3, combining the task fixes/cancellation and GS17 work. Schema/profile ownership was coordinated with the equipment lane. New explicit profile:NEW-all31-multipart-reviewed-guides-rebind-fresh-v2, schema18. No old roots are migrated. Old16/17 manifests and GS17 runtime prohibition are unchanged.

The reviewed partition is version2, with up to64 append-only OwnerBindings independent of the original10 business transactions. Bindings contain the original business hash, exact pre-CAS root, new real owner world and an exact zero-reward bound state. Their root history is validated separately, preserving business indexes and reward receipts. Core restoration occurs only after the binding is durably acknowledged. Prepare/Confirm bind actual lease, MapJournal, current root, identity and deadline; callbacks are reentrancy guarded. Normal task capabilities still bind the full shared root.

The first slice enforces empty equipment and exposes no18 equipment action. The old16 equipment action rejects18. There is no18 lobby/factory/Host/TCP/UI route in this change. The root and source authority are real Store/Core/MapJournal/native geometry, not patched fixtures.

Results, original120s/1024MiB group/768MiB process guard:
- Final source build:3.51s,0warnings/errors.
- Actual Ready cold-owner recovery:31.58s,54 checks. Original650 is submitted once, total720/shared upgrade history is preserved, a second cold owner binding cannot pay the Completed instance again. Business count stays4 despite2 bindings. Exact cold history and rehashed source/receipt negatives pass.
- Existing14–16 compatibility:11.04s,45 checks.
- Existing GS17 actual creation/cold-open/semantic rejection/runtime-disabled:7.02s,108 checks.
- All86 formal dependency DLL pins matched. No guard fired.

Failure evidence retained: initial nullable and duplicate-local test compilation failures; a fixture incorrectly advanced connection generation on same-lease travel and was correctly rejected; a real Ready submission encountered the old independent validator's world equality. The latter is handled only on version2 by validating the original visit against its original world and then validating the separately acknowledged monotonic owner binding. Old independent helpers are unchanged. Failures were ordinary compile/semantic failures, not protected timeouts. No protected run was repeated.

Scope: all modified Store/Core sources and actual source binding compiled, with unchanged formal dependencies. No fullHost/Client build. Active-phase/1268/1269 cold runtime, rebind publication fault injection and18 UI routing are not validated here. Inherited Submit fault modes were not run. Only source/tests and logs are committed; fixture saves remain outside Git.
