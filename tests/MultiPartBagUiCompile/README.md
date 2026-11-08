# Independent original-bag UI slice

NewMultiPartSourceBagView is opt-in and binds only an already joined
NewMultiPartSelectedClient. It instantiates the real LegacyRoleBagForm source prefab,
retains its main-bag subtree, disables source operations and hides sample slots,
currencies/shop areas. The explicit projection shows the actual server-owned instance
and location, with Prepare Equip/Unequip, Confirm and Close actions. There is no
Claim button and no inference from schema14 raw inventory keys. Default UI is unchanged.

NewMultiPartBagController fences every displayed action by panel generation and exact
verified root reference. It prevents overlapping actions, requires fresh confirmation,
and cancels a prepared ticket that arrives after the panel was closed. Old button
closures cannot adopt a new panel/root. Closing during an already sent Confirm does
not claim rollback; server/client uncertainty rules remain authoritative.

Compilation includes the actual view, all three actual SourcePrefabView source files,
SourceUiPngInput, SourceScrollRegion.ButtonDrag, the real client/controller and shared
codecs, against the existing validated Client Release dependencies. Only overlay
CS0436 is suppressed; no stubs, removed analyzers or full Client rebuild.

The Store integration test compiles the actual controller and drives it over real
loopback TCP into actual selection authorization, map session and Store transactions.
It tests close-during-prepare cancellation, retired panel callbacks, separate confirm,
and conserved equip/unequip results. This is controller interaction verification,
NOT a claim that native Godot button clicks, rendering/layout, screenshots, focus or
asset loading were executed. The later ../MultiPartBagNative probe now verifies native mouse/button interaction;
pixel appearance and normal client entry remain unverified. The view is not wired into NewConfiguredWorldMain or the lobby.

Build with the unchanged120s/group1024/process768MiB guard:
dotnet build tests/MultiPartBagUiCompile/Test.csproj -m:1
/p:BuildInParallel=false /p:UseSharedCompilation=false
/p:ClientAssemblyDirectory=<validated Client Release DLL directory>

Branch dot/multipart-source-bag-ui-20261108 depends on client protocol638e413ab.

Validation: actual UI/source-prefab build passed with0 warnings/0 errors in4.26s,
group393816/process234392KiB peak, original guard unchanged. Actual controller/TCP/
Store suite passed279 checks in15.29s, group733928/process554748KiB peak, no protection
trigger. This original compilation run did not execute native input; the subsequent
MultiPartBagNative fixture passed19 native checks and2 real Store/cold-reopen checks.
