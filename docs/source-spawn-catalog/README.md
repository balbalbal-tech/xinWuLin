# GS source spawn catalog (read-only)

This NEW bounded adapter catalogs original GS source bytes. It is not a recovered game-world loader and does not create NPCs, enlarge pools, translate to Unity IDs, run AI/Lua, project coordinates, or schedule respawns. No Online/WalkStep caller is changed. Every returned catalog has `Readable=true`, `Activatable=false`, and an explicit activation-blocker list. A parse exception means no readable catalog was produced; a readable catalog may still contain unknown/ambiguous joins and diagnostics.

## Calling and source trust

Reference `server/GS/SourceSpawnCatalog/New.GsSourceSpawnCatalog.csproj` and call `New_GsSpawnCatalogReader.Read(existingImmutableFileSource, gsMapId, revisionLabel, optionalExpectedSha256)`.

The existing `Recovered_GsFileSource` provides exact loose opens, ASCII-lowercase loose retry, then the first matching configured PAK; it does not access the host filesystem. Its existing `Recovered_KapkArchive` provides bounded KAPK decoding. Production references the existing Files project. A standalone test-only `GsFilesSourceRoot` property compiles those two unchanged existing source files directly, avoiding writes/builds in their projects. No duplicate KAPK implementation is introduced.

Every consumed file carries its actual SHA256, length and existing source-origin record. The revision label and origin SourceId are caller labels, NOT an authenticated Git identity. Optional path→SHA256 pins are copied and checked on requested paths; missing pinned paths fail. The caller must authenticate the mount inventory/package bytes and any loose overrides before attributing the catalog to a repository revision. A missing optional region means absent in the supplied snapshot, not proof the full map cannot load. No unrequested path is fetched and no script is opened/executed.

The tests authenticate actual original byte inputs from `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`:

- `data/maps_s.pak`: SHA256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`, Git blob `ef81bca6a2989c585b2456036b11f3bec0ad2337`.
- `maps/map_list.ini`: SHA256 `495d259e88e587948297674aaa9bb00052351a06458aafaf5d7b57cd07148afb`.
- `settings/npcs.txt`: SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`, 699994 bytes, 4952 data rows × 54 columns.
- Replacement old/new tables have the same original blob `99cb3bf35cc0aa4940f6c5656689205aef2df708`, SHA256 `d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7`. The input slice stores old once; tests supply those identical bytes for both paths. If supplied tables differ, native remapping is UNKNOWN: raw candidates remain visible, native joined index/unique template are withheld.

No `priority-maps.json`, derived five-class list, worlddb result, or precomputed fixed-NPC list feeds this parser. Test assertions on expected values do not drive catalog construction.

## Source-proven behavior and retained uncertainty

Original static consumer evidence is tied to derived ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; the original GS was never executed.

- Map list→INI: `0x6db5c2`, NpcSorts read `0x6db71b`; zero returns before DAT open. NpcSort Name/Level/Number reads `0x6db80b/0x6db8e5/0x6db94d`.
- DAT: 12-byte header; each 72-byte record header followed by scriptLength bytes and signed-int16 pointCount × 8 bytes. Header words, raw64/65/66, key/name, script bytes, record offsets/hashes and every int32 x/y anchor are retained. The catalog makes no probability or final spawn-location claim.
- Name join: `initial-spawn.asm`, `0x6dc142` strcmp, `0x6dc14b..14e` overwrites selected index on every hit, `0x6dc170..174` skips on no hit. Thus last match wins. All INI sorts and DAT records remain, including unmatched/duplicate records. Multiple matches and unmatched records get diagnostics.
- Initial anchor selection: caller `0x6dc355..0x6dc35f` passes matched DAT index; `dynamic-points.asm` at `0x6dcad6..0x6dcaf4` reads INI[DAT index].Number. Both the joined index and this Number operand are exposed, separately from the current INI sort's creation-attempt Number. Reordering DAT can change this operand; it is never repaired to the INI index. Out-of-range access is diagnosed with null operand, not emulated.
- Number is the initial creation-attempt loop limit (`0x6dc3dc`), not guaranteed live population or one NPC per anchor. Source attempts are retained even when no name match exists; consumers must not sum them as guaranteed actual creation.
- Template hash: `0x4b306a` / ASCII lowercase helper `0xf64d1c`, signed bytes and uint32 arithmetic. It is NOT the TXT physical line, Unity ID, or a guarantee about every network ID. Unlike filename hashing, it does not normalize slash to backslash. All raw template columns remain inert. The catalog resolves by native hash only when unique; missing/hash-ambiguous lookup does not synthesize the native fallback/default template.
- Source initial level: table column 40 → `template+0x5c` → NPC+0xd6; INI Level operands remain separate. Source respawn delay: column 10 → `template+0x54` → NPC+0x18c0; units are game logic frames. Deadline comparison is strict currentFrame>deadline. No wall-clock seconds are promised.
- Region third directory section: `0x6ce1d1..0x6ce20d`; 12-byte section header then 80-byte fixed record + scriptLength at offset78 (`0x6ce510..0x6ce582`). x/y are at64/68; raw72/74/76 semantics remain UNKNOWN. Native fixed script length>127 differs from dynamic loader and is diagnosed, not replayed. Script raw bytes are retained, including terminators; the displayed string ends at first NUL, matching the appended-NUL consumer contract.
- Region coordinate division `0x6d9afc..0x6d9b21` is truncation toward zero by512/1024, not floor; no client projection is added. Region records are fixed creation attempts, not all ordinary monsters. GS100 NPC-type cell values and GS105 herb-type values remain raw template cells.

