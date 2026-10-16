# Own Hero stamina / AP snapshot

## Original meanings

Fixed GS5988037fa7f800370581c30c23d3b12a37655a9c static ELF SHA256
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
GetStamina string VA154C567 registers E552AF: current Player resolves its
P178 paired NPC, reads signed Attributes[11] through4D483A, and returns
the scalar without scaling. RestoreStamina string VA154C4C7 registers
E3DE75: same identity path, reads Attributes[10], writes it to[11] through
60ABE0. Thus10 is the full-resource cap,11 its current value. Three complete
FDEs total483 bytes are verified against ELF and pinned in GS_FUNCTIONS.json.
Original GBK script/online/gm_campaign/gm_book.lua lines425-429 calls
RestoreStamina with the explicit comment “恢复玩家的体力（全满）”.

Fixed jian2Code Unit.cs exposes AP=I64[11], MaxAP=I64[12]. MainWindow's
RefreshPhysicalPower reads that pair into myJlSlider and JlLbl, called at
initialization and on property events1011/1012. RoleBasicAttributeForm
also reads AP/MaxAP. The widget abbreviation Jl does not establish that
these values are the life-skill 精力/气力 counters. Those are separate603/607
business snapshots. The correct label for this projection is 体力.
Exact local original source bytes and git-blob hashes are in SOURCE_PINS.json.

## Actual owner and scope

Existing CaptureMetric.Resources.Third/MaxThird directly reads held
Attributes[11]/[10]. StoredMobileMetricResources has required signed int
Third/MaxThird. The existing finite persistence domain is
1<=MaxThird<=1000000 and 0<=Third<=MaxThird. Fresh initialization is explicitly
NEW100/100, while idle migration copies its actual saved values. Cold admission
passes Resources.ToRuntime to the held root. SaveMobileMetric copies actual
Resources into the combined durable record. Portal records retain Resources;
bounded same-root transfer retains the root and its fields.

This candidate extends the already-validated own-Hero resource helper with
the existing finite range check and slots11/12. It reuses the exact current
lease and CaptureMetric snapshot, leaves remote Player82 unchanged, and adds
no live85 or consumption producer. No property names or initial constants in
the stored schema are changed. Static/nonmetric0/0 remains unknown. A valid
0/positiveMax is an empty stamina resource, not unknown.

This is a NEW cross-version snapshot mapping. Original character resource
loading, skill costs and recovery systems are not claimed restored. Host driver29310 naturally exited0: Debug0 warnings/errors and55 actual TCP checks passed. The production file matches mobile-ap-snapshot-consumer-next/source and its BUILD_INPUTS_FIRST. Initial entry, leave/reselection and reconnect compare actual held/store/wire/client MP and AP. Godot UI verification is recorded separately by the paired client batch.
