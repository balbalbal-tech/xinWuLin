# Actual carried cash snapshot integration

Baseline: published portal-fence main `2728610afc79ff04264095fb7247f06865ef75fd`. The portal main-Client change, successful Auth/Leave fences, MP/AP and 603 remain dependencies; this batch does not republish them.

The actual own-player metric82 builder reads the authoritative complete actor snapshot twice under the Host gate, validates identity/generation/revision and the live sender scope, and writes signed I64 slot27. Missing cash is rejected. The existing mobile admission remains strictly Cash==0; no nonzero balance or payment producer is enabled.

Original GS Money/Earn and original mobile Gold denomination both use copper units, with10000 copper per gold and100 per silver. The cross-version mapping is explicitly NEW, source-backed1:1, without scaling/truncation. The client only publishes nullable known cash for the explicit supported metric profile and loaded own82 with raw slot27==0. Unloaded, retired and unsupported states stay unknown. Other currency categories stay unknown.

The existing backpack gold/silver/copper labels consume this actual snapshot and use integer division/remainders. The original visible label paths were checked against the fixed LegacyRoleBagForm JSON. This does not claim an actual scene/visual acceptance run.

Host driver82584 returned naturally with exit0, Debug0warnings/0errors and74 realTCP checks. First entry, successful leave/reselection and newconnection Resume/reselection compare actual complete actor cash, persisted cash, decoded27 and nullable presentation, preserving the MP/AP checks. No fixture writes currency or edits saves. Godot4.6.3 production Debug driver89001 returned naturally with exit0 and0warnings/0errors;771 input hashes remained identical. UI scene/visual acceptance was not run.
