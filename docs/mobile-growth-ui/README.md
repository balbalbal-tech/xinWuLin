# Original mobile role-page manual level-up consumer

## Entry and authority

In the existing equipment-crossmap client, open the retained role/bag form with I or F4. The real `$ManuallevelupBtn` is bound to `TryRequestManualLevelUp`, through the current equipment owner and exact current Hero creation. The request uses the Networking leaf's empty-body original C2S622. Closing, switching panels, retiring a character, leaving, logout, or reconnect invalidates the old control's eligibility. Repeated clicks are separate original intents, never cached success.

The original RoleAttrPageForm.cs668..680 button calls SendManualLevelup(1) without an EXP gate. Lines305..312 send opcode622 with no payload, request SN or success ACK. The restored UI therefore allows a supported live level1 character with EXP0 to request and be refused by the server. It shows `经验不足` from actual current EXP and the explicit finite cost; an admitted local send only adds a truthful queue-admission tooltip. No optimistic level, EXP subtraction, reward, completion spinner, or success event is generated.

`$PresentExpLabel` reads nullable Snapshot.CurrentExperience, `$NeedExpLabel` reads the facade's nullable NextLevelExperienceCost. The HUD `$HeroLevel` and `$lblexp` now also consume CurrentLevel/CurrentExperience, including actual own84 slot4 and own85 slot22 updates. Unknown or retired values display `—`; real zero displays 0. Level2 has no fabricated next cost and no upgrade button admission beyond the supported ceiling.

The original role-page display reads Hero.Exp and tblPalyLevelinfo[Hero.Level].Exp (RoleAttrPageForm.cs336..347). This NEW finite server reconstruction exposes a verified GS level1 cost of10, not a recovered equivalence to the mobile table or slot23. Two inactive retained source rows are explicitly repurposed: `fighting/$FittingLabel` displays actual level, `charm/$CharmLabel` displays request availability. Original fighting/charm semantics remain unsupported. The original button image, collider, EXP labels, and panel resources are retained unchanged.

## Launch

Append `--mobile-manual-level-up true` to both the existing compatible Host and client launch commands. Omitted or explicit false keeps the feature off. Client Parse requires the mobile-decompressed bootstrap world and existing `--mobile-equipment-crossmap-v1` profile; malformed boolean values, unknown variants, and duplicates reject startup. Bounded execution is a Host requirement confirmed by exact requested/accepted authentication, not a new invented client mode flag. The requested setting is passed through the same client factory on initial login and reconnect.

Client setup retains existing prerequisites: `--business-world-profile mobile-decompressed-bootstrap-v1 --mobile-repeated-v1 --mobile-ordinary-creature-v1 --mobile-equipment-crossmap-v1`. This patch does not independently grant EXP or broaden persistence. With a fresh level1/EXP0 save, the first milestone is a real rejected622 and correct values. Positive progression needs the separately implemented actual reward transaction, producer, and finite persistence domain.

## Source and verification boundary

Five modified files were read directly from official main b2ea98054a5fac7c144548275bf6b93fd798506d, with Git blob and SHA256 checked before editing. Source pins are in SOURCE_PINS.json. LegacyRoleBagForm.json on that exact main is blob66f8085426932bd22d2d2027963a49eeefc1eda2 and retains original Assets/Resources/RoleBagForm.prefab from asset commit10997606fbcb870f23762487239e6a5fa9f7db72. It is already published and is not duplicated here.

Focused static checks verify the original controls and sprite, source provenance, live snapshot usage, exact request call, startup/reconnect wiring, null handling, and owner/epoch guards. Production Godot compilation is scheduled by the aggregate worker after the Networking and shared authentication leaves are combined. No scene/click/visual acceptance is claimed by this leaf.
