# Focused NPC native-seeds query check

This is a thin integration check for the additive `npc --view native-seeds` view.
The producer remains `SourceMonsterTemplateSeeds.ReadTemplate(catalog, exactRowKey)`;
its source/native proof and full corpus checks live in `docs/source-monster-template-seeds/`.
No producer, actor, AI policy, placement reader, lookup rule, source pin or default
view is changed by this integration.

The C# tool loads the existing authenticated NPC bundle and selects only five
exact template rows: physical lines2/13/48 plus two distinct `剑狂` rows129/808.
It directly serializes the existing API result, preserving all five seeds and
all source/unknown/ownership fences. Line2 keeps unsupported text unknown;
line13 keeps AI interval9 at conditional destination`+0xf14` distinct from attack
speed36 at`+0xf18`. Duplicate names do not select a winner or become query keys.

The Python checker compares each complete serialized producer result with both
standalone adapter and unified wrapper output. It also verifies wrong table/row
hashes and missing physical lines remain not-found, display names and placement
origins are rejected as template keys, partial/tampered inputs are integrity
failures, and an absent whole bundle remains unavailable. A real map208 placement
with two source candidates retains both and no winner; `native-seeds` is not
available in the `npc-placement` namespace. Optional baseline comparison proves
all four previous NPC views and both ambiguous-placement views are exactly equal
as parsed JSON. The preceding task `prize-targets` registration is retained.

```sh
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Release -m:1
dotnet build tools/source-configuration-query/HostReader.csproj -c Release -m:1
dotnet build tools/source-configuration-query/native-seeds-check/NativeSeedsQueryCheck.csproj -c Release -m:1
dotnet tools/source-configuration-query/native-seeds-check/bin/Release/net8.0/NativeSeedsQueryCheck.dll /absolute/config /tmp/direct-seeds.json
python tools/source-configuration-query/native-seeds-check/check_query.py /absolute/root /absolute/HostReader.dll /tmp/direct-seeds.json /tmp/query-checks.json [/absolute/baseline-reader.dll]
```

The source mirror used for compilation did not contain the optional NPC bundle.
The already authenticated bundle at `unified-source-configuration-query-20261025/inputs/config`
was copied as 67 regular files into this isolated verification root; the exact
manifest/receipt and complete loader closure were verified. The initial missing
input was not a permission denial or production defect. No inputs or pins were
repaired, fabricated or changed.

These are selected configuration-integrity and output-equivalence checks only.
They do not repeat the producer's whole-corpus scalar checks, call initialization
policies, start a Host, execute original GS/Lua, run gameplay/GPU, select RNG,
observe an actor, issue a cast or grant runtime/AI admission.
