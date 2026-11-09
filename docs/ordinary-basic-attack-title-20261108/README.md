# Correct the ordinary-attack title only

The visible basic-attack bar previously said NEW 徒手 · 非原版技能栏 even when the current ordinary path had an equipped owned training weapon. The existing TrainingDamage.Capture/TrainingDamageBinding path consumes that equipment instance. The title is now the neutral NEW 普通攻击 · 非原版技能栏. It does not guess equipped state, rename a source skill, grant learning, change damage or introduce a skill bar.

The632929fbb tooltip remains byte-for-byte unchanged: partial source formulas and NEW inputs are still explicit; the entry supplies no learned/equipped skills. Only one production string literal changed. Existing static fixture now verifies that its earlier baseline differs ONLY by the previously approved tooltip and this title; it additionally checks neutral wording. Dispatch and source-formula/wire limitations remain checked.

## Latest published duplicate check

Read-only git ls-remote --heads origin returned323 heads. Two pre-existing isolated FEATURE branches were excluded without reading. The314-head approved snapshot was compared with current refs;10 nonquarantined refs changed or were new. Their full locally available ancestry was checked for prohibited4ff798dc6/61e79518c/b704b6387 before reading this exact path. No fetched tree or new branch was created.

The snapshot contained254 heads with one exact-file blob(b23243aa87f78e5e6941af0dc06b3a1bc7df10a3), all with the unarmed title;60 lacked the file. The ten updated heads below all still had the old title. Nine used the same blob; the combat head used eb7e90e9873dfa129a3416ef74c7cadaa339ce87, which contains the earlier tooltip correction but still the old title. Thus no equivalent title fix was found at this exact production path in the observed permitted heads. Renamed equivalents and later remote changes are not covered.

Updated heads inspected:
- cloud/map-entry-reachability-audit-20261108:63dbf8a0d91b4e6a8d6f1ff4521d0fcbb49a463a
- cloud/map-missing-portal-target-audit-20261108:8a3d6a995b398587709efe1320b58781203e60cc
- cloud/map-portal-eligibility-feedback-20261108:52accc0c87b7f9ebf9bf43136153f81d126d1caf
- cloud/map-portal-filter-resize-focus-20261108:b863620bcba2131dfdd6a2a001179c6d99da530c
- cloud/map-route-exhaustive-oracle-20261108:d88c46f71956b3e7c01e2466a3fd25999088b59b
- dot/equipment-invalid-snapshot-gate-20261108:861536df712becab7486a788634b4a2105a81690
- dot/equipment-source-coverage-audit-20261108:835adf4bce65c03d3dc7537e27e6410e0c6b204b
- dot/equipment-source-snapshot-20261108:dae0ce3608d39ea6b5f03dd4a4759a7ce13bb753
- dot/npc-skill-slot-audit-20261108:d231547436119dc3e08f7a6b61feeb9202f91c3e
- task-guide-unified-ui-exchange-20261108:b9c8359ed4754ef7e51717ede4218be1f29d8acc

## Verification limits

Eight static production-text/source contracts passed under the unchanged shared runtime lock and120s/1024MiB group/768MiB process guard,0.25seconds. No Client build, scene, Host, GUI or pixel acceptance was attempted. No new build outputs; available disk before2412285952bytes/after2412277760bytes, above2GiB. Publication is paused; no push attempted. This is only a factual UI text correction, not a combat feature or end-to-end completion.
