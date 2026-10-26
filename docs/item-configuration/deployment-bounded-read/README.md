# Deployment item configuration bounded reads

Three actual CombatTest item startup configuration reads now budget and allocate against one captured length of the same opened stream:

- `ConfiguredCombatTestItemCatalog`: deployment equipment selection (1..1048576 bytes).
- `ConfiguredConsumableCatalog`: deployment consumable selection (1..1048576 bytes).
- `NewConsumableCooldownPolicy.VerifyDeployment`: NEW cooldown selection (1..4096 bytes).

Only deployment reads change. Embedded assembly resource readers, default selections, source permissions, receipt/save schemas, item effects and gameplay are unchanged. Equipment/consumable previously queried stream Length separately for budget/allocation. Cooldown previously checked FileInfo then reopened with ReadAllBytes. A concurrent growth could evade the allocation budget even though later identity verification would fail.

Each now allocates only the validated captured length, reads exactly that many bytes and probes EOF. Existing equipment/consumable size, EOF and short-read errors remain; cooldown retains `deployment_missing_or_size` and subsequent identity verification, adding explicit `new_consumable_cooldown_deployment_truncated` and `new_consumable_cooldown_deployment_changed` before hashing. Missing-file precheck is preserved; a race after that check may still produce open/read IO errors. This is not a same-length rewrite guarantee, path-identity authentication, or global atomic reload.

## Focused reproducible checks

From repository root:

```sh
python3 tools/item-deployment-read-check/verify-source.py .
dotnet run -c Release --project tools/item-deployment-read-check/ItemDeploymentRead.Check.csproj -- server-business/Online/CombatTestItems/Resources
```

The tool compiles **extracted production read blocks**, replacing only stream acquisition with a deterministic injected Stream. `verify-source.py` checks the slices against repository source before use. This is not a full production-class/Host build or service execution; integrating parent supplies separate Host compile/PDB evidence. No Host binaries/resources are copied, and no service, grant, persistence, Lua or gameplay is executed. Synthetic streams cover one captured Length despite changed subsequent Length, legal min/max, zero/over-budget/Int64.MaxValue rejection before read, one growth and one truncation per reader. Default resource bytes and SHA-256 are compared without parsing/mutating gameplay state.

All three files are outside active V18 reviewed source pins (independently checked by the skill lane). Existing V18 lock and runner are unchanged.
