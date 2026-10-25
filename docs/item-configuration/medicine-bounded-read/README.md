# Bounded medicine configuration reads

## Affected callers (three production files)

- ConfiguredMedicineCatalog.Read(name,limit): configured index and archived policy use65536; configured source and original usable.txt use1048576. Existing configured_medicine_size family remains.
- MobileMedicineDefinitionRegistry.ReadIndex:65536, medicine_execution_index_length.
- MobileMedicineDefinitionRegistry.Read source:1048576, medicine_execution_source_length.
- That Read method's original usable.txt comparison copy was previously unbounded. It now uses1048576; initial invalid length retains medicine_legacy_source_sha (these bytes could not match the pinned original SHA anyway).

All now use MedicineConfigurationBytes.Read: one FileStream opened with FileMode.Open/FileAccess.Read/FileShare.Read; capture that handle's Length exactly once, reject outside1..caller maximum, allocate only that bounded length, ReadExactly, then one ReadByte EOF probe. The internal maximum is capped at1048576. No FileInfo precheck or File.ReadAllBytes remains in either affected production catalog.

## Intentional errors and limits

Initial invalid lengths retain each caller's existing error family above. A short read raises `<family>_truncated` with inner EndOfStreamException; extra bytes at the EOF probe raise `<family>_grew`. Other operational I/O exceptions propagate. A failure in the legacy original read still precedes its existing hash comparison. Archived policy ordering remains bounded read, policy SHA check, duplicate-property validation, typed Deserialize, then semantic validation.

This fixes the unbounded-allocation gap between FileInfo.Length and File.ReadAllBytes. It is NOT a full file-system snapshot, path-identity guarantee, or atomic hot reload. Same-length concurrent rewrites are not detected by this reader itself; a growth after the EOF probe is outside that observation. Existing hashes/schema guards retain their original roles. Indexes have no new authenticity claim. No original source bytes/pins, ownership, Stage/grant/replay, schemas or save handling change.

## Focused evidence

Component compilation includes only the actual new reader and a small checker—no Host or resource-tree copies. Three stable sizes1/65536/1048576 pass. Eight initial lower/upper-bound cases reject before data reads and retain their family. Exactly one deterministic growth and one truncation case use a measured MemoryStream seam, proving one Length read and the separate diagnostics without disk races or stress. Production uses FileStream, not the seam fixture.

Four shipping files are read through the real path wrapper and compare byte-for-byte to their original contents:

- configured-supply.v3.json298bytes SHA e38ee7a6797f7867d37749c91544aef7ef3b36a0f6a2ae7089b6154353c9b04c
- NEW-single-percent-policy.v3.json409bytes SHA41c2b921a4fa7566380f1a11d2e87134991ea2fb41faaf6977bd8ab760a007e4
- execution-profiles.v2.json224bytes SHAab4209f977e9bd590c36939aba44e332cde3dc24167c28defbfd761de5b27d5e
- usable.txt115583bytes SHA3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7

No Stage, gameplay, ordinary user save, deployment, original GS/Lua or broad test suite was invoked. Parent owns full integrated compilation. manifest.json lists only2modified catalogs and1new helper with exact preimages; check/preimage-*.cs are historical local evidence excluded from compilation. No earlier packet, ActiveSkills, shared source or Git writes occurred. Exclude local bin/obj/SDK state from publication.

## Portable component supplement — evidence boundary

The recorded run compiled the pure reader source directly with the checker; it did not reference or execute the new integrated Host. Parent Host40a548… compile/PDB evidence is separate and must not be described as this checker run. This supplement only adapts repository paths and adds a source-hash argument; it has NOT been rebuilt or rerun. No new tests/build/services or DLL copies were performed for this supplement.

From repository root:

```sh
dotnet run -c Release --project docs/item-configuration/medicine-bounded-read/Component.Check.csproj -- "$PWD" "9f3af97dd7300c22bd15c565629019871d2c7d170ab8d6977caedecfe3f605fa"
```

For an isolated overlay add `-p:RepositoryRoot=/absolute/repository/root` before `--`. The helper is linked from that root, not copied. Only Program.cs, Component.Check.csproj, README.md and component-evidence.json are supplemental publication content.
