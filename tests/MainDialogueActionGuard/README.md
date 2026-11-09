# Dialogue action presentation guard

Incremental three-production-file patch over main153022 plus the separately validated LatePages patch. It must be applied after LatePages; neither patch is published by this worker. No main files were edited.

## Defects and fix

Refresh alone is insufficient: after a presentation becomes invalid and before the next process frame, the existing button can still emit ACK or Accept. The exact pre-fix View reproduced both calls. Confirmation can also wait for the real lifetime transition semaphore while its view expires.

The View now checks its guard at the actual button entry and captures its binding generation, controller and lifetime. The lifetime rechecks that predicate after obtaining its transition lock. False or throwing guards reject without protocol action or connection disposal. Dismiss also rejects an expired presentation without Cancel. A null guard retains the old valid path. Already issued operations are not cancelled, retried or rolled back.

An additional old-callback defect was closed: a transport exception from an earlier awaited confirmation must not Retire a replacement binding. Catch and success refresh now act only on their captured binding. The test holds a real old-controller ACK, binds an independent new lifetime, then fails the old ACK and proves the new form, session and subsequent ACK survive.

## Actual validation

30 actual Compile entries, real Godot View/DialogueForm, production controller and lifetime, controlled exchange. action-01: 27 checks before the old-await catch ownership addition. action-02: final 31 checks, exit0, 5.27s, peak group409124KiB/process342968KiB. Original120s/1024MiB group/768MiB process and disk gates remained unchanged. Final monitored allocation1,343,488B below12MiB; post-run free2,483,740,672B. No resource failure or skipped original assertions. Both runs and their source/output identities are retained.

Same-frame real Button.Pressed signals exercise ACK and Accept before Refresh. The queue test deliberately holds the actual lifetime semaphore for deterministic scheduling; it does not invent a server transaction. Replacement-bind, throwing-guard, null-guard and expired-Dismiss cases passed. Runtime MVID and PortablePDB source hashes identify the actual fixture and relevant production/control files.

This is component-level protocol-call counting, not real TLS, persistent saves, Actor input dispatch or a replay of the prior218-check native integration. The pre-fix controls are the exact locally tested LatePages View with only the class name renamed; they share the unchanged behavior of the lifetime with its optional guard omitted. No stub View or controller is used. No restricted login scene or v2 target was run. Old30-check component Probe/project/scene/DLL/PDB and first27-check revision are preserved. Absolute paths identify the cloud evidence; this is not a standalone portable build recipe.

Only the three-file incremental patch and these seven text evidence files plus this README belong to this candidate. No credentials, binary assemblies, saves, or unrelated refused payload are included. Publication remains with the single main owner and current approval policy.
