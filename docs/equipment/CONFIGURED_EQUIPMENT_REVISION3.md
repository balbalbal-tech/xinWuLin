# Configured equipment revision 3

The only added selection is GS weapon tuple 0/5/27, 侠少棍, exact physical line 66. Its source damage is 10..20 and weight 40, not the donor's 18..36 and 50. Both previous entry blocks remain byte-for-byte unchanged; revision changes from 2 to 3.

Selection SHA256 changes from 565e78625ce88ec11d4b035ce7a9548cbf4a04657a2dbb29603a05d3dfdd62aa to b3c532b7600e7441c1ace4f30a7dc2a79327338fcad3c67e315c8209dc6a2430. The GS weapon file remains 6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e; the exact new row remains 9674c940460b8eb181a90e70a3bb8106afabcc4e15212808f3ee42b1189ca2ee.

Presentation 1000001 is explicitly NEW, borrowing only the verified 水火棍 model/actions. It is not an original historical visual mapping. Existing alias metadata, body compatibility, source verification and item capability mechanisms are unchanged. No new per-item C# production branch is added.

Only the valid male 1011 profile can receive/equip this body1-only alias. Female 10212 is refused for that item; a mixed batch containing it is refused atomically, while individual claims of the existing compatible weapons remain available. Stored incompatible aliases fail Host revalidation. Client body validation remains enabled too.

Use a fresh isolated test character/save for this revision. Existing configured-item receipt identities from revision 2 are incompatible with the new immutable catalog. No save migration, save deletion or compatibility weakening is performed by this change. Deploy the embedded and external selection together.

Tests prepared: source and original two-weapon regressions; active alias binding; male issuance/equip/source stats; female batch/single refusal; other female items still eligible; forged profile save revalidation and stats refusal. Existing Service tests use a real male 1011 fixture and dynamic configured sets, so now cover all selected definitions without a count-two assertion. These C# tests have not been compiled or run. Static byte/pin/model checks do not constitute gameplay acceptance.
