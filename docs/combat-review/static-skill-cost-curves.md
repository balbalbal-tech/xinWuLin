# Pinned static MP curve audit

This offline tool expands the 18 MP entries in the existing 26-row L1 cost manifest across each original GS table MaxLevel. It does not enable skill levels, casting, learning, damage, or runtime startup configuration. The eight gas/aggregated_qi entries remain a separate table-default mechanism, not an MP interpolation.

## Reproduce

From the repository root, using Python 3.10 or later and the existing committed resources:

```
python3 tools/static_skill_costs.py --manifest config/runtime-skill-costs.json --sources config/runtime-skill-sources > static-cost-audit.json
python3 -m unittest discover -s tests/StaticSkillCosts -v
```

Source baseline: xinWuLin commit b761e6f320a68d0e44b9b3f3cc6c5291931d9bec. Authoritative original GS commit: 5988037fa7f800370581c30c23d3b12a37655a9c. Existing manifest supplies per-source byte lengths, SHA256, Git blob, upstream paths, and exact table-line hashes. All are checked before interpreting data. The manifest itself is also fixed by canonical SHA256 be4f1c3bce68addcb45b3d560d80962013ffed6d9f3b50972cc6f3a93ee67f3c; canonicalization removes only localPath locators and sorts object keys. A caller cannot substitute self-consistent source/table hashes or a claimed GS commit string as authority. New source sets require explicit review of this canonical pin. The full GBK skills table remains authoritative for ID, LvlSetScript and MaxLevel.

The helper script/skill/skillfunctions.lua is additionally fixed to reviewed SHA256 1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818. Changing its semantics requires a new review, not merely new manifest pins. The full settings/skill/skills.txt SHA256 is 6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5. Resource restoration was verified against byte length, SHA256 and Git blob, including lossless UTF8-to-GBK transport recovery where necessary.

## Reviewed semantics and conservative limits

Line returns y2 before division if endpoint values are equal. Otherwise it computes (y2-y1)*(x-x1)/(x2-x1)+y1. Link defaults missing curve functions to Line, extrapolates below/above the endpoint range, and uses the first inclusive interval in range. GetSkillLevelData applies floor to Link for the cost category. The audit reproduces this numeric operation order and restricts requests to 1..MaxLevel; no levels are inferred from a curve endpoint alone.

The parser recognizes only a fixed Include and a single literal SKILL table. Integers, strings, nested tables, named literal fields, ordinary line comments and trailing commas are accepted. No Lua interpreter or subprocess is used. Lua block comments (including --[=[...]=]), calls, expressions, script tails, duplicate fields, explicit curve functions (including Conic), noninteger points, unordered points and unequal duplicate abscissas are blocked rather than guessed. Equal duplicate points support the original one-level constant skills. This is deliberately not a general Lua parser and may reject other valid GS scripts.

## Results and limits

Fresh recovered inputs produce 78 MP skill-level pairs: the existing 18 L1 values match exactly, with 60 additional statically derived higher-level values. Eleven MP skills have MaxLevel greater than one; seven have MaxLevel one. There is no skill-specific value branch. The helper and all 26 source scripts plus the original full table pass identity checks. Eleven test methods cover synthetic syntax rejection, interpolation/floor, piecewise endpoints, extrapolation, equal duplicate points, and legal level bounds. These tests do not execute original Lua and are not a live GS numeric oracle or proof of runtime cast support.
