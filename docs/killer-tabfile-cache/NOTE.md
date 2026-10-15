# Original killer tables on the shared TabFile cache

Actual playerloginin construction reaches tree_head → server_allaward → killer_head. The latter lines 18–28 construct eleven KTabFile instances immediately. This adds their exact fixed GS resources to the already published shared cache, preserving reference counts and raw-byte getters. No rewards or other business handlers execute.

The same New_GTaskTabFileCache constructor accepts an optional second verified killer resource directory; existing one-argument callers retain the five-table domain and a killer Load returns zero until the actual directory is supplied. Native callbacks must share this owner across participating VMs. No second independent cache or implicit release on VM closure is introduced.

All eleven resources match Git blobs at GS 5988037fa7f800370581c30c23d3b12a37655a9c. Exact resource bytes and SHA256 are embedded in the finite allowlist. The surname connector projection required reversible CP949 private-use decoding; it was accepted only after the complete original Git blob matched. Source bytes are not replaced by a text projection. Loader/encoding restrictions remain those of the original five-table batch.

This closes the table-provider segment, not complete login VM construction. The northwest mission_head raw source remains unverified and is not included or substituted.

Validation: one Debug build completed with zero warnings/errors. 98 checks passed over all sixteen real tables, repeated references and final unload, including the prior one-argument gtask API. No Lua business handlers executed.

Original killer resource identities:
- settings/task/killer/killer_surname.txt | 796 B | Git 5f521df6e31a786d9447f4e331f33bed1c242a34 | SHA256 4fe46655c62b8f0d4b01d1b65b122314f21ba7273d823db99b99bef5b58366b5
- settings/task/killer/killer_firstname.txt | 842 B | Git 4e57f19331f6400d2b23ac9e57d0b50cedd96095 | SHA256 b7d220cb9ba627faa0aea80af983fbcbddf4fe75cefcf73b198a65be59184767
- settings/task/killer/killer_mode.txt | 605 B | Git e75ce797eb2c4661eb28d4399b249fa1185c6a7f | SHA256 f47208fa870248f9c3e59daaf0a3c134bcd8de03eb692108939d21e72d6bfe78
- settings/task/killer/killer_pos.txt | 12629 B | Git 9209288c1d3691be6eb1de6fce4ba900ff6f331d | SHA256 4cbabd9e54ede019a486362bbdb20ed413235cb676727d3a16ce02087109447f
- settings/task/killer/killer_par_mode.txt | 215 B | Git 6f0605315ea2b937d5b92a3811bb79ded88982f8 | SHA256 9660f7aa446103fa87d3f9e624177aa59083b568df49e3b076f955779eca6bec
- settings/task/killer/award_medicine.txt | 847 B | Git 9e961a8dd0c29c019821ce66327c48633289c8ab | SHA256 c41a9253fd8bbf918363d818294aaaafe47c1b9f710ff3d8d5ba9c6af640872e
- settings/task/killer/killer_top_pos.txt | 4966 B | Git 8b68c874677fe3fa42a086d1134b4aa059691a3d | SHA256 a598840f63b57e4345658ac5e4227e75975986180a14c80dcda46590db539a5f
- settings/task/killer/killer_top_mode.txt | 395 B | Git 910ba22abd35d1e9ad9f63c709febb8aa7ed5b5c | SHA256 f1ca6ee3aed2f53633d979d1e9e0ee116f92e5f88a90873c33c5752da5a6f943
- settings/task/killer/killer_pay.txt | 1447 B | Git 953ff00d927ba3e0c7ceb4898e41d15987a5da3f | SHA256 31a9ca2f778246a48353efb27c117be05d6058413d294a8eccc548c64da8b77f
- settings/task/killer/topkiller_equip.txt | 3899 B | Git 804774e809657924bc2badf902c56e5174e0d8bb | SHA256 8f311174d172ed750d9a768220719bac9c620ef81347259a707d05b04d81093a
- settings/task/killer/pos_trigger_id.txt | 1039 B | Git 30a62d912c5973bedfefac05d428eaa75fc264c2 | SHA256 27fdc99afb1c0ded09b340ec02ccf300d4478db63ba05a9b75a79a8b6da3ae3f
