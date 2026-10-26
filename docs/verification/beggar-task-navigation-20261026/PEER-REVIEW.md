# Bawang/Liuhe static reads, ordinary task variables and navigation radius

Bounded independent source review, 2026-10-26. **No remaining review blocker found.** Scope is six unique production files: four existing skill providers, one task service and one Shared method. No build, test, service, Lua/GS, gameplay or engine execution was performed by this reviewer.

## Frozen inputs and exact scope

| Input manifest | SHA-256 |
|---|---|
| `task-ordinary-variable-precheck-20261026/manifest.json` | `42d15f91ed2a5e6fcf24abc9898143473180f99d6fb537dddc1f0f916549c5f9` |
| `navigation-spawn-radius-20261026/manifest.json` | `1fad8e6526c47796e94ffb67965429e4ee9c675c634efbcf3c66423fdcaf68c7` |
| `skill-beggar-static-20261026/manifest.json` | `0063ef47ccfc559e9e65bcbb7f3907901f3555161a82f393d6b38af461042a78` |
| `beggar-preflight-v19-20261026/manifest.json` | `3ce2385e496267088e2c59ffc74c5112bff240e254f51640f6777a2be9a7ad53` |

All 25 explicit output hashes, byte counts and supplied Git blobs were checked. Retained preimages, rather than staged shared files, supplied the old baselines.

| Production path | Reviewed output SHA-256 |
|---|---|
| `server-business/Online/StarterStory/StarterStoryService.cs` | `733c53141fdac17e07af1f4eac198c9e2370f164c720d2a5dbe4ad2e5a683069` |
| `shared/NavigationMesh.cs` | `19d3405e214c18429ee1623b41f85c2eca3263eada1faa0e9f4885e365de2d74` |
| `server-business/Online/ActiveSkills/BawangSourceConfig.cs` | `7cb61be045e9a699c49e7c8efd905863efcbfb8566b4e0558c36fabf5d79a0a2` |
| `server-business/Online/ActiveSkills/BawangSource.cs` | `38a3a8a03b80726d356a73044fa3ac11a4ae385d4fb918888932d8e9def2706f` |
| `server-business/Online/ActiveSkills/LiuheSourceConfig.cs` | `071afddb101d9a1899436f08235b8564b2e058be3a641b08a8f1ecd68c7086e5` |
| `server-business/Online/ActiveSkills/LiuheSource.cs` | `c92d0687273169f01758a8f8b7331d0cebecbe4a38d72d7e2cb9a8f12c80d3eb` |

## Ordinary task variable precheck

The required predecessor is the Item → chain → cash sequence, ending at service SHA-256 `9a666deecfd1f32085d735b55560ee550b8a7cd6083a11e7f79a5919e6807d78`. Removing the new helper and reversing its two call-site insertions restores that whole preimage exactly. The five unchanged action/compiler/validator/MobileV2/admission dependencies match their recorded hashes.

Only ordinary tasks 261–263 with non-null action lists enter the new projection. MobileV2 exits through its existing branch; later task handlers and null-action behavior remain unchanged. Tv3359 and Tv3378 are projected into local Int64 values in action order with the same checked addition or assignment as `ApplySourceActions`. Only final signed Int32 bounds are checked; no temporary value is silently clamped and no input flag is reset. The unchanged source compiler still admits only its existing keys and nonnegative Int32 operands. Synthetic negative helper inputs in component checks do not expand that compiler admission.

For an otherwise valid ordinary state, accepting adds one active task, so final 3359 must be its original value plus one. Finishing exchanges active for completed, so final 3359 must be unchanged. This matches `ValidatePlayer`'s completed-plus-active invariant. The 3378 zero requirement applies only without StarterTown and when263 is becoming, or already is, active/completed. Before that transition, valid signed Int32 flag values remain permitted.

Both prechecks run after every existing ordinary error, including Item capacity; the earlier cash, contact, source conditions, reserve and counter guards retain priority. They precede `Execute` cloning/staging and are included in its existing precommit recheck. Failures return the documented variable-domain, progress-order or partial 3378 codes rather than repairing a proposed state. Default six source phases and unchanged MobileV2/later-handler behavior are recorded component evidence, not service executions performed here.

## Shared navigation radius

Only `SampleSpawnPoints` changes. The retained preimage Git blob is `bf2bebbfcdc1c2b5bf16735f32943c094721c298`. A bounded search of the current server-business, client and Shared C# trees found the definition but **no production caller**. This is an unused API contract correction, not a demonstrated player-spawn fix or new map admission.

