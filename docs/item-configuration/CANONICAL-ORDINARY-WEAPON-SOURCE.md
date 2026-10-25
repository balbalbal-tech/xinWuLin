# Canonical ordinary weapon source

GsWeaponSourceCatalog.Shipping now obtains exact weapon.txt bytes from the authenticated full-item configuration instead of rereading the loose original file. A reusable CanonicalItemSourceBytes helper verifies unique table identity, source SHA256, bounded size, physical row sequence, per-row GB18030 hashes, complete reconstructed CRLF bytes and Git blob. The existing MobileWeaponSourceTemplates.SourceSha256 remains the independent caller pin.

The existing GBK Parse method, row hashing, number/pair bounds, construction template fields, unsupported attached-script/set-bonus checks, uniqueness handling, ordinary weapon fields and direct Load/Parse verification APIs are unchanged. No save identity, item admission, template values, slots, effects or grant policy changes occur. The canonical source is evidence, not a capability grant.

Static source proof reconstructs all 2773 physical rows / 671894 bytes and compares byte-for-byte against the original weapon.txt. SHA256: `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`. Identical bytes feed the identical GBK parser; no encoding-normalization semantic change is introduced.

Verification is actual Host compilation plus PE/PDB linkage and static source-byte parity, not gameplay testing. No Host/listener/GS execution occurs. The helper only supports the existing CRLF item format, with optional final CRLF selected by exact length and hashes; unsupported layouts fail closed. Original files remain packaged for legacy consumers.
