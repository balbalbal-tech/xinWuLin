# Medicine shortcut network candidate

Final candidate compiled and executed in the coordinated SECOND run. It consumes original 433/434 under the new, opt-in CombatMedicineShortcut capability, requiring CombatMedicine. The server owns the separately persisted complete 33-slot configuration. No received kind-0 snapshot means Unknown, not empty.

Original source: SpellState.cs88..119 and188..203; GameSessionHandler.cs2023..2045/4634; itemQuickUseForm.cs313/327/358. Exact source pins accompany this document. Original433 is U8 kind + String16 comma-paired text. Original434 is U8 entry count followed by U8 kind and String16. Neither carries an RPC SN. Kind0 is item shortcuts; kind1 tutorial data is not edited here.

MobileWorldCodec.Encode/DecodeClientDataSet handle433; Encode/DecodeClientDataSync handle434. ClientDataEntry has byte Kind/string Value. MobileItemShortcutCodec.Parse returns all33 nullable uint slots; Format emits each occupied slot as slot,type, in ascending slot order. The bounded ASCII parser, duplicate rejection and positive-ID domain are explicitly NEW defensive limits. Opaque other-slot IDs are preserved, not granted as usable items.

Only slot30 changes between null and34511. An existing34511 binding in another slot or a different item in slot30 is outside this edit domain. Other32 slots remain exact.34511 is the previously documented NEW appearance mapping for actual GS(1,0,45) medicine; it does not select that mobile prototype's original formula.

API: EnableCombatMedicineShortcut, CanUseCombatMedicineShortcut, CanBindMedicineShortcut, TryBindMedicineShortcut(), TryClearMedicineShortcut(), TryUseMedicineShortcut(). MedicineShortcut exposes State (Unknown/Loading/Ready/Error), immutable Slots, Sequence, UseIntentPending and Error. A save sends the complete433 configuration and retains its fence until an exact full434 echo. Five-second timeout reports Error and retains the fence;75 and89 do not release it. Arbitrary delayed identical434 cannot be distinguished by this original wire; the adapter relies on actual server durable publication and FIFO ordering.

Networking exclusively owns shortcut-use intent: capture actual Hero reference/scope, configuration identity, real source item instance/generation/count, then send actual2900. Once the new response is Ready, all captured proofs must still match before one original88 is sent. UI calls TryUseMedicineShortcut once and must not independently chain another88. Same-valued434 updates preserve configuration identity. Configuration changes, retirement, death, a different item or timeout cancel this intent. Expiry of the intent does not pretend to cancel an already transmitted medicine request.

Medicine.cs has two necessary serialization gates: pending shortcut-save or shortcut-use intent blocks unrelated medicine requests/use; shortcut-save also requires no existing medicine request/use. The intent is removed immediately before its single TryUseMedicine. This avoids configuration acknowledgements racing earlier2900 snapshots. Server ordering should ensure owner→434→2903/2904 for queries that publish both snapshots.

Role/map/connection retirement clears configuration and intent to Unknown. Authentication/Resume requests and exact accepted response checks use the new optional capability. Defaultfalse preserves the prior profile. No SDK was started by this lane.

## Final evidence

Driver80968 naturally exited0: Debug0 warnings/0 errors, FINALPASS95. All production/test files in this manifest match actual source and BUILD_INPUTS_SECOND byte-for-byte. FIRST34194 compiled0/0 but failed because the fixture omitted the actual UI cross-map2900 source-item initialization. SECOND changed only that fixture prerequisite; production bytes stayed unchanged. Cold persisted434 binding passed. Godot47771 is separate and was still running when this manifest was frozen; no UI result is claimed here.
