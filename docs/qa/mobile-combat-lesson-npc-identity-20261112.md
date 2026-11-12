# NPC lesson confirmation identity QA

Reviewed repository baseline: 8998c39a. This is a test-only addition depending on the lifecycle support files published at 856d211e9e9e5c41767812c37510d636fa9016de. No production change.

## Actual measured result

Narrow compile and identity: 3 stages, all exit 0. Runtime identity and 20 assertions: 2 stages, all exit 0. Independent outer seals accepted and complete. Compile combined allocation: 7,028,736 bytes. Runtime combined allocation: 405,504 bytes. Locks released and closed. Exact 20 ordered labels and terminal:

```text
CHECK creation_changed_same_guid_fixture
CHECK old_confirm_rejects_new_creation_before_tick
CHECK creation_change_closes_old_selection
CHECK old_creation_button_stays_invalid_after_reopen
CHECK fresh_creation_requires_fresh_offer_then_explicit_learn
CHECK dead_same_guid_rejects_old_confirm
CHECK death_change_closes_old_selection
CHECK revival_does_not_restore_old_confirm
CHECK new_death_identity_never_auto_learns
CHECK revival_fresh_offer_allows_one_explicit_learn
CHECK same_guid_replacement_rejects_old_entry_before_tick
CHECK replaced_scope_entry_closes_old_selection
CHECK old_entry_callback_cannot_target_replacement
CHECK replacement_entry_fresh_offer_one_explicit_learn
CHECK submission_and_identity_change_grant_no_skill_ownership
CHECK unchanged_owner_does_not_rebuild_confirmation
CHECK unchanged_identity_explicit_confirm_sends_once
CHECK unchanged_identity_repeat_click_still_blocked
CHECK valid_confirm_remains_pending_until_reply
CHECK valid_confirm_does_not_optimistically_learn
PASS lesson_npc_identity 20
```

## SHA256 evidence

These are content digests, not cryptographic attestations. Actual tool receipts were independently checked before sealing.

- compile_result: 355a13d603e4b022efcfa78f758b180cc6fd2c55101145ab4bca92d98bceacec
- build: 2cea0b918a0424bfd7f34a32ee96182112d278e3a0ae7e81c2405727e2fa6a55
- compile_outer: 20a34872f8ece17ea09df4523333188a97ba2975d4830a79a7395d5baa4c52cc
- runtime_result: 82e7696ff628a7a9ea49861276a366e4ac6b526931a3ee764e2a73df0970f58d
- runtime_identity: b32e939e27ae53dadc0b900476db355899ca020f2ccbb3ef7bd6916f75acf571
- runtime_outer: 5fbd55abb3d4071d5d4cb4059ec6f5403d50a863b34071d0188dc14958ebe9c4
- labels: 6adcb3a5049a79d2a192666aa51638fe7548a1245f8a1d13be7e7ad10ae5c7c8

## Scope and exclusions

The new Program source matches actual loaded fixture source-resource and PDB identity; all 11 linked support files are unchanged. The fixture DLL, PDB and MVID are recorded in SOURCE-IDENTITY.json. Shared/Protocol reuse is rooted in the successful menu build and successful 19-test build, not the old uncertain availability R2. Prior failed and interrupted evidence is preserved.

Real source excerpts exercise Main/selection, lesson callback guards and request correlation. Creation/death/entry changes are explicitly supplied by doubles. These checks demonstrate stale callback rejection and normal pending behavior in this component, not native NPC lifecycle, complete 43/44 dispatch, full Main, Host, Store, TCP, Godot or original-game equivalence. There is no new skill authority or durable learning conclusion. No production permission changes or pending bypass.

The portable project recipe itself has not been executed. It uses the same C# source bytes with repository-relative links but may rebuild dependencies and generate different metadata. The actual result applies only to the reviewed narrow direct-csc build and runtime above.
