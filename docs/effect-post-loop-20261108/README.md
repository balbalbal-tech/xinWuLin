# Reached effect post-loop order

Implements the original 70f8ae interval 710a25..710b73 after item dispatch. No frozen entry or Host code changed. The original ELF is inspected, never executed.

The executable orchestration retains the skill-query gate, signed deadline comparison (including -1), optional target lookup and notification, unconditional command 11 within the first gate even if lookup fails, and an independent unsigned final deadline gate. Global frame reads occur at their original sites, including a fresh read after callbacks; no single-frame snapshot is substituted. The packed command argument uses wrapping DWORD addition then sign extension, not bitwise OR.

Actual 172/173 managed reserve handlers are composed into this boundary in the regression. Remaining callees are REQUIRED explicit interface calls: 5d740e, 5ffb94, 70f7a0, 5ab1b0 and 6c278a. Test doubles verify call ordering and arguments only. This does not implement their NPC refresh, packet transmission, rule effects or any delivery guarantee. Completed means this orchestrator returned, not complete native semantics or Host integration. Source/target binding remains the adapter's responsibility.

NEW safety: each runner is one-shot. An exception retains prior callback side effects and blocks replay; no native exception recovery is claimed. Synthetic frame/deadline observations cover signed/unsigned extremes, missing targets, moving frames, wraparound command packing and partial callback failure. Full Host/Client and original GS execution are not tested.

Validation: 1773 checks passed in 3.01 seconds under the unchanged 120s/1024MiB aggregate/768MiB process guard; peak aggregate RSS 303224KiB. No guard trigger.
