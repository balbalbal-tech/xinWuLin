# Ordinary Lobby confirmed name and readonly-flight retirement

Full Client: 110.30 seconds, 0 warnings/errors. Original HUD/hero name 12, actual Main readonly-flight timer 16, original wire-window 13, actual Main map-boundary 8, wire protocol 71 all passed. Native final logs are clean with no leaked objects/RIDs. The unchanged readonly probe against old frozen 54259c Client fails exactly at the missing retirement of its prior Outcome timeout; this negative control is retained and is not counted as a success.

## Confirmed-name projection
Only a row captured after full normal Join admission may supply a name. Main requires the same connected lobby lease, EnteredWorld and current ordinary-life CharacterId. The exact raw name feeds actual hero Label3D and original HUD `$playerName`; long labels are clipped with full tooltip. A local Join.CharacterName, a merely prepared selection, wrong character/connection or retired owner cannot supply it. Direct-root fallback stays 新侠客 / generic HUD. No root/character mutation or new name protocol is introduced.

## Readonly retirement
The adapter snapshots the exact PendingRead before decoding. Only a fully matched/admitted reply which causes that exact read to retire can enqueue that different readonly flight ID for timeout removal. Main drains those IDs immediately, so it does not wait for a late reply. A new Select/request timer is untouched. A later exact retired List/Outcome requires the codec, current transport, RequestId/Operation, SessionId and read directory/operation scope checks; its explicit RetiredReadonly disposition removes only its own receipt bookkeeping and does not admit payload into state. Arbitrary Admit(false), duplicates, wrong session/op/directory and unknown request IDs never prove a mutation outcome. Disconnect and completed entry clear the temporary bookkeeping.

The native Main timer fixture inspects real handler dictionaries and runs Refresh after proving the retired read is absent; it does not claim a 30-second wall-clock observation. The full real Main owner must independently verify the new candidate names and directory idle behavior. Old 54259c create/resume/Career1 live results are baseline evidence only, not tests of this patch. Post-Select successful handoff still rejects out-of-order Lobby messages as before; no broad reorder permission was added.

## Dependencies and boundaries
Five production deltas over ui-lobby-main15: Main Mount, Lobby partial, HUD partial, original HUD view, wire adapter. All other approved dependencies and main8a29 reaction3 remain. Later tracker navigation changes are a separate integration input. No default BAT switch, schema changes, migration, fake career mappings, or Git writes by this lane.
