# Fixed client placeholder integration

The client now separates a nullable real GS-to-client visual binding from the independently pinned presentation descriptor. Empty mappings use exactly the declared client placeholder policy. Explicit mapped records retain scope verification; mismatched mapping, policy, evidence, record or resource pins are rejected rather than silently replaced.

Seven client production paths and two pure test paths are frozen in CODE_MANIFEST.json. The companion shared origin/placeholder contract must ship atomically. This is not a standalone backwards-incompatible replacement for the shared parser.

Verification:
- Full client Release build: 0 warnings, 0 errors, SDK 8.0.426 / Godot.NET.Sdk 4.6.3.
- Unmodified legacy SourceFixedSharedVisual regression: 13 checks pass.
- New SourceFixedClientPlaceholder: 149 checks pass. The actual prepared GS100 fixture contains 38 source records and 20 templates; every binding is deliberately empty and all display through the one pinned placeholder. Only transport UIDs/generation are synthetic. Source coordinates, names, initialization, and origin identities remain unchanged.
- Explicit synthetic mapped-v2 catalog mutations cover real-binding distinction, wrong scope and anti-downgrade behavior. These test fixtures are not new mapping evidence.
- The test loads the actual compiled client assembly and invokes only its read-only VerifySourceCreature routine. Complete pinned assets pass; a corrupted configured buffer and missing configured PNG are rejected. No Godot node, importer, GUI, game, socket or native entity was created.

Build commands (from an assembled checkout containing both frozen code batches):

    dotnet build client/Jianxia2.Client.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
    dotnet build tests/SourceFixedClientPlaceholder/SourceFixedClientPlaceholder.Tests.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false

Run the test DLL with seven arguments: catalog JSON, evidence JSON, externally pinned evidence SHA256, actual prepared fixed public contract, synthetic-wire-instances JSON exported from that real prepared GS plan, actual compiled client DLL, and client project directory containing its original converted assets. The DLL must have its matching real GodotSharp.dll beside it. This assembly is referenced for metadata/type resolution only, not engine execution. Exact successful input hashes and build-source snapshot are in RESULT.json.

A placeholder provides no shop, task, conversation, teleport or pick-type authorization. Existing fixed-entry precedence prevents fallback into legacy UID-based tasks. The fixed shop preview still requires negotiated source origin capability, current owner, generation and creation identity. Missing movement/death presentation stays a local display limitation without gameplay effects.

Full engine import, rendering, cache-hit GPU materials and gameplay acceptance remain unexecuted. Raw original assets are local cloud inputs and are not part of this deliverable.
