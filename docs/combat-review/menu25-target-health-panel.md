# Menu25 selected-target HP feedback

## Concrete gap and minimal NEW correction

The retained Boss-style selected-target panel was called only for the independent practice selection (`_mobileCombatSelected`). Menu25 uses `_mobileTumoSelected`, so its HP was available in the head bar and skill tooltip but never reached this panel. This was a missing route, not a request to change server health, damage, selection or respawn rules.

After the existing physics selection pass commits/invalidates the menu25 selection, `SyncMobileBladeTargetInfo` reuses its exact owner/scope/entry/creation/death eligibility gate and projects that same entry. It never looks up a UID replacement, predicts damage, caches HP, selects a target or sends a packet. Death, removal, owner/scope loss and invalid HP hide the panel. A respawn needs a fresh explicit selection. Non-damage action demo cannot claim health; non-blade modes leave the practice consumer alone. Original Boss art is reused, and this new placement/eligibility remains labeled NEW.

## Focused verification

Run with a writable DOTNET_CLI_HOME and NUGET_PACKAGES:

    python tests/MobileBladeTargetFeedback/run.py --dotnet /path/to/dotnet

21 checks pass with the production target-info leaf linked unchanged, the existing menu25 identity gate and head-HP adapter extracted unchanged, and a real 29-entry camp registry populated via actual ordinary82 encoding/decoding. Checks cover per-entry HP changes, current denominator/low-health text, other-target isolation, explicit switch, unavailable-max clear/recovery, zero HP, authoritative death with HP1, post-death identity invalidation, actual83/new82 same-UID respawn, explicit reselection, owner/eligibility/scope loss, and mode isolation. The existing practice text probe passes 17 checks unchanged. Running the new regression against the read-only baseline fails at the missing menu25 call-site before compilation.

The owner/negotiated-eligibility seam and UI/Actor draw nodes are explicit test doubles. This is not real Godot mouse delivery, native pixels, a Host combat run, or proof of original Unity appearance. No full client build was run in this lane; the parent integration lane owns that build. No head-HP production code, hotbar, network protocol, server rules or original assets changed.
