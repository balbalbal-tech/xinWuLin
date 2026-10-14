# GS movement terrain probe: finite pure-query candidate

This module recovers the supported branch semantics of 0x6da1f2 and its leaf 0x6cf854. It does not move an NPC, write a world, open a socket, or enable Godot input. Public names and data structures are NEW managed boundaries, not recovered C++ symbol names. The objdump nearest-symbol labels in evidence are not function identifications.

## Provenance

Source ELF: 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

- Probe [0x6da1f2,0x6da482): 656 bytes, SHA256 `fab160c4508e01b873503cd66b24ee20004a10551451685d423a4a6fc644bf5e`.
- Leaf [0x6cf854,0x6cf9a7): 339 bytes, SHA256 `ebba08c1ee7ff23e31a4936af516d0dba1b65f8f60b1eb25f2e255d4b5a55520`.

The exact byte ranges and ASM are copied under `evidence/`; SOURCE_PINS.json pins these and the reused RegionGrid source. Full ELF hash and function file-offset slices were independently checked by reading bytes. The original GS was never executed, emulated, or loaded. Existing RegionGrid.EvaluateStaticBarrier is reused unchanged. The new project references `../RegionGrid/Recovered.GsRegionGrid.csproj`; `GsRegionGridProjectPath` can redirect a private validation dependency copy.

## NEW support domain and ownership

Entry: `Jianxia2.Server.GS.MovementProbe.Recovered_MovementProbe.Probe(ProbeInput, IReadOnlyMovementTerrain)`.

- RegionCount > 0; initial region index in its array.
- Grid X 0..15 and Y 0..31.
- Initial fixed offsets 0..32768, including the upper endpoint.
- Each delta -31744..31744 inclusive. Acceptance is not proof of a legal GS direction/step.
- This domain guarantees no int32 addition overflow and at most one grid crossing per axis and one region crossing per axis. Source loops become bounded single iterations only in this domain.
- Domain violations return NEW InvalidInput with no SourceCode and SourceSite 0.
- Unknown required fields and non-sentinel out-of-array neighbor indices return Unsupported, never guessed 0 or 255.
- Neighbor -1 alone is source return 255.

The terrain provider must supply one stable, serial, read-only snapshot. It must not mutate the world, reenter the query, or perform asynchronous live-network reads. It may return explicit unknowns or throw MovementTerrainUnavailableException if a stable observation cannot be provided; these produce Unsupported at the required read. Arbitrary programmer errors propagate. The query does not detect malicious or undeclared concurrent mutations: stability is a caller obligation. No adapter is supplied by this candidate.

Observed<T>.Unknown uses IsKnown=false; its Value is never interpreted. There is no automatic zero-filled terrain or live occupancy synthesis. Future production adapters must read the actual owned Region, preserve grid-load prior/unknown semantics, and use proven constructor and entry/exit producers. Constructor zero initialization alone does not prove online occupancy remains zero.

## Source ordering and boundaries

0x6da222..0x6da290 adds deltas and normalizes X then Y. At fixed >=32768 this probe crosses a cell. The separately recovered commit 0x5ffd94 uses >32768: do not share its normalizer or silently change this boundary.

Region transitions run -X, +X, -Y, +Y, each using the current region. Offsets are +0x130, +0x140, +0x138, +0x128. X wraps by 16, Y by 32. A corner crossing therefore reads its second neighbor from the X-selected region. Failed normalization has no Target.

The static cell layout is Region+0x170+4*(X*32+Y), X-major. Both byte overlays are Y-major: Region+offset+(Y*16+X). The provider interface documents these distinct layouts; it receives explicit X/Y so it cannot accidentally inherit a shared index from this kernel.

0x6cf8c1 gates the dynamic reads using raw low nibble, before shape math:

- Nonzero static code uses the existing exact shape evaluator and never reads either overlay, even when shape math yields zero.
- Zero static code reads +0x1570 first. Nonzero returns 5 without reading +0x1170.
- Otherwise +0x1170 nonzero returns 4; both zero returns 0.
- Unknown values block only when their branch actually reads them.

Shape2 yields zero above sum32; shape3 below X=Y; shape4 above X=Y; shape5 at sum<=31. Other shapes preserve code. The final probe maps code4 to0 exactly when region/X/Y match the original triple (0x6da453..0x6da471), including static code4. It is not an identity-based ignore-self operation. Code5 is never suppressed.

## Declared differences from native reads

Within a stable snapshot, two static raw loads (0x6cf890/0x6cf8b5) collapse to one interface read. The native neighbor sentinel check and subsequent repeated neighbor load similarly collapse into one observed value per crossing. A side-effecting or unstable provider is outside the NEW contract. Original out-of-range native memory access is not reproduced: the bounded managed query rejects it explicitly. No claim is made outside the declared domain.

SourceResult's Target is normalized diagnostic query state, never a committed position. SourceSite is the deciding instruction: normal final 0x6da478; same-cell suppression 0x6da471; source255 at the matching sentinel return (0x6da2b7/0x6da315/0x6da374/0x6da3d2). Unsupported reads report their field load address; pre-source validation uses zero. Only SourceReturn carries SourceCode. SourceCode is not labeled move-success or path-failure by this module.

## Validation and exclusions

Evidence pins passed read-only verification. Under a root-assigned exclusive SDK gate, the pure module and independently supplied test runner both built in Debug and Release with .NET SDK 8.0.425, empty offline NuGet feeds, serial builds, disabled build servers/shared compilation, and zero warnings/errors. The independent source oracle accepted all 97 cases in both configurations and rejected all 20 tamper-negative mutations. Actual Debug/Release results are byte-identical. No test expectation was changed. See VALIDATION.json for exact tested C#/fixture/dependency bindings, original build logs, historical context and repository-relative offline reproduction commands. The single actual-results.json is the byte-identical Debug/Release output, SHA256 045381aa7e68c9894227001da48926aa6516ac4dd5457ddc58d6ca575842e5af. The release verifier can validate it from packaged function evidence without the full ELF; --elf optionally repeats the stronger full-ELF verification. The SDK gate was released after confirming no dotnet/MSBuild/compiler process remained. These fixture results do not establish a live terrain adapter or full movement closure.

Not included: direction 0x516d81, source float32 distance, blocked-path 0x5e9ea4 search, commit 0x5ffd94, action creation, command/FIFO execution, accepted-frame scheduling, region object occupancy producers, resource binding, mobile56/57, Godot input. These remain separate prerequisites. Existing static world DynamicBarrier Unsupported behavior remains unchanged. The original static Godot publication is untouched.
