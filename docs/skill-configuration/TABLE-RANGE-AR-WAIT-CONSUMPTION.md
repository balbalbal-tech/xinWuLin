# Existing provider range, UseAR and missile-wait consumption

Existing Luohan/Jiaye/Weituo/Wenshu/Fuhu providers now populate `UseAr`, `UseRange` and `MissileWaitRaw` from their master-table cells through one shared compiler and closed binding. These values previously appeared only as duplicated row-construction literals. The literals remain an equivalence guard; mismatches fail closed instead of silently changing a supported row.

## Exact bounded domain

| Source IDs | Existing levels | UseAR | Range | Missile wait raw |
|---|---|---|---|---|
| 35 | 1–7 | 1 | 144 | 4 |
| 177 / 178 | 1–7 | 1 / 0 | 96 | 0 |
| 36 | 1 | 1 | 160 | 3 |
| 179 / 180 | 1 | 1 / 0 | 96 | 0 |
| 38 | 1 | 1 | 96 | 3 |
| 182 | 1 | 1 | 96 | 0 |
| 39 | 1 | 1 | 96 | 2 |
| 184 / 185 | 1 | 1 / 0 | 96 | 0 |
| 46 | 1 | 0 | 600 | 18 |

This covers twelve source IDs and thirty existing provider-level combinations. It does not register any new playable skill, level, target or effect. All original provider guards execute before binding, and the binding independently checks the same closed source/level domain.

## Source and precedence

The existing `SourceSkillConfiguration` embedded master catalog and sealed coverage already provide these exact source cells. No extra child script or runtime source path is introduced. The compiler requires the original 61-column layout with `UseAR` at index17, `MissleWaitTime` at index26 and `UseRange` at index39. Values must be canonical nonnegative int32, UseAR must be 0/1 and range must be positive. Blank never silently means zero.

Original GS commit remains `5988037fa7f800370581c30c23d3b12a37655a9c`; skills.txt Git blob `965d2b04a914b5aa486dfa7ddb920beb4487b56d`, SHA-256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`.

Only these three table-owned values are bound. Lua-backed burst/persist/next-skill wait/missile count remain under the existing source scalar path; no master default overwrites a level-script override. Missile wait stays in raw source units, never converted to milliseconds. Existing range/AR use, target fences, clock policy, raw row serialization, save/receipt identities, costs, damage/state algorithms and RNG order remain unchanged. Configured-level source cache is untouched.

## Bounded verification

Standalone production-reader compile passed with zero warnings/errors. The integrity tool verifies the original table's size/hash, decodes its GB18030 header and rows, checks raw-row SHA-256 and complete cell equality with the embedded catalog, and compares all three fields for the twelve IDs to the existing values. It rejects 120 missing/blank/misnamed/noncanonical/out-of-domain inputs. The thirty existing level combinations share those same unchanged table values.

```sh
dotnet run --project tools/skill-table-parameter-integrity/SkillTableParameterIntegrity.csproj -c Release -- <repository-root>
```

Cumulative Host integration compilation is parent-coordinated. No casts, RNG, Host entry point, Lua/GS execution or gameplay testing was performed.
