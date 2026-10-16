# Own82 cash presentation and original bag labels

The existing explicit metric-resource profile admits only authoritative
Cash==0. ProjectHero retains slot27 as signed I64 and sets nullable Cash
only when that profile is enabled and the actual wire value equals zero.
Unsupported nonzero/negative values remain unknown; no signed/U64 cast,
truncation or inferred balance occurs. Snapshot.CurrentCash follows the
current Hero creation, and empty/retired snapshots contain no balance.

BusinessMain.MobileEquipment passes the current presentation value when
opening and observing the existing mobile bag. The UI keeps its exact
EquipmentState owner check, refreshes on nullable cash changes even without
equipment revision changes, and clears cash on Reset. It accepts only the
same finite zero domain. Unknown shows an em dash. Other currencies remain
unknown. The three original gold/silver/copper labels use integer quotient
and remainder (100 copper per silver,100 silver per gold), a NEW precision
safety choice rather than the original float[] formatting helper.

Official client/assets/ui/source/LegacyRoleBagForm.json at e6480b is blob
66f8085426932bd22d2d2027963a49eeefc1eda2,657315 bytes. A single successful
fetch was byte-verified locally. Its source is original asset commit
10997606fbcb870f23762487239e6a5fa9f7db72, Assets/Resources/RoleBagForm.prefab.
The three labels are active beneath MainBagForm/right/glod; they are not
inside the intentionally hidden moneyPageObj. This resource is already in
the official repository and is not duplicated in this publication.

Validation: Godot driver89001 naturally exited0, Debug build0 warnings/errors; all771 recorded inputs remained byte-identical through compilation. Paired Host driver82584 naturally exited0, Debug0 warnings/errors and74 actual TCP checks passed. The Presentation file matches that actual Host input byte-for-byte. The original bag scene was not run: this is production compilation plus actual network/held-state validation, not complete bag visual acceptance.
No payment, balance mutation, live85 producer or nonzero eligibility is added.
