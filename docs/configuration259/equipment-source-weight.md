# Original GS weapon import verification and ordinary weight consumer

Baseline: published configuration258, commit c6d566e3c75467945078fa9383f5c78bb7a70291, tree 560e19c41560584c854a14a99b5e5f6aab562212 (publication verified by the integrating parent). Cloud only; no old GS executable, service, scripts or user desktop were run.

## Verified source and authority
Original repository balbalbal-tech/gs, commit5988037fa7f800370581c30c23d3b12a37655a9c, settings/item/weapon.txt. GitHub fetch_file returned blob3b72aac497c8687abc3d743d7547ceb8c5904b3e. Recomputing Git blob SHA1 from the existing exact671894 GBK bytes yields that same object ID. SHA256 is6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e. The connector's base64 content was text-transformed, so it was not imported as raw bytes. This check uses the independently computed local Git object hash against the remote object's metadata.

config/ordinary/weapon-source-provenance.v1.json pins this chain. scripts/verify_weapon_source_provenance.py validates raw-byte count, SHA256, Git blob hash, GBK decoding, exact relevant Chinese column headers and all configured row identities. It is read-only; --source permits checking an independently obtained raw table before copying. It performs no network request and never executes source data. Hash equality proves consistency with the pinned source; it does not authenticate a future modified provenance manifest, which requires review.

Original GS columns (zero-based):0 name,1 genre,2 detail,3 particular,4 weight,6 series,7 maximum durability,9 physical pair,10 magic pair. The generator now verifies these header positions rather than trusting offsets silently. Weight must fit the existing nonnegative Int32 representation. No unit conversion or multiplier is introduced.

## Actual consumer change
The generated MobileWeaponSourceTemplate now carries source Weight. Existing ordinary blade1001, glove1005 and staff1010 definitions use it instead of duplicate literals30/35/30. Their fixed instance indexes, WireGuid generation, source identity, name, grants, save fields, quantity, eligibility, attack reconstruction and owner transaction logic are unchanged. Root extension definitions are untouched. The existing expected-source-SHA lookup still rejects source-version changes; a synthetic changed input does not authorize reinterpretation of old saves.

## Unity display provenance, separate from GS numerical fields
Display icons may use original Unity data, never as a replacement for GS numerical fields. The257 Unity-type/GS-identity bridge is explicit reconstruction adaptation.

The previously absent docs/EquipmentItemIcons/source-contract.json was read from published257 commit93f6c97c5b3b3c3f573acc43bfad0276130c8d6c, verified Git blob dbae8a3cb8f1d16f43febc5817a3cdc5aede0ced. It records Unity client commit28a9d045635b830e32b03ef55364de13c1c4f6d8 and asset commit10997606fbcb870f23762487239e6a5fa9f7db72. Of its24 historical records,17 overlap the current29 icon witnesses and match all fields;7 are not current and12 current rows are outside this particular historical document. Thus this is partial provenance reconciliation, not a new full Unity archive or texture-render validation. No icon mapping is changed here.

## Verification
Python generator/provenance suite:12 tests. Includes column-shift/name rejection, negative/overflow/non-numeric weights, stale GBK bytes, duplicate mapping/ordinal/source identity and old pair semantics.
Actual full BusinessHost build passed with zero warnings/errors;296 checks passed, including reflection of the real ordinary definitions for weights, types and fixed indexes. Isolated weight and physical-source probes each passed271 checks. Isolated source weight30->31 probe compiles regenerated table and asserts changed weight without editing handwritten consumers. Existing physical20;40->21;40 probe remains supported. Synthetic sources are not shipped.

Evidence boundary: the changed-weight probe compiles the pure generated-template test, not a changed-source Host. The296 Host checks validate actual Definition consumers at the unchanged original source version. The offline provenance utility does not independently prove remote commit reachability; remote fetch metadata and local Git blob recomputation established that source link during this task.
