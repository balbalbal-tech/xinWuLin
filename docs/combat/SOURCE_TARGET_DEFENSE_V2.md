# Existing GS41 target defense, source v2

This change replaces the existing Daxumi (GS41) live target snapshot's NEW fixed/percent values 4/3/3 with the admitted GS template's actual pinned initial defense writes. It does not restore all monster defense or change the other five Type1 families' defense interfaces.

## Original source and projection

The existing adapter names GS 无赖. The authoritative input is the complete original `settings/npcs.txt`, revision `5988037fa7f800370581c30c23d3b12a37655a9c`, 699994 bytes, SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`. Physical row 48 has SHA256 `755c855309ad8a6c7100c9c99ab823acc59e7b2015605d409ac8e7609857c252` excluding its line terminator. Columns 19–22 are 4/3/0/4. The already published initial-write projection preserves signed low-16-bit truncation and yields slots 0x1b=4, 0x9e=3, 0x1a=0, 0x9d=4. Daxumi uses 0x1a, not 0x1b.

The small embedded descriptor is derived evidence, not sufficient runtime proof by itself. Host revalidates the real source table, row identity, headers and all four actual cell values through OrdinaryGsTemplateAdapters before creating immutable target policy. Snapshot validation again uses that admitted adapter. Client packets and world.bin do not determine server defense.

The existing display adapter 1183/4058 is retained, not asserted to be a proven historical GS-to-world.bin foreign key. No additional mappings, target admission or source IDs are enabled.

## Identity and lifecycle

The snapshot requires version 2, the source descriptor SHA and row SHA, plus the existing map/UID/prototype/model/session/creation/revision proof. Canonical target policy is immutable; stale or forged snapshots fail. Existing GS41 execution definitions additionally bind the descriptor SHA. The other 25 definitions remain equal. Old private sealed-template canonical text remains only a historical recipe, not current defense authority.

Registered, field and endurance save identities advance to 58, 59 and 60, respectively, and bind the same descriptor. Old markers are rejected, not migrated. No existing user save is read or rewritten.

Original attack calculations, integer order, defense sampling order, RNG draw counts, source validators, permissions, child/Next behavior and missile timing remain unchanged. Results can legitimately differ because the original source defense differs from the former NEW values; old numerical equality is not asserted.

## Executed bounded validation

Actual Release Host/test build: zero warnings and errors. The pure/new-world test performs 1288 checks, including 29 actual canonical target captures using real package/navigation admission, raw source row proof, signed projection boundaries, wrong-row/cell rejection, old snapshot and missing JSON proof rejection, all 26 standard/endurance definition comparisons, 256 real bounded Lua parameter/formula cases and three new isolated Store save/reopen identities. This is not a full Store cast transaction or native original-GS attribute-getter validation.

JingangRootArithmetic's existing ContractsInHost=true mode compiles against the real new HostSnapshot, zero warnings/errors. Its program requires a prior save, so it was not run. Omitting that existing switch compiles duplicate local ActiveSkills and Host types and failed with 1483 errors; that failure is retained and is not represented as a successful default build. An initial incomplete recovery lacked the project's PinnedLuaQuery source; after exact provider recovery the supported snapshot mode passed.

No game, network listener, original GS executable, old save migration or deployment was run. Client integration and embedded-resource evidence are recorded separately in the validation JSON.

Full client and all three shared wildcard consumers additionally compiled with zero warnings/errors. The client was not run; those three consumers were not run. A separate real Shared audit ran all 52 standard/endurance definitions and observer identities. PEReader verified the 690-byte defense resource and 500-byte prior health resource in Shared and each direct-consumer assembly; seven prior client and five prior Shared resources stayed byte-identical. The integration checked 2840 exact inputs with no drift. Its source combination is the verified 1915 snapshot plus already-published spacing, final HP r2 and published initial-write helper, then this candidate, not a fresh full-main checkout.
