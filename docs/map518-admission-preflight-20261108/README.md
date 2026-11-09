# Tianlao original entry and admission preflight

This offline component joins the four real client sidecars, original worlddb
entry evidence and unchanged production catalog. It is a preparatory identity
contract, not a new runtime policy, installed map row, travel permission or
admission override. It depends on2b48b2652 and the source/real-loader chain.

It keeps five distinct identifiers explicit:
- Original client map518 and scene518.
- Resource ID10518 / scene10518_tianlao.
- NEW runtime map1000518, never claimed as an original GS map ID.
- Original teleport point759, not the unrelated teleport point518.

The Android resource revision80d85636 and source/catalog schema revision10997606
remain separately named. The original worlddb hash must match the catalog and
entry evidence. Exact original X/Y/Z must match the navigation spawn and its
provenance. Actual shared NavigationMesh and client SourceGroundSampler check
entry containment and source ground height. Navigation bake height cannot be
substituted for source entry Y=0, and outgoing pop_map_id2 coordinates cannot
be treated as a518 entrance. The animated sidecar must retain all55 bindings.

The actual production RequireRuntimeAdmission method must continue rejecting
the unchanged518 catalog row. A preflight invocation rejects a promoted row,
a populated entry override, a changed runtime namespace, flipped Z, substituted
resource/scene IDs, unrelated teleport IDs, changed worlddb, or a fabricated
travel-eligibility flag. The result always states FormalAdmissionAllowed=false
and OriginalTravelEligibilityVerified=false. It has no method to approve or
write production configuration. A future deliberate integration still needs
its own source, visual, gameplay and client/server acceptance.

The small test compiles the new component and actual SourceGroundSampler,
references the already source-verified Shared DLL with its exact SHA256, and
never starts a Host, Godot or complete Client build. It exercises the successful
candidate and negative identity/promotion cases under the original guard.

## Visual blocker retained

A separate uncommitted visual probe attempted only an isolated local Xorg dummy
display. It exited in0.25 seconds because local/unix listening sockets could
not be established, before Godot or compilation. No protocol, permissions or
resource guard was changed and no retry was made. No screenshot exists. The
previous headless loading and animation tests do not count as visual acceptance.
That candidate and logs remain separate; this commit does not present it as a
completed visual feature.

Verified:17 checks passed, including15 mutated identity/entry/promotion cases.
Build had0 warnings and0 errors. Original guard completed in3.26 seconds,
peak group307428 KiB/process156404 KiB, no protection trigger. candidate.json
contains the verified original759 entry and separate source-revision roles,
but explicitly keeps both admission and original travel eligibility false.
No production configuration or runtime map files changed.
