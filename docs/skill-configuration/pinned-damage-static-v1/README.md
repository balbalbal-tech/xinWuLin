# Three existing original damage providers: static reading

This packet changes exactly one reader call in each of `MeihuaSource`, `IndraRootCombatArithmetic`, and `WuyingThreeImpactSource`: `OriginalManaBatch.ReadLevel` becomes `SourceSkillLiteralReader.ReadLevel`. It removes original-script execution from these five **existing** private parameter reads, not from every server startup or aggregate source-validation path.

The live/replay arithmetic callers remain `BusinessStore.MobileBladeRootCombat.cs:581` (Wuying three-impact), `:625` (Meihua), and `:674` (Indra). No consumer arithmetic, actor/weapon/health gate, timing, probability/RNG draw, ownership, cost, receipt, persisted schema or source admission changes. Exact inverse substitutions recover every byte of all three prior files.

## Proven source cohort

All scripts already have independent SHA/length checks before the replaced call, plus the original helper identity and source-catalog maximum. The existing private immutable caches still own production parameters; caller-created records and NEW cost variants cannot replace them. All existing null, ID, helper/script identity, master lookup and typed compiler checks remain in their previous order.

Actual static parsing succeeded for the complete original L1 configurations:

| Source | Existing consumer | Complete records | Existing parameter witness |
|---|---|---:|---|
| 2374 | Meihua | 6 | monster damage A–E200, other damage terms0 |
| 51 | Indra | 4 | damage X180/Z100 |
| 42 | Wuying ordinal1 | 4 | damage X30 |
| 188 | Wuying ordinal2 | 3 | damage X30 |
| 189 | Wuying ordinal3 | 5 | damage X85 |

All retain PA0/PB20/PC0/PD100/PX100 and their existing cap/companion restrictions. `source-authority.json` includes every original byte count, SHA, Git blob, source path, physical master row/hash and full parsed configuration, rather than only the final numbers. Meihua2377 and Wuying190/191 are **family byte seals only**, not new executable parameter observations or independently admitted effects.

The old typed compilers (`SourceDamageMonsterParameters.CompileSingle` and `SourceSingleXzDamageParameters.Compile`) are unchanged and actually ran against the parsed full records. No script format was assumed supported merely because the code compiled. Original helper/default-factor semantics remain those of the existing authenticated literal reader.

## Operational boundary and checks

Native Lua availability/load/query failures intentionally disappear for only these parameter loads. No old VM API was invoked for comparison. The original identity guards precede static parsing; valid sealed inputs produce the same vectors and typed outputs. Parser-specific failures are not represented as preservation of every former native failure. Broader `ValidateOriginalSources` and unrelated legacy readers may still depend on Lua.

The three full changed production files compiled together against frozen pre-change Host `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`: zero warnings/errors. Sixty-seven focused checks cover all five full parses and existing typed compilers, independent original-byte corruption, private-cache equality, 25 pure factor combinations, unchanged Wuying unknown-source rejection, complete family hash validation, and operation with deliberately invalid NEW cost files in the isolated output. This last check proves damage-source independence, **not** acceptance of an invalid runtime cost profile.

No Resolve, RNG, Cast/Tick, replay, gameplay, original Lua/GS or native VM was executed. Full integrated Host/PDB and V18 preflight evidence remain parent-owned.

```sh
dotnet build tools/pinned-damage-static-integrity/PinnedDamageStaticIntegrity.csproj -c Release -m:1 \
  -p:BaselineHostDirectory=/absolute/pre-change-managed-output \
  -p:SourceResourceRoot=/absolute/repository/server-business/Online/CombatSkills/Resources
dotnet tools/pinned-damage-static-integrity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
```

The paired V18 delta is separate from frozen V17: 11 new reviewed pins, eight new deployed family seals and five parameter observations. No historical expected manifest or result is rewritten.
