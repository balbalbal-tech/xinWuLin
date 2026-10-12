# CombatTest source-identity service regression

Status: candidate source prepared, no SDK/build/run performed by its author.

The executable references the actual Host project and its existing friend-assembly API. `DecorateSkill` calls only the shared production `BusinessServer.DecorateCombatTestSkill`; no test-created SourceClientSkillId is supplied. It performs real service/store level60, learn-all, equipment grant, glove equip and travel-out commands, then reads all 26 actual Map105 skill pages. It encodes the original DTOs with WireJson and exports them unchanged.

This is deliberately service-level integration. QA delegates admit one local fixture owner/contact, account creation is local, and NPC membership is a no-op. The existing QaEnvironment State projection receives a narrowly scoped wrapper matching the production field menu. No BusinessServer constructor, network login/writer, TCP, native renderer or actual cast execution is claimed. The consuming native test must keep its synthetic cast events explicitly labeled.

Build with `SourceRoot` set to the final candidate tree containing the shared production decorator. Runtime arguments: SOURCE_ROOT UNIQUE_OUTPUT_DIRECTORY. The output directory must not already exist.

Output contract: manifest.json with schema combat-skill-source-pages-v1, passed/checks/assertions, pages[{opcode,payloadBase64,sha256,file}], movementSession, movementPayloadBase64, movementSha256 and producer.HostAssemblySha256/Mvid. pages/page-XX.reply.json and movement.json preserve those exact payload bytes. The private-test-store subdirectory is a disposable local QA save, not a publication artifact.

Expected positive mappings: 35→11069, 36→11070, 39→11073. The test additionally checks executable-family, level1, glove-mask1, 35/36 unchanged coverage labels and the intentionally unchanged39 legacy coverage label. Old null39 mapping must fail the assertion; a static Coverage string is never accepted as its replacement.
