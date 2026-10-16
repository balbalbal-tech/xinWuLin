# Own-player stamina snapshot

Baseline is the published MP batch `5c0ad5240d64461bc40782261d6464c4caa12392`. This change extends the same live own-player metric capture with Third/MaxThird, mapped to original mobile signed I64 slots11/12 (AP/MaxAP). The original GS GetStamina/RestoreStamina pair identifies Attributes11/10 as current/maximum stamina, without scaling.

The mapping between GS resources and mobile slots is explicitly NEW. The supported metric resource domain remains maximum1..1,000,000 and current0..maximum; unsupported, unloaded and retired client presentations remain unknown. Existing NEW fresh-role resources100/100 are verified, not asserted as original GS defaults. All MP behavior is retained.

This is initial/re-entry own-player data only. It does not enable live stamina consumption/regeneration, remote-player stamina disclosure or the distinct life-skill currency. HUD arrangement uses the existing physical-power slider and is labelled 体力.

Host driver29310 returned naturally with exit0, Debug0warnings/0errors, and55 realTCP checks. Actual registry resources, persisted records, wire slots and held presentation agree on first entry, successful leave/reselection and newconnection Resume/reselection. The MP checks remain passing. Godot4.6.3 production Debug driver18287 returned naturally with exit0 and0warnings/0errors;771 recorded inputs remained identical. UI appearance is left to local user acceptance; no scene test is claimed.
