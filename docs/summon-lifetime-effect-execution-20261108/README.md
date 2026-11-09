# Effect 347: actual lifetime handler and reached B58 replacement

Implements the complete normal-return control flow of `728214` (RevivalLifeTimeEnhance), not a new constructor, script runner or Host entry. Its effect value must already be the final dispatched value. The real target, NPC pool, player association container and skill virtual method remain explicit live dependencies.

The handler checks actual kind 13, resolves owner by E8 without adding a positivity gate, compares owner identity with target EC, resolves player, scans live 84-byte association records by target identity, then rechecks count. It reads signed level before unsigned skill ID, looks up that associated skill, captures virtual slot 0x20, re-reads signed level and invokes selector **0x14 (decimal 20)** using the resolved owner. It does not revalidate identities after these callbacks. The associated skill/level is not necessarily the source skill 370/level.

After the virtual call, it computes signed DWORD wrapping `(selectorResult * 18) * effectValue`, divides by 100 toward zero, then reads current deadline and adds for mode zero or subtracts for any other mode. Deadline -1 receives no special protection. Activation and withdrawal can use different live bases and need not cancel.

The test combines this handler with the existing actual held-record B58 reached null-target replacement executor: old payload value 10 is revoked, the live duration basis changes, then new payload value 25 is applied to the same target and old held node identity is retained. This is the already-admitted null-player branch, not the non-null 40-DWORD display scan. The latter still stops before B50 because native fields overlap linked-list/tree containers.

## Evidence

Original ELF `derived.data` SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; complete FDE `[0x728214,0x728467)` is 595 bytes, SHA256 `b29db582fe6e8984ff71a55986ebb538afd49680231e3ee9173a09f8a1ae0ce5`. Checked against independent complete disassembly, not inferred from names. No script or frozen evidence commit is imported.

## Limits

- The virtual selector is not a plain original-table read. Real KSkill slot 0x20 (`6ab57e`) also applies resolved-owner `1928` modifiers. Tests explicitly supply a selector dependency, not a claimed live original duration.
- Association accessors must describe valid live object/container domains; native out-of-bounds memory behavior is not emulated or silently repaired. Callback exceptions propagate; no transactional rollback or automatic retry is introduced.
- No actual NPC construction, live pool/manager binding, original script execution, global ticking, network delivery or full damage/Host integration is claimed.

The integration sample uses associated skill 695 at level 3, distinct from held skill 370 at level 8. A separate negative signed-level case verifies that the manager call receives -2 and rejects it without manufacturing a usable skill object. No claim is made that supplied positive-level test objects were loaded by the original manager.

## Verification

Focused executable test passed **1,357 checks**, exit 0 in 3.01 seconds under the unchanged shared-lock guard (120 seconds, 1024 MiB group, 768 MiB process). Peak observed group RSS 299,208 KiB and process RSS 154,112 KiB; no guard triggered. It exercises signed overflow/truncation, all nonzero modes, -1 deadlines, missing participants/record/skill, count recheck, lookup-side record/identity mutation, virtual-side deadline mutation, exception propagation, and real held-node replacement callback integration. This focused pass is not a full solution/Host validation.