`count <= 0` remains a no-op without radius validation. `count > 1000` keeps first rejection priority. Positive requests require finite, nonnegative, ordered radii; candidates must satisfy inclusive minimum and maximum XZ distance. The existing distance arithmetic subtracts and multiplies in double, avoiding squared-float overflow; finite `float.MaxValue` bounds remain valid. Source component selection, stable distance ordering, 4 m spacing, 2048 attempted candidates and existing FindPath limits remain intact. If no candidate is feasible, the result is empty; it need not contain the requested number of points.

The recorded 23 checks use synthetic convex polygons and portals. They cover both inclusive boundaries, zero/empty annuli, count/error priority, invalid radii, large finite floats and outside-origin behavior. They are pure component evidence, not original-scene or engine acceptance. The recorded isolated Shared build does not substitute for a later combined-client build.

## Existing Bawang107 and Liuhe110 parameter owners

The four production outputs and exact remote preimages were checked. Each wrapper changes only `Read` to `ReadOriginalLiteral`. Each configuration class extracts the old provenance gates and pure compilation blocks without changing their bytes. The legacy VM query/lifetime blocks and the complete identity/native-reader tails remain identical. `return Compile(...)` still evaluates within the original `using var` scope: successful returns and thrown compilation errors still dispose the VM. No legacy VM API was invoked to test this conclusion.

The new entry uses the same original-byte preparation, then obtains the original source catalog maximum, parses literal data and invokes the same private compiler. Bawang retains level-before-ID error priority; Liuhe retains ID-before-level priority. The extra embedded-catalog lookup occurs after those original helper/script checks and can add a catalog-load failure there. Production wrappers retain their earlier raw master-table SHA and exact row verification. Native load/query failures intentionally disappear for the static path, so identical error behavior is not claimed for every former native failure.

Original107 is 1,308 bytes / SHA-256 `db3a057a4d48863b1c859a74333ae2dd119f557c3b4321b9dc30e66ad27373f1`, master physical row 102 / maximum 5. Original110 is 1,322 bytes / `a5d3fc78e3962a625fce3357971c9ed6225e639325852a0a714904863c278ed7`, row 105 / maximum 6. Both script blobs, the 7,016-byte helper, 470,245-byte master, row hashes, script paths and maximum fields match `docs/skill-configuration/beggar-static-v1/source-authority.json`.

Each complete L1 configuration has six ordered records: sub-probability 0, sub-factor 0, persistence 1, MP 4 or MP 5, damage X 180 or X 200, and the existing vertigo PX 15 witness. Damage retains PA 0 / PB 20 / PC 0 / PD 100 / PX 100. The private caches remain original-source-owned and independent of NEW cost files. The literal reader, record constructors and extracted compilers execute no Lua on this path. No state application, child dispatch, higher level or admission is added. Broader unrelated legacy paths are not claimed Lua-free.

The recorded 42 checks exercise full configurations, exact typed results, omitted/changed records, identity/error precedence, private caches and pure factor calculations against a source-linked component. They do not execute Resolve, RNG, Cast/Tick, replay, native Lua or state application.

## V19 closure and remaining integration evidence

V19 explicitly depends on **revised** V18 manifest `8aff2ee827f98ce8f93791ede6ec38a4950c1e45fca3b5d329e2a361ee3589ba` and expected hash `f5ebadacdeaaca43fe2de981d1f0a858137867455562afb50240d784223b42ae`. The base runner matches that predecessor exactly. Its 101 source pins are preserved; six new pins bind the four production files and two scripts. Two deployment seals and two full configuration/typed observations match the source authority.

The already pinned `SourceDamageLifeParameters`, `TumoSourceConfig` record definitions, `SourceSkillLiteralReader` and `SourceSkillConfiguration` were independently matched to actual bytes and predecessor pins. Helper and master deployment seals already exist. There is no omitted new typed-compiler dependency analogous to the corrected V18 issue.

Expected V19 SHA-256 is `f296dca85f289dca8494b3e4b286aa95fba6ba1a2593d7f86dd15e55547e8e1b`, with 107 reviewed sources / 43 resources / 29 runtime sources and 26 unchanged cost rows. Intended output is 98 lines, preserving 95 prior non-checkpoint lines. Its explicit raw-byte protection list covers the new pins and expected manifest. Task and navigation files do not intersect the active reviewed-source pin set.

Actual integrated Host/PDB, combined-client compilation, V19 run and checkout-byte preservation remain separate parent evidence. This review does not pre-accept those pending results or any gameplay, network or engine behavior.
