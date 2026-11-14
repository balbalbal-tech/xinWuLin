# NEW ordinary bag keyboard navigation

The existing ordinary StarterStory bag gains a Tab/Shift-Tab ring over current available item, paging and close controls. Enter uses each existing button callback. The existing primary 30 cells and secondary pages 31–60 / 61–64 remain unchanged. No numeric shortcuts, new use/equip action, item transfer, healing or stacking is added. This is separate from Mobile equipment inspection.

Opening item details removes lower bag keyboard focus. Only the existing return control gains keyboard access in the detail overlay, with its own focus loop. Returning restores the original item control if still current. First Escape closes details; its held-key echoes are consumed instead of closing the bag; release or a new non-echo Escape permits the existing bag-close path. Closing retires the latch and render epoch.

Item/paging callbacks require the current source panel, inventory context, render epoch and valid visible/in-tree source controls. A live details overlay rejects lower-layer item/paging callbacks, not merely their focus. Only detail return and Escape explicitly allow that overlay. Existing use/equip actions retain their original mouse-only focus mode and existing guards. The normal controller input order is unchanged; one early call in StarterStoryInput handles only Escape. No combat numeric input is synthesized.

Source baseline 66a40fba includes locate-last-product and confirmed-stamina quantity budget. Product locating continues to choose/highlight the exact item, and initial keyboard focus does not override a located item.

Validation 2026-11-14: SDK 8.0.428 direct csc /noconfig, official GodotSharp 4.6.3, 512 MiB heap, bounded 45-second window. The exact seven changed Starter UI methods, keyboard partial and Escape gate compiled against explicit outer facades. The single controller call was statically reviewed, not a whole-controller compile. API output was not loaded. Eight API warnings all come from unused/unassigned outer-facade members, none from changed production methods.

A separate pure executable ran the actual StarterBagEscapeGate with the attached Program: first detail close, repeated echo consumption, release/new press reset, retirement and foreign modal. It passed without compilation warnings. All three leaders exited 0, groups empty, 1.560 seconds total; 178 inputs and four production source hashes unchanged. The test can compile with Program.cs and client/UI/StarterBagEscapeGate.cs using ordinary .NET BCL references.

Native Tab/Enter, focus rings, source hit routing, screen layout, actual input dispatch and complete-client integration remain unverified. No Main/Auth/Store/native/network execution occurred.
