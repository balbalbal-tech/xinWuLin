# Ordinary Creature with repeated Hero walking

## Opt-in contract

The new exact profile is `new-mobile-ordinary-creature-repeated-v1`. It combines the existing repeated Hero movement channel with the existing one-Creature ordinary registry. The old `new-mobile-ordinary-creature-v1` stays static and the old repeated-only profile remains unchanged. A distinct fresh save marker is required; no implicit MetricV1→MetricRepeatedV1 migration is performed.

Only two client production files change: the facade permits the ordinary+repeated capability combination and selects its exact authenticated runtime string; Business accepts the two existing flags together. Existing Hero82 initialization,56→57 speed negotiation,47/49 requests, navigation, input, rendering, FIFO writer and retirement logic are reused. No wire fields, ACKs or packet formats are added. Creature projection/registry/adapter are unchanged, including fixed direction/equipment, lifetime -1 and observed age.

## Normal visible launch

With the paired server/client changes built and the existing verified Godot assets/native dependencies available, launch the normal Host executable:

```text
dotnet <repo>/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll --mobile-bootstrap-profile new-mobile-ordinary-creature-repeated-v1 --mobile-bootstrap-projection <repo>/docs/mobile-bootstrap-godot/godot-static-projection.json --business-data <repo>/server-business/ModernLua/data/npc-learning --maps <verified>/maps_s.pak --data-dir <absolute-new-ordinary-repeated-save> --adventure-navigation <repo>/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz --port 9001
```

Use a separate new save directory, not the prior static-profile save. Then start the visible Business scene:

```text
<Godot-mono-4.6.3> --path <repo>/client res://Business/Business.tscn -- --business-world-profile mobile-decompressed-bootstrap-v1 --mobile-ordinary-creature-v1 --mobile-repeated-v1 --business-port 9001
```

Register/login, create the offered male1011 character, select it and enter. Click clear walkable terrain for a bounded repeated path; Space stops. The real NPC remains stationary beside the moving Hero. Existing limits remain: speed4, clear segments up to256 units, no combat, no NPC HP bar, no automatic prediction correction, no new owner-stop ACK. Client prediction and server authority can drift and are not asserted to converge. Creature state is process-owned and resets on server restart. Existing Windows launcher allowlists were not expanded; the supported interface here is the direct executable/scene entry.

## Lifecycle and protocol limits

NPC82 may arrive after the admitted Hero but before56/57; discovery does not wait for movement acknowledgment. Creature83 leaves Hero movement intact.43 freezes/retires movement while retaining the old NPC scope;44 retires both old scopes even for the same instance. EOF/local leave/logout/replacement retire writers and entities. Old operation callbacks cannot terminate a new path. Queued legitimate49 remains ordered before later47; replacing A with B does not invent49(A). Incoming owner49 is still rejected by this bounded repeated profile. Local tokens do not identify delayed old packets on the same wire connection.

## Executed checks

- New synthetic TCP loopback:39 checks each Debug/Release. Shared fixture relocation was followed by a second successful39×2 run. Existing static CanonicalCreatureClient45×2 ran unchanged; its onepath conflict assertion already covered the still-invalid case.
- Synthetic peer with actual Godot:13 checks through the actual MobileUnhandledInput component, camera projection, Hero Actor updates, Space stop, stationary NPC identity/position,43 and EOF. This injects a fixture facade/auth state and is not real login evidence.
- Actual paired Host with actual Godot:19 checks using normal UI authentication/creation/selection methods and actual geometry45. No authentication or selection state injection. Input-handler component click advances both server authority and Hero Actor independently while preserving the NPC Actor and creation. Space stops prediction; capture then observes stopped authority with an empty queue. The pre-leave committed coordinate is saved and compared after reselect, alongside fresh movement ownership and56/57. Existing canonical HP/dead/discovery83 checks also pass.
- Observed X: authority75.316→75.538222→stopped75.760444; prediction75.636. These values are deliberately separate. The stopped+empty-queue observation alone is not a unique49-consumption counter, because natural arrival also stops; the test label mentioning49 is shorthand for the action sequence, not a stronger causal measurement.
- Actual input handler invocation is a component test, not an OS window-event/GUI-interception or manual mouse end-to-end test. No screenshot/pixel claim.
- Godot Debug/ExportRelease:zero warnings/errors. Actual engine and Host both exit0. Synthetic and real engine logs contain zero ERROR/WARNING resource messages.
- Final binding:15 unique PE/PDB pairs,36 identical copies,763 physical documents;2966 Godot-generated virtual documents are checksum metadata, not independently available physical source evidence. Six final evaluated Compile inventories cover664 unique files. Two console evaluations were captured after runtime completion; EVALUATION_SUPPLEMENT explicitly records that later read-only stage and unchanged binary hashes.
- No compiled client mutation campaign was run. Server tests and timing/authority assertions are separately owned and must not be replaced by synthetic-peer evidence.

The source did not change after its initial two-file snapshot. Host QA was strengthened before execution to compare reselect with a pre-leave committed coordinate. No failed runtime/build attempt occurred in this client batch. Final runtime session36191 and the two-inventory evaluation session23579 exited0; SDK ownership was released.

## Publication boundary

This candidate depends on the earlier frozen75-file canonical Creature union, whose source identities are recorded in COMBINED_INPUTS. It does not claim that pending publication succeeded. The paired new server profile changes and these client changes should be treated as one later feature candidate. No Git action was performed by this task, and the earlier75-file package was not modified.
