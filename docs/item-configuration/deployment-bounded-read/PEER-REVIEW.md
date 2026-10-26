# Deployment item readers: bounded peer review

Reviewed on 2026-10-26. **No source-review blocker found.** This review is separate from the five-file static damage / medicine snapshot / task precheck cohort. It does not supply a whole-Host build or execute the recorded component checks.

## Exact snapshot

Input: `item-deployment-bounded-read-20261026/manifest.json`, SHA-256 `ba5839a99eb98e0b050d73c73a047cf57a944be70922e04dee8a3b60565fc653`. All nine explicit output byte counts and SHA-256 values, plus all three retained production preimage hashes, were independently checked.

All production paths are under `server-business/Online/CombatTestItems/`:

| File | Output SHA-256 | Exact preimage Git blob |
|---|---|---|
| `ConfiguredCombatTestItemCatalog.cs` | `72b6f8948ea649a320d373f47fb575ccc7e4da9405f7a6c581af665d700d94ce` | `1f5968f59433ab433bed9a077a4514d933a9d78d` |
| `ConfiguredConsumableCatalog.cs` | `0e61b4f1adb867ebbf34b44e0612faa25aef89993a9089c880c6807b6f6a1ac6` | `649370a9c67867ea37cdc1a9ac76dfcf38a99695` |
| `NewConsumableCooldownPolicy.cs` | `639c68606c63d8c7df76b7574d90e38dcf8180f4a5c6e90881e5541a1f7acd65` | `6edf0872728c1bae97631d02a607809702e539c6` |

## Findings

- Equipment and consumable deployment reads capture a single Length from the same opened stream, check the existing 1..1,048,576-byte budget, then allocate exactly that validated length. Their existing `ReadExactly` and EOF checks remain. The private consumable reader's actual caller still supplies the fixed 1 MiB limit.
- Cooldown deployment reading replaces FileInfo plus a second open with one opened stream, one captured 1..4,096-byte length, bounded allocation, `ReadExactly` and an EOF probe. The validated upper bounds make each Int64-to-Int32 allocation conversion safe; no second Length can control allocation.
- Equipment/consumable preserve existing budget, short-read and growth failures. Cooldown retains `deployment_missing_or_size` and the later deployment identity comparison; truncation now yields `new_consumable_cooldown_deployment_truncated`, and extra bytes yield `new_consumable_cooldown_deployment_changed`, both before hashing. A disappearance after `File.Exists` can still raise the existing family of open/read IO failures. These are intentional failure-path changes, not an assertion of identical errors for concurrent modification.
- Embedded reads, source-row verification, immutable registries, default selections, grants, item effects and saved schemas are outside the diff. Identity checking remains after successful bounded reads. The change does not provide same-length rewrite atomicity, pathname authentication or a globally atomic configuration reload.
- None of the three production files appears in the revised active V18 reviewed-source pins. No V18 lock or raw-byte attribute change is required by this packet.

## Default bytes and evidence limits

The exact deployed resource witnesses were independently hashed from the existing source resources:

| Resource | Bytes | SHA-256 |
|---|---:|---|
| `configured-equipment.v1.json` | 27,189 | `23b8eefcc3eb7164549fbb817cb465a26c5a1b35c4d48bdc54e7edea8ef83d61` |
| `configured-consumables.v1.json` | 5,729 | `f263205a6d0b368456dd3d0ec655e84a866bfd2b9cd088e51893d2e38f738837` |
| `new-consumable-cooldown.v1.json` | 189 | `c4b4817c5eebe170b9eb62229c798e9021dbc71526b2a3162c7b0cfafb261ed5` |

The recorded checker uses extracted production read blocks with deterministic injected Streams. Those slices were independently compared with the exact production blocks; they are not complete production classes or a whole Host. Recorded checks cover single-Length allocation, valid min/max, invalid zero/over-budget/Int64.MaxValue, growth and truncation. The portable checker and its component result are retained evidence, not tests rerun during this review.

No service, grant, save, gameplay, native Lua/GS, network or engine operation was executed. Integrated Host compilation and exact PDB/source correspondence remain separate publication evidence.