Audit artifacts: `native-loader-audit/audit.json` SHA256 `96c5fad94ef316c9a3c65f9ef966caa14b50316957e8bf924370d5921e488d76`; `region-audit.json` SHA256 `bce960ef15329fc23401f10705417d710c0c9712c1ede5f5f276dfde83ccd00d`. They contain finite disassembly, byte hashes and the source-to-consumer derivation. This code does not load those audits at runtime.

## NEW admission restrictions, not claims about native error handling

Strict round-tripping GBK (no Unicode re-encoding change to original strcmp/hash bytes), exact pinned 54-column template schema, CRLF table framing, duplicate INI section/key rejection, NUL-terminated fixed name buffers with zero padding, bounded counts/aggregate sizes, full DAT consumption, valid nonoverlapping region sections and exact fixed-section consumption are fail-closed tooling policies. Native unchecked/truncated/default behavior is not emulated. Negative DAT point count, negative/oversized NPC section count, nonempty short sections and negative creation-attempt Number are unsupported. Opaque DAT/region header words remain raw, not interpreted. All scripts are UNKNOWN or NOT_REFERENCED, even when a source file exists elsewhere.

This first slice establishes the same parser on two source-authenticated maps plus mutations. It is not a claim of successful parsing or runtime support for all GS maps. Other valid native source patterns may need separately evidenced admission changes.

## Verified real inputs and regression scope

- GS100 泉州: zero dynamic sorts, no DAT requested, 540 candidate region paths, 239 absent, 38 fixed records.
- GS105 泉州府西: five dynamic sorts, 351 configured initial attempts, 138 candidate anchors, 255 region paths, 84 absent, ten fixed herb records. Source template HP50/104/2415/144/385; levels2/5/10/9/14; delays540/540/3600/540/540 game frames.
- The same parser consumes edited INI Number/zero counts, unmatched/duplicate INI names, duplicate DAT display names, reordered DAT, more DAT than INI, unknown and duplicate referenced template keys, reordered/full-field template tables and differing replacement tables.
- Fail-closed checks cover missing mandatory files/DAT, invalid GBK/table shape, duplicate INI keys, truncated/trailing DAT, negative point count, oversized count, region bounds/truncated script, changed content pins. Snapshot and returned collection mutation are tested.

Standalone test invocation, requiring only an existing .NET8 SDK and no NuGet packages:

```
DOTNET_CLI_HOME=/a/writable/test-home dotnet run \
  --project tests/GsSourceSpawnCatalog/GsSourceSpawnCatalog.csproj \
  -p:GsFilesSourceRoot=/absolute/baseline/server/GS \
  -- /absolute/original-slice/raw /absolute/original/maps_s.pak
```

Do not copy large packages or original executables into this source slice. Original byte inputs remain external and read-only. The default production ProjectReference chain was additionally built unchanged in an isolated four-project mirror (tests → catalog → Files → Pak), with no GsFilesSourceRoot override. Its actual Files/Pak DLLs ran the same121 assertions successfully. This is not a full Shared/Host/Client build.

Dependency source SHA256 at verification:
- `server/GS/Files/Recovered_GsFileSource.cs`: `824ccd1a8284e4a74b771d466f5858fa8bb501759609da6a4056e2e6c82f52e6`.
- `server/GS/Pak/Recovered_KapkArchive.cs`: `30dcb26ceda531dab4d1dccefe6becfbdc24255ef0b4e56403b81c402c6d7170`.

## Next integration boundary

A production caller may inspect this immutable catalog now, after authenticating inputs. Actual activation requires separately verified map identity/coordinate bridge, unique template-to-runtime contract, display resources, population capacity, native anchor selection and respawn lifecycle, and resolved script policy. None is supplied by this catalog and no boolean can turn activation on. Do not truncate351 attempts to an existing small pool and call it restoration, copy these five classes into a gameplay list, or substitute NEW test layouts for source coordinates.

Final verification: both linked-source isolation and unchanged default ProjectReference modes PASS121 assertions; .NET8.0.415, warnings treated as errors. The default graph serial build (`-m:1 -nodeReuse:false`) completed with0 warnings/errors. Runtime host tracing confirmed external Recovered.GsFiles.dll and Recovered.GsPak.dll resolution; DLL/PDB and unchanged input hashes are recorded in the accompanying verification result. An initial parallel invocation failed without a compiler diagnostic; retry used unchanged sources and serial scheduling, not project edits. Full integration build was not run.
