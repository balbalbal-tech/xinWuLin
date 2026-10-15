# Network source alignment archive — 2026-10-15

Publication baseline: `2294823518e758e16b7f53077719f32a3e3ed919`. This batch changes documentation only. All findings are static source reviews; no SDK, original GS executable, client runtime or new acceptance test was run for this archive. Prior test outcomes remain historical evidence with their own scope.

## Fixed sources and scope

Original mobile source: jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8. Original GS ELF SHA256: ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf (GS repository 5988037fa7f800370581c30c23d3b12a37655a9c). Resource inventory: jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72. Individual PINS/inventory files and reports identify exact historical reconstruction snapshots; they must not be read as a claim that every inspected file equals the publication baseline.

No PiP transport/activation, original LZ4 stream, live65535 fragmentation, global Tag2 persistence, full native transfer business, or native6/7 gameplay admission is enabled by this documentation. Existing unsupported producer/consumer boundaries remain explicit.

## Existing clock material, referenced rather than duplicated

- [3/4/5/6/7 codec contract and historical tests](../mobile-clock-protocol-20261014/REPORT.md)
- [Native3/4 integration contract](../mobile-native-ping-20261014/SOURCE_CONTRACT.md)
- [S2C5 metadata consumer](../mobile-systemtime5/NOTE.md)

The clock source pins are also reused from [published SOURCE_PINS.json](../mobile-clock-protocol-20261014/SOURCE_PINS.json), an exact blob duplicate omitted from this archive.

These three existing documents were read at the publication baseline. The archived clock comparison retains only the distinct PC GS heartbeat evidence and references the published mobile contract. The later anchor-lifetime study adds historical reachability and arithmetic analysis.

## Included files

- [observer-pip-lifecycle-study/REPORT.md](observer-pip-lifecycle-study/REPORT.md) (5537 bytes)
- [observer-pip-lifecycle-study/GS_FUNCTIONS.json](observer-pip-lifecycle-study/GS_FUNCTIONS.json) (15047 bytes)
- [observer-pip-lifecycle-study/LUA_REGISTRATION.json](observer-pip-lifecycle-study/LUA_REGISTRATION.json) (365 bytes)
- [observer-pip-lifecycle-study/gs/80dd8c.asm](observer-pip-lifecycle-study/gs/80dd8c.asm) (3854 bytes)
- [observer-pip-lifecycle-study/gs/80e140.asm](observer-pip-lifecycle-study/gs/80e140.asm) (4795 bytes)
- [observer-pip-lifecycle-study/gs/80e30a.asm](observer-pip-lifecycle-study/gs/80e30a.asm) (4273 bytes)
- [player-remove-lifecycle-study/REPORT.md](player-remove-lifecycle-study/REPORT.md) (9521 bytes)
- [player-remove-lifecycle-study/GS_FUNCTIONS.json](player-remove-lifecycle-study/GS_FUNCTIONS.json) (36204 bytes)
- [player-remove-lifecycle-study/SOURCE_STRINGS.json](player-remove-lifecycle-study/SOURCE_STRINGS.json) (1177 bytes)
- [player-remove-lifecycle-study/gs/4ca520.asm](player-remove-lifecycle-study/gs/4ca520.asm) (16554 bytes)
- [player-remove-lifecycle-study/gs/6ddb00.asm](player-remove-lifecycle-study/gs/6ddb00.asm) (7367 bytes)
- [player-global-save-consumer-study/REPORT.md](player-global-save-consumer-study/REPORT.md) (6596 bytes)
- [player-global-save-consumer-study/save-pop-and-payload.asm](player-global-save-consumer-study/save-pop-and-payload.asm) (7046 bytes)
- [player-global-save-consumer-study/saving-state.asm](player-global-save-consumer-study/saving-state.asm) (3766 bytes)
- [player-global-save-consumer-study/goddess-response.asm](player-global-save-consumer-study/goddess-response.asm) (11730 bytes)
- [player-global-save-consumer-study/quit-pop.asm](player-global-save-consumer-study/quit-pop.asm) (1626 bytes)
- [lz4-original-dependency-study/REPORT.md](lz4-original-dependency-study/REPORT.md) (2623 bytes)
- [lz4-original-dependency-study/RESOURCE_INVENTORY.json](lz4-original-dependency-study/RESOURCE_INVENTORY.json) (10477 bytes)
- [lz4-original-dependency-study/fixed-resource-lz4-stub.cs.txt](lz4-original-dependency-study/fixed-resource-lz4-stub.cs.txt) (1284 bytes)
- [mobile-original-transport-plan/REPORT.md](mobile-original-transport-plan/REPORT.md) (8721 bytes)
- [mobile-original-transport-plan/PINS.json](mobile-original-transport-plan/PINS.json) (1128 bytes)
- [mobile-original-transport-plan/PIPELINE_PINS.json](mobile-original-transport-plan/PIPELINE_PINS.json) (449 bytes)
- [clock-heartbeat-source-study/REPORT.md](clock-heartbeat-source-study/REPORT.md) (2771 bytes)
- [mobile-clock-anchor-lifetime-study/REPORT.md](mobile-clock-anchor-lifetime-study/REPORT.md) (4433 bytes)
- [server-system-time-source-study/NOTE.md](server-system-time-source-study/NOTE.md) (2393 bytes)
- [mobile-speed-instance-lifecycle-study/REPORT.md](mobile-speed-instance-lifecycle-study/REPORT.md) (4808 bytes)
- [mobile-speed-instance-lifecycle-study/PINS.json](mobile-speed-instance-lifecycle-study/PINS.json) (1894 bytes)
- [mobile-ready-first-move-order-study/REPORT.md](mobile-ready-first-move-order-study/REPORT.md) (4357 bytes)
- [mobile-ready-first-move-order-study/PINS.json](mobile-ready-first-move-order-study/PINS.json) (2021 bytes)
- [mobile-login-order-source-study/NOTE.md](mobile-login-order-source-study/NOTE.md) (4045 bytes)
- [network-exit-order-study/REPORT.md](network-exit-order-study/REPORT.md) (6083 bytes)
- [network-exit-order-study/PINS.json](network-exit-order-study/PINS.json) (1090 bytes)
- [mobile-clock-anchor-lifetime-study/PINS.json](mobile-clock-anchor-lifetime-study/PINS.json) (1284 bytes)

## Evidence selection and limits

GS_FUNCTIONS inventories describe complete historical research sets. Only the assembly files listed above are attached here; no claim is made that every indexed FDE accompanies this archive. Reports may cite other existing studies as context. Full fixed-source pin records are retained, but referenced local research snapshots are provenance, not instructions to run or enable code. No runtime source or executable binary is included.
