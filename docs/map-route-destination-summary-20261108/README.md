# Preserve the destination in long world-map route summaries

`WorldMapCatalog.DescribePortalRoute` previously displayed the first eight transitions and then a remainder count. On longer routes it omitted the destination from the route line. It now shows the starting map, first four destination maps, an explicit count of omitted intermediate maps, and the final four maps including the destination. Routes of eight or fewer transitions keep their full existing display.

This is a production presentation change consumed by the existing world-map UI, not a new route algorithm or permission. Portal records, shortest-hop/unknown-link ordering, first-leg availability checks, allowed-map filtering, source labels, full hop counts and server-validation warnings are unchanged. The ellipsis is not a direct connection.

The independent test compiles the actual full `WorldMapCatalog.cs` and checks 1/4/8/9/10/17/4095-hop directed chains, route record identity, destination visibility, exact omission counts, bounded displayed labels, reverse-path absence, unknown future links, blocked first legs and allowed-map filtering. It does not launch Godot, claim rendered visual acceptance or rebuild the whole client.

## Mobile map 518 source follow-up

At jianxia2 revision `10997606fbcb870f23762487239e6a5fa9f7db72`, the root Assets tree contains a separate FakeServer directory (tree `009490782fa4372a5081425a0f85fe7c2e743376`). Its `FakeServer.cs` blob `0df70cdac93b92fadfeb619eee591019a6277163`, SHA256 `caa29d2f93162788b98bbf5c3b5de6011d9351eed5d97d9cd464d62eeeae375e`, has OnOpcode cases 1,3,22,31,33,45,187,189,421,112,98,100 and an unhandled default. It does not implement 241/240.

Source: https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs

The repository's `Docs/服务端还原开发流程.md` describes a GS0-to-FakeServer reconstruction plan. Its claims of corresponding data/protocols are design assertions, not proof of the mobile prison's dispatch and admission rules. No local Windows path from that document was accessed. No authority was inferred from it or from GS map IDs. Map 518 remains disabled; mobile server prison eligibility is still an unresolved source requirement.

Branch is linear after `0a45c55ff`; only the Catalog summary method changes production behavior. No changes to shared startup, Host, map data or availability.

Validation: 82 checks passed, zero warnings/errors, 3.01 seconds under the unchanged guard; no guard trigger.
