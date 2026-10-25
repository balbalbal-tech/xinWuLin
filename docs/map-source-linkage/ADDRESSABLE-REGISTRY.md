# Original Addressables registry: boot producer boundary and missing artifact

No original load-key→physical-scene binding is asserted. All 29 proven original
scene→navigation edges remain valid; they do not supply the separate Addressables key registry.

## Verified consumer and legacy catalog-update path

The decompiled `jian2Code` revision `28a9d045635b830e32b03ef55364de13c1c4f6d8` contains:

- `AppState.cs` blob `5a97af62c6f960767a13eb35a145ecf32ee5bd49`, line39: derives
  the loading key with `Path.GetFileNameWithoutExtension(ResourceModel.strFile)`.
- `AddressableManager.cs` blob `a36ff6c328c54cf91a69ab98631f082e4244b13b`,
  `LoadSceneAsync`: passes that supplied scene key directly to `Addressables.LoadSceneAsync`.
- `ResHotfixMgr.cs` blob `4e1392bfd611c7e81515876ca155bf2ecffe5fe5`, lines19,
  28–30,49–108: consumes `/Res/res_version.html`, selects `settings.json`, writes
  those bytes, then calls `CheckForCatalogUpdates`, `UpdateCatalogs`, and enumerates
  the resulting `IResourceLocator.Keys`. This identifies a catalog-update path present in the source, but not necessarily
  the selected boot producer; see the newer evidence below.
- `HotfixMgrBase.cs` blob `5319cc79cdb1fc8be3bf8d150771721c22494e05`, lines19–24,
  78–104: version index rows are `assetName#md5#size`.
- `UpdateMgr1.cs` blob `02ae17a1088b53c56259d1c3ac6d281de2d328da`: hotfix base
  format `{UpdateURL}/jx_hotfix/ver_{hotfixVersion}/Android/`. Its checked-in `UseUpdate`
  is false; this code path is static producer evidence, not a claim a server is operating.

The actual UpdateURL/version and settings/catalog bytes have not been established.
No guessed service URL was requested and no original code was executed.

## Inspected sources and exclusions

At Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`, the complete untruncated
`Assets` root has neither `AddressableAssetsData` nor `StreamingAssets`.
The recursive untruncated trees for `Assets/Resources` (10,568 entries),
`OtherAssets` (1,854), `MonoBehaviour` (1,182), `AssetUse` (4,002), and `Editor` (14)
contain no Addressables catalog/settings/registry path candidate. Also inspected:
`Assets/Scripts` (1,469), `Assets/Plugins` (519), `ProjectSettings` (24), `Packages` (2).
This is a scoped search, not a claim that no original registry exists anywhere.

The `jian2Code` root and all 13 subtrees were enumerated, untruncated (2,037 entries
including directories). No shipped settings/catalog/res_version file or original
`AppStart`/`ResPathBase` producer implementation is present under those paths.
The verified db.zip contains only `hotfix.txt`, `script.bin`, `text.bin`, and `worlddb.bin`
under `db/`; it is not an Addressables build archive.

The Unity reconstruction's `Packages/manifest.json` has no Addressables package.
Its `UnityEngine.AddressableAssets.cs` blob `587502239f9d077311ca1fb7415a6be3edc729c6`
is a shim: `Resources.Load`, no-op locator clearing, and empty catalog update results.
Its `AddressableManager.cs` was already identified as stripped reconstruction.
`Boot/AppStart.cs` reads `StreamingAssets/cfg/appstart.txt`, but that directory is absent
from the pinned tree; default UpdateURL/WebSite strings are empty. These are not original
registry proof and are not substituted for the decompiled original consumer.

`ProjectSettings/EditorBuildSettings.asset` blob
`0865104034db96d8857cb70a5fc075261731188e` contains 44 explicit path/GUID entries;
all 29 materialized scene path/GUID pairs match their actual meta files. This is useful
reconstruction consistency only: EditorBuildSettings has no Addressables key records,
and its `m_configObjects` is empty. No basename match is promoted to original binding.

## Catalog-path input (if that producer is established)

Recover the original matching-platform/version `AddressableAssetsData` group/address
records, or the shipped/remote `settings.json` and every referenced catalog (including
hash/version evidence). A catalog must bind each exact ResourceModel loading key to a
scene locator; if it only names a bundle/internal ID, recover the corresponding bundle
container metadata to tie that locator to the verified physical source identity.
A producer index alone does not prove that edge. This is an unavailable-input gap,
not a permission denial. Renderer readiness, activation and the 691 unknown GS bindings
remain unchanged. Twenty retrieved source files were independently Git-blob verified.

## db.zip and the actually referenced boot producer

The authentic `db/hotfix.txt` is 615 bytes, SHA-256
`4ff5637a1d0893c44ef9bd9c28010886be75d901feecb0b7ffa17d2ad1f94238`.
It names **resource.bytes**, 157,333 bytes, MD5
`b6ec8e2da0f92e4a9b2d43d3200ae74d`; this is a concrete candidate registry artifact,
but its format/content cannot be proven without those bytes. It also identifies
`startgame.bundle` (6,557 bytes, MD5 `88261a856c9b4d48e09a6895fbb7a37a`) and
`Assembly-CSharp.dll.bytes` (3,040,768 bytes, MD5 `2d745ed48b7d4eccee99e85b8025116a`).
None of these three files is in the supplied archive. All three available bin files
match the hotfix manifest's declared MD5 and size exactly.

**The archive uses four comma-separated fields, ending in literal `111`; the legacy
HotfixMgrBase uses three hash-separated fields. No source proof identifies `111`
as a version, and the two formats must not be conflated.**

Original `StartGame.cs`, blob `a2fe8340b24be9798d3159bfd48dbf6f7ab8c721`,
Awake initializes Addressables, then calls custom remote/hotfix bundle setup.
Lines51–68 call `AssetBundleManager.FixAllHotfixBundles(UpdateMgr.Instance.GetAllHotfixResources())`
and set source2 to `UpdateMgr.Instance.GetResourceUrl(bundleName)`. Source9 uses
Google PAD `install_time_pack` and container offset/size. Lines71–82 perform
`UpdateMgr.SilentDependences` and replace completed hotfix sources.
Thus the exact next producer code is **UpdateMgr (not UpdateMgr1), AssetBundleManager,
and their resource.bytes loading schema**. None of UpdateMgr, AssetBundleManager or
Downloader definitions is in the enumerated jian2Code root/all13 subtrees. Do not
replace this absent custom registry with the stripped Unity shim or the older updater.

Data-only inspection used the existing bounded pinned decoder: script.bin expands
to 640,739 bytes and 907 indexed entries; text.bin expands to 3,728 bytes. All worlddb
indexed blocks were decompressed and searched for literal URL/UpdateURL/WebSite/catalog/
settings/resource.bytes indicators; no candidate appeared. This literal scan is not
proof against an unknown encoded string schema. `configure` (6 rows) and
`auto_bundle_dir` (7 rows) additionally decode with exact source schemas, zero unread
bytes and no duplicate keys: they describe gameplay values and resource category
directories, not registry URLs or map key→scene identities. No Lua or DLL was executed.

There is **no authenticated artifact URL to propose** from these inputs. The next
bounded recovery target is the exact hash/size-matched resource.bytes and the missing
custom boot producer assembly/source (or original APK/PAD container holding them),
not a guessed URL. See `db-registry-lead-evidence.json` for all ten manifest entries.
All29 scene witnesses and existing manifests remain unchanged; no readiness/admission.
