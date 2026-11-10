# Ordinary 1204/1207 dialogue character-name substitution

The actual source pages contain PlayerName, but the current ordinary dialogue renderer previously replaced it with the same literal placeholder. This change displays the current admitted character's Name for ordinary 1204/1207 only. It does not use login account, Join.CharacterName, unjoined role selection, refreshed directory or a generic hero fallback.

## Source and owner

Original DialogueForm.GetDialogueMsgStrs/FormatDialogueMsgStrs replaces PlayerName with Hero.Instance.Name. Provenance is pinned in original-dialogue-and-owner-chain.json: retained LF4571 bytes/SHA8ea63b2f… reconstructs original CRLF4762 bytes/SHA5a35ed9c… and blob2a51108a…. NpcName has different original semantics and is not changed here.

The current owner-safe adaptation takes CurrentLobbyCharacter.Name only when it matches the authenticated task CharacterId. CurrentLobbyCharacter requires the same live lobby transport/local/receive owner, fully entered world and matching ordinary-life character; the admitted row is assigned only after validated gameplay join. Four exact production candidates are supplied with base hashes and diffs.

The context retains its existing six-argument constructor. A separate display-only property is not serialized into task scope/requests. The coordinator's original ContactCurrent predicate and actor checks retain order and outcome; an out parameter exposes only that call's verified context to presentation. Missing, blank, control-containing or overlong display metadata preserves literal PlayerName. Display text passes through the existing BBCode escaping, without changing original page text/hash, nonce, CharacterId or ACK authority. Stale owners retire the page instead of reusing a name.

## Actual verification

Native fixed01: 114 checks = previous89 regression +4 explicit source-type identity checks +21 name cases. Both1204 and1207 use real compiled source definitions and real coordinator/View. Actual physical ACK preserves nonce/CharacterId. Missing/invalid names, BBCode brackets, color tags, quotes, newline fallback, a name containing PlayerName itself, transport retirement and a newly bound owner are checked. No automatic ACK occurs.

Native first did not reach runtime: the new project accidentally omitted baseline89's existing NoWarn CS0436 for intentional current-source overlays. All63 errors were that code. Original inputs and failure records remain in native/first-preserved. fixed01 restores only that existing exception; TreatWarningsAsErrors remains true. The six affected types are explicitly checked as current-source assembly types, and all12 source PDB documents plus loaded PE/PDB identities are verified. No other warning is ignored.

Owner supplement first: 255 assertions over122 exact production-property cases plus transitions. LobbyCurrent, CurrentLobbyCharacter and the candidate name-selection expression are copied verbatim and rechecked against their pinned production files before execution. Fifteen invalid-owner dimensions and combinations, authenticated-character mismatch, transport/receive/life changes and exact display-data handling are checked. Peripheral connection/lobby objects are explicit spies. This is stronger than a regex-only wiring claim but is NOT a full Main/lobby/network run. No production admission method was moved for testing.

## Unchanged limits and retained evidence

Native fixed01: exit0/no guard stop,28.08s; group/process591672/589740KiB; cumulative39907328 bytes below48MiB. Original120s/1024/768MiB and disk/lock guards stayed unchanged. Owner supplement: exit0/no guard stop,3.26s; group/process307748/161420KiB; cumulative4395008 bytes below8MiB, using its initial60s/512/384MiB guards. Both had initial384KiB preparation limits. Pins/resources were rechecked and locks reacquired/released after completion.

Only UTF-8 source snapshots, logs and audits are included. Build paths/hashes appear, but no credentials, binary assets or player saves. Actual compiled outputs remain in the cloud targets. Production files have not been overwritten by packaging; verify all required base hashes before applying.

The preserved native first-run raw log remains local as first-preserved/first.log. Its published first.log.txt copy is byte-identical (SHA unchanged); restore that filename when checking the historical preservation list. No log was rewritten or removed.
