# Explain unresolved original portal eligibility without opening travel

The published source-contract travel chain uses the existing diagnostic `original_travel_eligibility_unverified` for entrances whose original travel qualification has not been recovered. The generic portal feedback previously displayed this raw identifier or the generic carrier label. This independent presentation patch adds Chinese explanations in the existing `Blocked` and `BlockedLabel` switches:

- 原版传送资格尚未恢复；此入口保持关闭，不能仅凭地图或导航资料通行
- 原版传送资格待恢复；入口保持关闭

This is NEW explanatory wording, not recovered original-client text. It does not equate unresolved original eligibility with an ordinary unobserved future portal. It changes no availability, source contracts, navigation, map admission, server code, buttons, callbacks, requests, persistence or launch flags. It adds no map and no route. The original code remains in the existing directory tooltip diagnostic line.

## Isolation and duplicate check

Based directly on main b40e2c87871573553ad2340f415fc12a3b67d7a2, without importing the cumulative map518/source-contract branch. This accepts the existing string as presentation input only. All 82 locally available map-related remote-tracking branches were checked for this mapping; none contained it. The denied b704b6387 is not an ancestor. The exact-ID-search candidate and its full Client build are not included or retried.

## Verification boundary

The small console regression links the actual production feedback source. It covers long and short eligibility wording, retained closure, scope/current-map permutations, selected/multiple carrier permutations, retired state, pending ownership priority, group disabled state, unchanged existing/unknown/empty reasons and action-reply classification. It does not compile the full Client or execute Godot, a Host, movement, transfer or saves. Pure feedback results are not UI/engine acceptance.

The existing shared runtime lock serializes execution. Initial nonblocking lock acquisitions returned busy before any test process or log existed; they were not test failures or protection denials. Execution subsequently queues on the same lock with the unchanged existing guard, 60-second execution timeout, 2048 MiB group and 1024 MiB process RSS. No lock is removed, replaced or relaxed, and the guard's GC limit is unchanged.

Result: all 19 assertions passed, build output contained no warnings or errors. The guard exited 0 in 3.26 seconds, without a bounded failure; peak aggregate RSS 299,384 KiB and peak process RSS 156,592 KiB. Logs and the unmodified guard result are retained beside this note. Full Client/Godot/Host acceptance remains unrun.
