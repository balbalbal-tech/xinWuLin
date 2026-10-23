# Explicit NEW CombatTest visual alias (registered, not selected)

侠少棍, GS tuple 0/5/27, weapon.txt line 66, remains the original source identity:
weight 40, level 1, physical 10..20. Its raw-row SHA is
9674c940460b8eb181a90e70a3bb8106afabcc4e15212808f3ee42b1189ca2ee.
The pinned weapon table SHA remains
6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e.

NEW cosmetic substitution only: original donor 水火棍 (0/5/29), Unity item 1009,
model 4226, handType 2 ($youshou), third class 6, wea_stick_4. The original
server/data/unity_items.json (blob af430e263177b0aa520a6ba0f479829a316c7cf4)
proves that donor. It does NOT prove a historical 侠少棍-to-model mapping. The
alias explicitly records this distinction. Donor damage, item rights, source
restrictions and inventory identity are never inherited.

Presentation type 1000001 belongs to the new local CombatTest-only range
1000000..1099999. Ordinary mobile configured types are 900000..999999. The
CombatTestItemSnapshot wire contains source tuple/int fields and long instance,
not a Unity type. This presentation value is not passed through PackItemId or
ordinary mobile equipment wire. Do not infer that all historical source IDs
are below it: client startup must check its actual original registry and mobile
configured registry for collisions, and only CombatTest snapshot lookup may
resolve this alias. Ordinary FindByUnity must not grant access to it.

Shared owns the immutable alias metadata and shape/collision validation. Host
requires the real source tuple/line/file/row pin, exact existing donor binding
and same GS detail. It retains all existing profile and full-source verification.
The matching client must validate donor tuple/name/model/hand/resource/source
third class against its own original registry, preserve sockets, and restrict
this candidate to verified body 1. Actions resolve through the verified donor,
not a caller-selected third-class override. Shared metadata alone is not proof
that those client checks have executed.

This change does NOT add 0/5/27 to configured-equipment.v1.json, alter grants,
change receipt identity, or grant anything. Activation is blocked pending the
matching client integration and selected-item issuance/capacity design. Existing
two configured weapons remain the active set. The added tests prepare source
and rejection checks; they have not been compiled/run here. No gameplay test ran.
