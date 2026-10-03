# Suspended client-reference work, 2026-10-03

Status: **SUSPENDED / NOT GS AUTHORITY / NOT FULLY VALIDATED**.

This is an inert historical checkpoint of 48 changed/new files at base commit `980eb41`. Only the text patch and its manifest are published here. Nothing in this directory is imported by the server/client, applied at startup, or automatically executed. Existing working files were not deleted or reverted.

The project direction changed to static GS reconstruction and GS-sourced server configuration. `worlddb.bin` and all of its derived JSON/CSV/cached ID associations are excluded as authority. These suspended changes used that client-reference route and must not be re-enabled as GS functionality. The patch is for recovery/review only; its presence is not permission to apply or run it.

## Preserved scope and limitations

- Stage E skill-state server work had focused TCP/regression results before suspension. Those results cover the then-tested client-reference host, not GS semantics.
- Combat presentation planning/input had CPU checks; final ActorView, sink, VFX age/stop changes and the new real-window actor harness were **not dynamically verified**. An older included frozen manifest is stale for later edits; the enclosing `manifest.json` is the byte snapshot authority.
- Original SkillForm candidate data binding and probes were incomplete and not routed into the released skills entry. Original prefab/art may be independently reused later; the client-reference business-ID bindings may not.
- Historical QA and media changes are preserved alongside the code, without extending their original coverage to active skills, complete VFX, or GS NPC/quest identity.
- Historical test output inside the patch is evidence of prior runs, not a current acceptance result. No fixture was re-executed for this checkpoint.

## Verification

`verify_snapshot.py` creates a temporary directory, reads only the listed base files from Git, applies this text patch there, and verifies all 48 resulting SHA-256 hashes. It does not run the archived software or tests. `verification.json` records that byte-recovery test. No binaries, build caches, account data, credentials, or private conversation records are included.
