# NEW witnessed bag vacancy after bandage use

This restricted extension accepts a bandage-use vacancy only when the existing withdrawal/location replay proves the consumed item's exact previous bag cell. An unknown prior cell is not evidence. Both player and actor cuts must be immediately adjacent; the target must still be empty and the source must retain its existing eligibility. Legacy deposit/discard/move witnesses, nonce replay, permissions and atomic saving remain unchanged. No new persisted fields or protocol are introduced.

Reachable source-level flow: first stand near the GS100 warehouse contact, use a bandage with known withdrawal/location history, reopen the contact/storage read-only menus, then immediately arrange another eligible singleton into the witnessed cell. Walking or any other mutation that advances the relevant cuts expires this opportunity. This does not permit arbitrary empty cells or general GS204 arrangement. The UI now says “已验证操作” rather than listing only the older witness families.

## Verification

Independent source review covered replay ordering, exact cell/instance proof, both cuts, non-recursion, existing client selection gates and service revalidation.

- Online type compilation: 2026-11-15 15:15:38.434725 UTC, 34.216938 seconds, compiler exit 0; 1,246 pinned inputs unchanged, process group empty. Output SHA-256: `2247b860c3e80fecdef82f29cb57864e9ed27a2ce8b06626e344a1c013cf820f`.
- Client type compilation: 2026-11-15 15:17:13.012567 UTC, 64.259620 seconds, compiler exit 0; 1,867 pinned inputs unchanged, process group empty. Output SHA-256: `234b856350fd19f3b1277f9ba5ff378c0730018bd558672a7a6b99a9b8bfcc82`.
- Pure check completed 2026-11-15 15:19:36.769978 UTC in 1.284849 seconds: compile 0, check 0, eight groups passed; 175 pinned inputs unchanged and both process groups empty. Six CS0649 warnings concern intentionally unassigned structural-double fields. Output SHA-256: `83280c9780607e27fced674d42c20f44dff545a1911062f38a70fffe31cf16ac`.

The eight groups cover known withdrawal/use/adjacent movement, unknown location, wrong cell, future use, nonadjacent actor/player cuts, repeated consumption, colliding revisions and the three legacy witness families.

The two check files are fixed historical evidence for commit `dd843e9deaabb33cc278f021ceb2554936b0c384` (Replay `78bdac8a`, Policy `40303c23`) and its matching Shared assembly; do not compile them against current production sources. The current reusable entry is [LoafVacancyChecks](../../../tests/LoafVacancyChecks/LoafVacancyChecks.csproj), which includes the legacy bandage-use regression checks. `Outer.cs` deliberately supplies structural/admission doubles; full-root validation methods throw rather than pretending to authenticate. Do not include these files in production projects. This direct-compiler check executed only position replay and vacancy value logic, not real Use/HP/source authentication, Store, Host, client UI or network. The Online and Client outputs were not executed. No actual save/recovery or native interaction was tested.
