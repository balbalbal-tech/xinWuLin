# Root magic vectors and a consistent configured-source snapshot

The existing four-root L1 binding now consumes the actual pinned `damage_life` and `state_fetter` records in addition to its four source scalars. A reusable canonical vector reader retains source order A..F,M,X,Y,Z,PA,PB,PC,PD,PX and exposes immutable parsed factors. The root compiler requires exactly one damage record and one state record, each at index 1, and no immediate companion. It does not register effects.

The binding requires both complete source vector strings and the selected factors to equal the existing row before returning source-backed DamageX, DamageProbabilityB/X, StateZ/ProbabilityX and vector strings. All previously unconsumed coefficients therefore remain sealed to the existing shape, not silently admitted. Roots 35/36/38/39 at L1 remain the only callers; child stages and higher levels are unchanged.

## Read consistency

`RuntimeSkillCostSource.ReadConfiguredLevel` now holds one lazy immutable record list per existing configured source/level. Scalar binding, root vector binding and existing Type1 parameter consumers reuse that same list rather than independently opening and parsing the same deployed bytes. The configuration identity is checked on each query; unknown levels retain their rejection. The original source/table/helper pin checks, source domain/path checks, size/hash validation, symlink rejection and literal parsing body are unchanged.

This intentionally defines a process-local read-once snapshot after first successful source verification. Editing source files after first use does not reload records; a new process must verify deployment again. Lazy errors remain fail-closed for the process. No new source resources, copied dependency files, Lua execution or hot-reload interface are introduced. Startup source validation remains unchanged.

## Profile compatibility

All four configured L1 rows and their actual deployed Host outputs were checked against their original source sizes/hashes. The existing Host project already copies `config/runtime-skill-sources/**/*` to build/publish output. All four rows are `server-table-default`; the existing runtime configuration parser requires their source pins to remain the original template pins even under `NEW-test-variant`. Gas-cost variants therefore cannot silently replace these scalar/vector scripts.

Pinned GS source commit remains `5988037fa7f800370581c30c23d3b12a37655a9c`.

| Root L1 | Damage X | Damage PB/PX | State Z/PX |
|---|---:|---:|---:|
| 35 | 95 | 20 / 100 | 1 / 25 |
| 36 | 75 | 20 / 100 | 1 / 25 |
| 38 | 80 | 20 / 100 | 1 / 10 |
| 39 | 70 | 20 / 100 | 1 / 20 |

No cost, clock, owner, target, skill/level admission, RNG call, effect algorithm, saved row value, receipt or policy identity changes. Source vectors are data; parsing them is never execution authority.

## Bounded verification

The standalone integrity project links the actual vector and literal readers without Host or signature stubs, verifies source bytes, compares eight full vectors and twenty selected factors, rejects 36 malformed/extra/missing/reordered/noncanonical cases and checks factor-list immutability. Compile: zero warnings/errors. The unchanged pinned-read core was independently compared to its predecessor. Cumulative Host/cache integration compilation remains a separate parent-coordinated check.

```sh
dotnet run --project tools/root-magic-vector-integrity/RootMagicVectorIntegrity.csproj -c Release -- <repository-root>
```

No gameplay, RNG, Host entry point, listener or Lua/GS execution was performed. Compile/source integrity is not a gameplay-readiness claim.
