# Map pending resize: deactivation retires interrupted holds

Candidate: 65 component checks passed across six native keyboard/window-resize/control-focus scenarios. Normal held Enter and unrelated notification retain the deferred layout; normal key release completes it; application, window and repeated deactivation notifications allow completion once editing focus is released. Movement/NPC/portal event counters are all zero. Focus itself continues to defer rebuilding.

This repairs a confirmed component path: native Enter down, real resize, explicitly injected ApplicationFocusOut without KeyUp, then control focus transfer previously left the pending layout blocked. Notifications are injected through Node.Notification, not real OS switching. No claim is made that an OS necessarily drops KeyUp, nor that full Main, screenshots, server dispatch or all popup/touch combinations passed.

Production scope is only the original focus-out branch in ConfiguredWorldMapView.PointWalk.cs: retire the three resize-hold records and queue the existing generation/focus/popup-fenced deferred path. Existing location-generation retirement, point-walk, map-drag, route permissions and request dispatch are unchanged. Mouse/touch hold clear is included, but six runtime scenarios specifically use Enter, not synthetic touch presses.

## Every attempt retained

- first-01: compilation failed CS1503, long notification constant to int. Godot never ran. No resource stop.
- fixed01: only checked int conversion; original production closure. 37 preliminary checks then recorded rebuiltAfterFocusLoss=false with zero requests; the subsequent expected-behavior assertion failed. PE/PDB and inputs preserved. 5.52s, group410304KiB/process259728KiB.
- candidate: one override partial plus expanded six-scenario Probe, 65 checks PASS. 7.53s, group407256KiB/process255656KiB, peak3,018,752B allocated. 0 build warnings/errors; unchanged source/asset verification before and after. Lock independently reacquired and released.

Original shared-lock guard stayed60s/group768MiB/process512MiB/32MiB cumulative target; preflight2415919104B, stop2281701376B, retained floor2GiB. No retry after a resource limit, deletion or relaxed threshold.

## Reproduction and publication boundary

The exact tested project has absolute source paths and intentionally references the matching cloud toolchain and previously verified donor assets. It is evidence, not a portable clean-clone runner. The32 original production source bytes are independently frozen under source-basis; each baseline and candidate Probe/project/pin manifest is retained. The candidate overrides only PointWalk; all other production sources were byte-identical across the baseline and candidate. After integrating the production patch, the original baseline source paths no longer match; restore/retarget a separate verified fixture before rerunning. Never rerun these failed historical targets in place or drop their evidence.

No binaries, assets, credentials, player saves or runtime caches are in the publish whitelist. Binary SHA identities are recorded; local compiled artifacts remain preserved. Logs contain build paths and test details. Whitelist authorizes only the listed source/test/evidence range, not unrelated current worktree files. Production integration remains coordinator-owned.
