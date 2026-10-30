# Bounded ordinary-route navigation compatibility scan

This is read-only reconstructed route-helper/native-navigation sampling, not all-map playability, actual Host AI, source GS behavior, rendering or Windows acceptance. The exact31 navigation catalog loaded:29 native polygon maps plus explicitly isolated NEW point-road maps168/170. No visual bundles were required.

Per-map limits were8 evenly distributed eligible source monsters,192 radial target attempts,4 path queries,3 blocked candidate attempts and180 ticks per candidate; global soft budget80seconds and external process-group watchdog120seconds. Actual full scan used22 path queries and completed2.01seconds with exit0. No soft/hard budget or finite/speed/leash/segment invariant failure occurred.

Nineteen native maps had an eligible source sample with direct visible contact. Sixteen also had a real helper-planned detour sample reach visible contact. These are sample results, not a claim about every spawn or route.

Map8 and86 each safely retired three blocked samples: authoritative paths existed, but their maximum source distances were17.4601m and27.7370m, beyond the NEW12m leash. Map86 paths were65–73m, also beyond the NEW48m path limit. The map8 second path55.91m additionally exceeded that length budget. These are correct rule rejections, not missing navigation or proof that all routes in those maps are unavailable. Map105 supplied one eligible source with direct contact but no blocked sample in the limited search.

Ten native maps had no eligible source creature:2,12,22,25,29,33,38,67,71,107. Map67 contains one registry creature excluded by the existing eligibility rule; the others have no registry monsters. No monsters or AI success were invented for those maps.

Maps168/170 each have zero source monster and creature rows. Their separate entry-only point-road probe accepted eight0.4m steps and three short paths per map, all with resolvedY=0. This confirms only those road navigation API samples, not monster AI or native collision/height recovery.

The JSON files record per-map counts, candidate outcomes, safe-retirement path geometry, separate road results, exact input hashes and bounded receipts. The original140/portable163 regressions are separate and were not counted again here.
