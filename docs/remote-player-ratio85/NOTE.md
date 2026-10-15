# Remote Player proportional HP bridge

This is an explicit NEW cross-version payload adapter. The recovered GS qualified observer sample carries a low-eight-bit HP percentage, not absolute HP. A known remote Player now receives mobile opcode85 fields3/4 as that captured byte/100 on each existing qualified sample opportunity. No dirty filter or new timer is introduced. Optional movement48 follows85. The original PC25 did not contain these mobile packets.

Initial remote82 computes the same recovered percentage from its actual Metric snapshot. An unknown object discovered by a qualified sample uses the sample's captured byte for82, rather than rereading post-update HP. The owning Hero82 remains absolute. The recovered integer arithmetic, including wrapping multiplication, signed division and low-eight-bit conversion, is supplied by the separately published percentage correction. Values101..255 are preserved, not clamped.

Recipient Ready/known-object/selection/lease checks and same-socket queue behavior remain in force. This does not add a resource mutation endpoint, death inference, combat or HP-bar UI. The targeted test prepares73/120 through the existing persisted Metric transaction after leaving, restores the real root by normal selection, and checks remote60/100 versus own73/120 using actual two-account TCP. It does not validate rendered UI.

Validation: single Debug build, 0 warnings/errors; 22 actual two-player TCP checks PASS. Driver28459 naturally exited0 at2026-10-15T11:55:15Z. Build/test/driver exit markers are all0. Baseline main9f8ac228 includes the published membership and percentage correction.
