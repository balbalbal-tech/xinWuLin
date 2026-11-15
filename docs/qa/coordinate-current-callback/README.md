# Current-coordinate fill callback guard

One production source: ConfiguredWorldMapView.CoordinateWalk.cs, before blob 683b7a7cdeb6ad331f73594b5d0ebcb108be553d. The existing Fill current position button still only fills the local X/Z draft; it does not request walking.

The callback now checks the live button, row, input identities, catalog and existing owner/map/render generation. After each Text assignment it rechecks that scope before writing the next control or refreshing. This closes a source-visible continuation window when synchronous TextChanged/focus callbacks retire the controls. Normal same-page TextChanged still updates the draft. No new control, clipboard access, resource input, movement permission or request was added. Existing Refresh internals were not broadly rewritten; this is not a general UI reentry guarantee.

## Actual type compilation
CoordinateCurrentClient-A: 2026-11-15T07:16:52.105170+00:00, 62.270 seconds; compiler exit 0, zero warnings/errors and 12 existing CS9258 informational diagnostics. Complete Client graph: 1676 C# / 1849 pinned inputs. Base is the successfully compiled Grant/UI joint graph; those separately coordinated features are not included in this two-file patch.

INPUTS SHA256: f2aa353cd24d49c2e7f98503d697580d19106572583bce55dafce4a1695c2733

DLL SHA256: 1bc85e20bdcf5b293f3de4ad677602172a2f26f4b4aebf8f7e8348fa5572e654. Inputs remained unchanged and the compiler process group was empty. The compiled output was not executed.

Independent source review passed. Native UI interaction, synchronous native event ordering and visual layout were not exercised. The original window is evidenced in source, not claimed as reproduced in a running client.
