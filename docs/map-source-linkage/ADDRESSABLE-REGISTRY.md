# Original Addressables registry: exact producer located, bytes still unavailable

No original load-key→physical-scene binding is asserted. All 29 proven original
scene→navigation edges remain valid; they do not supply the separate Addressables key registry.

## Verified consumer and producer

The decompiled `jian2Code` revision `28a9d045635b830e32b03ef55364de13c1c4f6d8` contains:

- `AppState.cs` blob `5a97af62c6f960767a13eb35a145ecf32ee5bd49`, line39: derives
  the loading key with `Path.GetFileNameWithoutExtension(ResourceModel.strFile)`.
- `AddressableManager.cs` blob `a36ff6c328c54cf91a69ab98631f082e4244b13b`,
  `LoadSceneAsync`: passes that supplied scene key directly to `Addressables.LoadSceneAsync`.
- `ResHotfixMgr.cs` blob `4e1392bfd611c7e81515876ca155bf2ecffe5fe5`, lines19,
  28–30,49–108: consumes `/Res/res_version.html`, selects `settings.json`, writes
  those bytes, then calls `CheckForCatalogUpdates`, `UpdateCatalogs`, and enumerates
  the resulting `IResourceLocator.Keys`. This identifies the real registry data producer,
  rather than an inferred scene basename association.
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

## Exact remaining input

Recover the original matching-platform/version `AddressableAssetsData` group/address
records, or the shipped/remote `settings.json` and every referenced catalog (including
hash/version evidence). A catalog must bind each exact ResourceModel loading key to a
scene locator; if it only names a bundle/internal ID, recover the corresponding bundle
container metadata to tie that locator to the verified physical source identity.
A producer index alone does not prove that edge. This is an unavailable-input gap,
not a permission denial. Renderer readiness, activation and the 691 unknown GS bindings
remain unchanged. Twenty retrieved source files were independently Git-blob verified.
