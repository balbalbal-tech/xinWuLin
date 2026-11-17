# Ordinary skill range hint gate

The ordinary combat HUD receives `ActiveSkillRootRangeHint` from the accepted host snapshot for the exact selected target and skill. A matching hint marked out of range now disables that skill's button and suppresses a keyboard/manual send, with a short notice. A missing or mismatched hint does not create a new denial. The host still rechecks range and remains authoritative; the client does not move, retarget, or claim a hit.

The source configuration schema names the `UseRange` field, and the host projection carries the skill ID, level, raw range and in-range result. The client consumes that projection rather than deriving its own range. This establishes the current server-data path; it does not establish that the current training skills' exact range behavior or this client-side send gate matches the original game. The gate is a new client usability rule only.

`tests/OrdinarySkillRangeHintGate` checks matching out-of-range and in-range hints, absent projection behavior, and skill-ID isolation. It is a pure rule test; it does not exercise Godot input/rendering or replace host validation.
