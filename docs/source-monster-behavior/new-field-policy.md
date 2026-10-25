# NEW field monster policy

The existing admitted combat-test field deployments now consume two explicit NEW policy values from `config/combat-test/monster-field-policy.v1.json`: a 10000 millisecond wall-clock respawn delay and an 8-event snapshot tail. These are not original GS timing, AI or drop semantics.

The embedded resource is bounded, byte-pinned, copied before hashing/parsing, and strictly validated. Missing or changed bytes fail closed. The server policy permits a 1–60000 millisecond delay and an event tail between 1 and the unchanged shared ceiling of 8. The committed byte seal remains the current 10000/8 policy, so this change does not reinterpret persisted deadlines or alter replay. Future tuning requires deliberately updating the seal and reviewing deadline replay; no old-save migration is implemented or promised. Shared QA constants are not the production server value provider.

Only death-deadline addition and snapshot TakeLast read the new values. Addition, overflow checks, ordering, generation/owner proofs, deployment counts, template/model bindings, positions, original source timing and all admission checks remain unchanged. Source drop/BossAI reference presence grants no execution authority.

Validation is configuration/schema parity and compilation only; no gameplay, listener, native GS executable, or runtime admission validation was performed.
