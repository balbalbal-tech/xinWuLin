# 264–267 source-bound next-step plan (read-only)

Pinned input: 0bc20f8dc69ec9a884c7194096eaa58ce5bdfb32. See source-row-proof.json for original resource blob hashes; future-264-267-rows.json quotes those same verified bytes. No production configuration changed.

- 264 and 265 require explicit TaskID 263 completion (conditions297 and804) plus Sex1 / Sex2 (805/806). Do not replace a specified TaskID with previous-task semantics: that would incorrectly require264 for265.
- 266 requires TaskID264 (298); 267 requires TaskID265 (299). Do not replace these with previous ID265/266.
- Both clothing tasks grant action253 新手上衣包 with exactly four arguments 2,96,1,1 plus action246 EXP20. A future compiler must preserve and separately validate that original four-argument Item form; expanding it into an invented eleven-argument equipment grant is not source evidence.
- Jewelry tasks grant action254 新手玉佩 with 0,102,45,1,1,-1,-1,-1,-1,-1,-1 plus EXP20. Before enabling, verify the matching original item definition/table closure and immutable tuple/name/weight/level metadata. The current weapon988 wristguard record cannot stand in for jewelry.
- Add proven semantic NPC role bindings for male clothing, female clothing, and jewelry shops, including source spawn/template/name/map/position evidence. Current enabled yesou/weapons roles do not authorize those shops.
- Extend capability compilation, fresh-profile gender compatibility, receipt replay validation, and negative tests together. Require branch-specific true TaskID completion and source sex semantics. Until all dependencies are evidenced and tested, retain deny reasons.
- Equipping is a location capability only. It neither enables item use nor establishes combat attributes.

No original ELF execution, listener, deployment, old save import, task-bit fabrication, or receipt fabrication is part of this work.
