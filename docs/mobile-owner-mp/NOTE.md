# Own Hero MP creation snapshot

## Source and units

Fixed GS 5988037fa7f800370581c30c23d3b12a37655a9c, static ELF SHA256
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
The registration table pairs string GetNeili (VA154C547) with E55564 and
GetMaxNeili (VA154C55B) with E5564B. Both resolve the actual Player, its
P+178 NPC pool index, and that NPC's attributes at +1C0. GetNeili reads
index F; GetMaxNeili reads E. Getter4D483A returns signed I32, converted
directly to Lua number without scaling. The enclosed three complete FDEs
have 452 instruction bytes matched against ELF; GS_FUNCTIONS.json pins them.

Original jian2Code Unit.MP and MaxMP read signed I64 slots5 and6. This is a
NEW cross-version absolute-resource projection, not a recovered GS packet.
The original scalar values need no conversion to percent or fixed-point.

## Actual owner, initialization, persistence

Official d8e06cab BusinessStore.MobileMetric.cs blob
745ab62b0b28d47dbdae101d9fe27a3189c51cba defines required Mp/MaxMp fields.
Finite saved profile permits 1<=MaxMp<=1000000 and 0<=Mp<=MaxMp.
Fresh metric enrollment explicitly creates NEW100/100; this does not claim
original character-load restoration. Idle migration copies its actual saved
resource pair. Cold loading passes Resources.ToRuntime into PrepareMetric;
the held root initialization binds these values. CaptureMetric reads the
current held attributes F/E. SaveMobileMetric copies that actual snapshot
into the combined durable record before publication. Portal reconstruction
uses the same saved resources; bounded same-root transfer retains its root.

## Production boundary

Only the own Hero82 call changes to BuildOwnMobileHero. The helper requires
the actual metric profile, validates the exact Player connection/selection
lease before and after CaptureMetric, checks the existing finite range,
then fills slots5/6. Static nonmetric bootstrap keeps its previous unknown
0/0. Remote Player creation keeps calling BuildMobileHero and does not gain
absolute resource disclosure. No new resource owner or initial constant is
introduced by this projection. Initial entry, reselection and reconnect each
receive a fresh snapshot through the existing creation call.

No current enabled resource-consumption producer or new85 update is added.
The client must keep unknown0/0 distinct from valid empty0/positiveMax.
Host driver35032 naturally exited0: Debug build0 warnings/errors and 36 actual TCP checks passed. Both production files match mobile-mp-snapshot-consumer-next/source and BUILD_INPUTS_FIRST inputs. Checks cover initial creation, leave/reselection and reconnect with exact held/store/wire/client resource agreement. Godot UI verification belongs to the paired client batch; this Host result does not claim visual acceptance.
