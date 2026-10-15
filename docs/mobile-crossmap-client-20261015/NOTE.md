# Explicit paired cross-map client capability

New exact authenticated profile: new-mobile-ordinary-creature-repeated-crossmap-v1. Client adds --mobile-crossmap-v1 alongside the existing mobile bootstrap, ordinary-creature and repeated-path flags. Invalid or duplicate combinations fail. Existing profiles retain their same-instance transition restriction.

For this profile only, server-directed44 can switch between exact uid1/type1 maps25 and8 for the currently selected/authenticated Hero and connection. Both previous and next instance must be supported; same-instance44 remains supported.43 retains old visible objects and retires movement.44 cancels the old map/movement/ordinary scope and replaces the descriptor; new Hero82 owns a fresh repeated state and reads that map navigation. Map8 has no ordinary NPC scope. Return25 creates a fresh ordinary scope.45 is still sent by the existing current-binding geometry completion callback, including the separately published Map8 no-NPC fix. No new portal request or acknowledgement is added.

This is a NEW explicit capability paired with the server fresh-save/portal policy. It does not establish original GS portal timing or identify old same-connection empty45 by wire epoch. Local tokens only prevent obsolete async callbacks; server serial admission remains necessary. Client source alone cannot prove an actual walk caused server transfer.

Validation: session47872 ended0 at2026-10-15T08:15:10Z. Single Debug console and normal Godot Debug compilation both zero warnings/errors;20 synthetic TCP checks passed:25→8→25, old-profile rejection, invalid Hero/uid/type,43 retention,44 retirement, old geometry epoch rejection, reverse ordinary creation, EOF and capability constructor guard. No engine resource load or actual server portal test in this client run. Publication test SourceRoot is repository-relative; executed copy used isolated paths.

Two source preimages: facade from the preceding84 consumer, UI from published Map8 automatic45 fix3373b10. This patch does not include or overwrite those payloads. Pair with server exact profile implementation before normal use.
