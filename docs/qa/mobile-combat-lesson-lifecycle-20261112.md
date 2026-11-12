# Mobile combat lesson lifecycle: 19 assertions

## Actual result

A new dedicated compile and a separately admitted runtime both completed successfully. Two new csc stages compiled the fixture and its identity verifier; a third stage checked actual loaded source/resource/PE/PDB identity. The later run reloaded those identities, then emitted exactly 19 unique ordered CHECK labels and PASS lesson_lifecycle 19. Both runtime stages exited 0; final accounting completed and no cleanup errors remained.

The 19 assertions comprise 7 close/late-reply checks,5 premature-reopen checks, and 7 retirement/late-packet checks. The tests exercise current client methods with explicit doubles, not a full game or server.

- Tested fixture PE SHA256: 575c15cdffaaa8192d9f635aee4a81ae8f81d2a7f87036186a5cc78358c07f36
- Tested fixture MVID: 71103c78-483a-4e2b-b4b8-670533f59ad4
- Runtime terminal result SHA256: dceb95fa2d853c383094698ec51da69fa3610aec0c62b9805fb350f9b131989d

All 12 published C# fixture files exactly match the source resources in the actual compiled assembly. The seven generated excerpt files were regenerated from 24 source spans and matched byte-for-byte. Two linked source baselines:

- MobileCombatShortcutBook.cs: 7dfbfcdeab03cbd63635f7bdafc92a803b12609003a4d0a9ab5e89c0952a01b1
- MobileEquipmentCombatLaunchOptions.cs: 18efdd1541fd09a87478b7c27dcd5c14fe2f28f9d8d617c946e1b8b1b6e5da3d

## Reused dependencies and reproduction

Shared and MobileWorldProtocol came from a separately successful menu component build. Their real DLL/PDB bytes, MVIDs, private source resources and original public resources were rechecked. All 300 production source files matched the selected sources. These dependencies retain their original menu informational-version/resource provenance; they were not relabelled as newly compiled lifecycle assemblies. The new fixture/verifier comprised 20 compiler inputs including generated metadata.

The repository-relative csproj and extractor are reproduction packaging. The extractor was checked statically; the portable SDK/MSBuild invocation was not run. This is not a claim of full repository CI passing.

## Tested meaning and limits

Closing a lesson does not cancel pending Learn. A correlated late reply may update the actual client cache, but does not reopen the closed view. Reopening too early does not remove the pending guard or silently queue another Open/Learn. The exact combat retirement method removes the old correlation and cached lesson; an old reply cannot consume a new query.

The fixture uses recording sends, synthetic accepted replies, a deadline-completion recorder, and session/scope/NPC/Godot doubles. Retirement invokes the real method directly and supplies retired/replacement scope facts while reusing an NPC double. Full 43/44 dispatch, timeout scheduling, native UI rendering, authenticated sockets, Host/Store execution, durable learn/save/reopen and new-map NPC identity are not validated. Unrelated cleanup domains are stubs.

No production edit, pending-guard relaxation, automatic Learn resend or skill authority change is part of this release. The independent older availability UI 74-check run remains incomplete; its interrupted verifier and the earlier CS 1503 failure are not relabelled as successes. Old 199/74 evidence and the separate 12 unrun boundary additions do not establish this new 19-assertion result.
