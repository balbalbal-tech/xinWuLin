# Initial Hero stamina/AP presentation

Fixed jian2Code Unit.cs57/59 reads AP/MaxAP as signed64 slots11/12. MainWindow.RefreshPhysicalPower1353..1364 renders AP/MaxAP when MaxAP!=0, otherwise0, and prints the raw pair. The current source GS GetStamina/RestoreStamina binding is documented by the Host owner batch. This is stamina (体力), not the separate life-skill query's crafting currency.

Existing82 decoder retains these signed64 slots. The immutable Hero projection now holds nullable Ap/MaxAp and snapshot exposes CurrentAp/CurrentMaxAp/CurrentApRatio. Only the already explicit metric-resource projection gate and actual MaxAP1..1000000/AP0..max domain produce known values. Outside the finite domain remains unknown; this does not redefine original zero-valued AP. No fabricated default or new network capability is introduced. The retained parameter name allowMetricMp now gates both source-backed finite metric-resource projections, avoiding an unnecessary public API/main-client call rewrite.

The actual owner is StoredMobileMetric.Resources.Third/MaxThird, captured from the same live runtime by Host and emitted in own82. Values are refreshed only by real initial/reentry82. No live84/85 consumption or stamina simulation is added. MP projection remains unchanged. Role/map creation retirement clears both via the existing Empty presentation;43 retains old Hero until44 as already documented for MP.

Validation: driver29310 natural exit0, Debug0/0, FINALPASS55 actual Host/client initial/reentry resource checks. Production exactly matches mobile-ap-snapshot-consumer-next/source and BUILD_INPUTS_FIRST. Godot runtime remains separately evidenced; no HUD pass is inferred here.
