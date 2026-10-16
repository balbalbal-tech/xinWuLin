# Explicit NEW practice supply network

This extends the existing opt-in mobile combat-practice adapter, not an original GS or jian2Code supply opcode. `OrdinaryCombatOp.Supply = 2436` uses the existing versioned JSON framing, RequestId, and 2434 reply / 2435 changed-state consumers.

The request derives from `OrdinaryCombatOpenRequest` and carries actual Generation, MovementSession, PositionRevision, LearningToken, ExpectedActorRevision and ExpectedPlayerRevision from the latest server state. Optional inherited LessonSkillId remains omitted by the mobile facade. `OrdinaryCombatState.CanSupply` defaults to false and is omitted when false. Only the actual Host teacher/contact, resource, pending-cast and cooldown policy determines this value.

`TrySupplyCombatPractice()` requires the actual server CanSupply and nonempty issued token, then the existing connected/live/current-role capability and single-control-request gate. Sending returns an admission result only; it does not change Gas or claim durable success. The existing correlated 2434 and actual-owner 2435 handlers consume the server result. Existing retirement clears the lesson/token. The existing Open method already permits learned players, so no relaxation is necessary. The Open payload gate explicitly excludes the new derived Supply DTO.

This candidate changes only the shared protocol and combat-practice partial. The main client's existing request-helper hooks cover the new operation, without a main-file change. The previous tested combat timeout fence remains byte-for-byte intact outside these minimal additions.

Validation: run64765 natural exit0, Debug0/0, FINALPASS82 actual TCP checks. Both production files exactly match BUILD_INPUTS_THIRD and the executed source. No Windows execution is claimed.

Prior attempts remain failures:73222 fixture compilation rejected nullable Supplies access (fixed with a pattern-bound local);36155 compiled production but the real return portal failed the strict idle-transfer gate. The final run keeps the real UI AdvanceRepeated path and consumes the separately owned typed-idle/retained-arrival Host fix. No transfer guard was relaxed in these files.
