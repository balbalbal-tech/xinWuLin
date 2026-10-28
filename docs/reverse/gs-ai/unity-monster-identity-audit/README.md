# GS ↔ Unity2006–2009 identity investigation

## Result

**Four name/level candidates; zero proven cross-build identity joins.** We now
have original GS resource and map-configuration evidence beyond the prior names,
but no explicit conversion table or observed original mobile-server mapping.
Do not enable GS AI or copy GS skill IDs onto Unity actors from this report.

The fixed GS commit is5988037fa7f800370581c30c23d3b12a37655a9c. Five newly read
files were fetched with the GitHub connector, whose base64 represents transcoded
UTF-8, then inverse-GBK verified against exact Git blob identities. No content
from the failed-to-roundtrip worldset input is used. Original GS is never run.
The pinned Unity worlddb SHA53a80b38… was independently decoded this pass using
existing pinned schemas:3376 prototypes, selected4,55 actual spawn records,
4 cover rows and8 model/weapon resource rows.

## Multiple fields compared

|Unity|GS candidate and conditional original key|GS resource|Unity source resource|
|---|---|---|---|
|2006|巴图鲁,97d2b6ad|辽国武将;064b.mesh/064b.Mtl;064_武器长锤|monster_10189;wea_npc_10202_hammer|
|2007|海东青,89274685|突鹰;014.mesh/014a.Mtl|monster_10190|
|2008|辽国捕鹰使者,68898235|辽勇士;038b.mesh/038b.Mtl|monster_10051;knife+box|
|2009|辽国探子,0caf9eb1|剑煞;042.mesh/042b.Mtl;宝剑01|monster_10122;sword|

Each exact GS name is unique in this inspected table and its level matches the
Unity candidate (92/95/97/92). These are strong candidates, not authentication.
The same GS resource category is shared by4/3/7/13 GS templates respectively;
resource reuse is recorded exhaustively in candidate-comparison.json. A similar
hammer/sword or related model name does not make a resource hash or template join.

The GS keys are name-byte hashes recovered previously, not physical row numbers.
None equals any of the3376 decoded Unity charTypeId values. That rejects a literal
same-number join only, not the existence of an unseen conversion.

All four Unity covers use displaySpell11971/level-record11989. Three GS candidate
rows use skill701 with separate level2; 巴图鲁 has701 but blank level and weight.
Do not fill those blanks with2/100 or assume constructor defaults. A shared NPC
attack visual is not proof of skill identity or numerical equivalence.

GS map_search explicitly names 会宁府 at map608, while Unity map_info names it
at93. GS 会宁府.ini describes random respawn types20海东青/20捕鹰/21探子 and
level range90–100; Unity has static source spawn rows13/11/30 plus1巴图鲁, with
float coordinates. These are different record kinds; the differing counts alone
do not prove different final populations. They also cannot prove identical
spawns or a coordinate transform. No GS→Unity transform or spawn identity was found.

Unity source flags for all four include isSensePlayer=true, isSenseCreature=false,
senseRadius6, combatRadius12. This supports a clearly labelled NEW source-config
experiment using the modern data, but does not establish GS vision600→6 units,
GS interval18→milliseconds, or original mobile AI script567–570 semantics.

## Scope searched and limitations

- Fresh complete Git tree metadata: GS settings1694 entries, maps9705 entries,
  scripts9864 entries and data5 entries, each truncated=false.
- Read actual NPC table already pinned, selected NPC resource tables, map search
  already pinned, and newly fetched 会宁府.ini. Relevant path metadata is retained.
- Existing map-source-linkage audit already rejects naive equal map IDs and names
  as mapping authorization. Existing script.bin audit contains907 skills scripts,
  not a discovered server AI567–570 implementation.
- GS maps tree contains523 会宁府 region files. Their payloads were NOT downloaded
  or parsed in this bounded pass. No negative claim about their contained spawns.
- GS data includes maps_s.pak/settings_s.pak; payloads not downloaded/expanded.
- Connector search gave no hits even for known monster_10189, so its zero results
  are explicitly NOT code-absence evidence. Tree-path scans are not whole-file
  semantic searches. We do not claim there is no bridge anywhere in either repo.

## Minimum missing evidence and next useful work

1. Best: original mobile server's creature/template registry or an explicit
   legacy-name-hash→charTypeId conversion table for the matching build, including
   skill and AI bindings. A server-produced roster record can establish a pair
   only when the producer and both IDs are actually evidenced.
2. Alternatively, original resource conversion manifest relating GS model/material
   paths to Unity prefab/mesh GUIDs, plus template mapping. Visual resemblance or
   resource equivalence alone still does not prove gameplay identity.
3. For population/coordinates: decode the matching GS region NPC records and their
   template keys, then prove the map608→93 transformation and spawn correspondence.
   Same map name and a hand-fit coordinate scale are insufficient.
4. Until then, preserve current Unity source identities. A NEW optional proactive
   feature can use its actual isSensePlayer/senseRadius while keeping source/NEW
   behavior explicit and retaining current server-authority checks.

## Precision supplement to earlier decision matrix

The prior brief word "Manhattan" means the recovered **wrap32 abs+sum** operation,
not an unbounded mathematical integer distance; bestDistance starts at65535 and
comparison is strict. No-target Tick reaches search only after ActorVirtual10,
restore/timeout and f08 early-return guards. It is not a claim that every no-target
call searches. Earlier frozen documents remain unchanged; this explicit supplement
should accompany their practical handoff.

No production, Store, Git, old saves or old tests changed. This report's inputs
folder is research intake only and excluded from publication; selected source row
hashes and exact Git provenance suffice for audit. Local parse scripts use those
inputs and the existing pinned worlddb/schema paths. They do not execute game code.
