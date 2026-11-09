# NPC role candidate negotiation, first component layer

Seven-file detached production patch based on main153022. Existing v1 codec and Join source/bytes are unchanged. New roles-v2 independently names Publisher/Verifier, limits6 unique quest-role pairs/4 consistent entity records/60KiB, deterministic order and a distinct source-derived identity domain. It validates original scope and full entity shape via the unchanged v1 codec per row, not by relaxing v1 uniqueness.

Server builder takes each actual binding Publisher and Verifier and cross-checks population identity/prototype/spawn/hash/name/XYZ under the current map-owner gate. Original source roles include1267 verifier100013547=1268 publisher,1268 verifier100013546=1269 publisher, plus distinct1269 verifier100013545. Shared entity does not collapse quest-role provenance.

Existing bool AcceptAsync signature remains; new typed capability overload is explicit. Null/v1 peers work against RolesV2 Host; PublishersV1 Host rejects roles identity. Unknown Host public contract rejects before directory acquisition. Existing Join.NpcIdentity carries exact derived capability; no extra Join field, unsolicited fourthReady or downgrade. Old Level+NPC policy remains in codec/route.

Client roles selection is an explicit method over the real private lobby witness and original one-reader handoff. The expected thirdReady has its own decoder. New RoleSnapshot clones rows/entities and exposes read-only collections; original snapshot/row reference, role/quest, current owner/character/connection/map/epoch are required. Existing v1 getter/coordinator/Actor mount are unchanged and cannot reinterpret role rows. Role provenance is not a one-use Submit capability.

## Actual validation and packaging boundary

81 actual Compile entries include all seven changed/new production files. New role DTO/codec is compiled once into the test assembly; the unique existing Shared ba093232b3f5a71df671d9f96d8e4ecc23b254cdbc748f3baca3f6a1842961e6 supplies unchanged entity/v1 types. Runtime assertions prove the assembly separation/unique Shared and exact newly built Store output. This is source-component and real Host.Open/Serve TLS negotiation verification, NOT a final new Shared distribution/ABI/Host packaging build. No old type was replaced or stubbed, and no restricted target was repackaged.

Seven successful modes total68 checks: roles28; null legacy8; v1 client against roles-enabled Host8; v2 against v1 Host6; wrong identity6; wrong epoch6; duplicate thirdReady6. Positive roles compare every full entity with actual population/binding, exercise the overlapping quest roles, copied snapshot/row and wrong-role rejection, immutable rows, malformed codec role/pair/entity/sort/size, pending exclusion and owner loss. Null Join bytes match legacy shape. This is current-code old-shape compatibility, not an old-DLL runtime ABI claim.

The duplicated thirdReady can complete initial Ready before the duplicate retires the receiver; it is not claimed never to have completed Ready. Missing thirdReady, role+Level combined server execution and full old Level regression were not run in this layer. Level+NPC encode rejection was run and route mutual exclusion statically reviewed. No client task confirmation, Actor/UI choice or verifier approach was added.

All guards unchanged:120s/1024MiB group/768MiB process;2.25GiB startup/2.125GiB early stop/2GiB reserve;12MiB cumulative allocation. Maximum16.57s/533204KiB group/531272KiB process. Final monitored7,704,576B; free2,426,441,728B, lock released. No resource failure. Temporary certificate pin/synthetic isolated account are fixture-only, not production PKI.

roles/legacy/v1 passed before a fixture-only catch correction. disabled-01 correctly rejected the role session but exited134 because the fixture omitted InvalidDataException when awaiting the rejecting server task. Its source/manifest/DLL/PDB/log remain preserved. The correction adds only that expected exception type; all seven production files remain identical. Four negative modes then passed using the corrected fixture. Final manifest distinguishes both fixture revisions; failed execution is not counted as success.

The seven text evidence files and seven-source production patch are the exact local package. No keys, credentials, saves, binary assemblies or unrelated refused work are included. Absolute paths record the cloud inputs, not a portable standalone checkout. Full Shared packaging and actual UI remain explicit future work; no publication was performed.
