# Original inventory detail resource regression

This native Godot harness references the **actual full built Client DLL**. It does
not compile replacement UI implementations. Run the normal full client build
first, then build `InventoryDetailsHarness.csproj`; its default
`ClientAssemblyDirectory` is `../../client/.godot/mono/temp/bin/Debug`. An explicit
absolute property can select an independently built full client. The assembly
reference closure copies the DLLs from that directory, not the full client assets.

Copy the original files listed in
`docs/qa/inventory-detail-original-assets-20261030.json` from repository `client/`
to this test directory preserving `assets/` paths. These must be independent
copies, not links to the game. The test temporarily deletes/replaces **only its
own LegacyItemTips.json**, restores it in `finally`, and uses real native pointer
input on the original bag and item-tip controls. It is not a Main/TCP/server run.

The controlled inventory goes through real client Activate/Refresh/Receive with
13 explicitly unknown keys and valid fixture scope/digests. This proves read-only
presentation and lifetime behavior, not actual persistence or item permissions.
No equipment/use/grant action is wired. The old product leaves an unassigned
SourcePrefabView after missing detail JSON and logs an engine callback exception.
The new product reads/parses JSON before native allocation, keeps the confirmed
bag visible, reports local failure across render frames, and allows resource
restoration and a same-session retry. Tests also cover repeated clicks, invalid
JSON syntax, detail close, page change, changed owner, and invalid server owner
with the detail resource still missing.

Boundary: this change covers JSON read/UTF8/parse failures only. It does not claim
exception-safe rendering for arbitrary valid-JSON invalid layout shapes, missing
fonts, corrupt textures, or every SourcePrefabView allocation failure. Owner and
protocol checks remain outside the local resource catch.

Use Godot 4.6.3 Mono and .NET 8. Do not import or execute original game binaries.
A clean acceptance requires exit 0 and no engine ERROR/WARNING/leak diagnostics,
not just the PASS line. This harness is development QA, not another user launcher.
