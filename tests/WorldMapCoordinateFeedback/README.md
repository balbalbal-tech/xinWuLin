# NEW read-only coordinate feedback

Editing X/Z after a successful read-only locate now replaces the old success message with an explicit unlocated-draft message and says the existing marker was not updated. Failed explicit locate explains the invalid axis or that axis's calibrated bounds and says the existing marker remains unchanged. A successful result identifies the map ID.

Only presentation messages and existing validation branches change. Projection results, bounds policy, finite-number rejection and explicit-button-only behavior remain. The actual locate/scroll/marker suffix of the UI handler is byte-identical to the baseline. Text callbacks retain current-generation, live-control and exact draft identity gates. No clipboard, focus, viewport restoration, marker restoration, movement, travel or permission changes.

Baseline: 4a5975cb0b8b400b59821e570c4745dffd615749. Program.cs uses the existing tests/WorldMapCoordinateInspect/ProjectionFixture.cs and real coordinate/zoom/catalog sources. Five targeted assertions cover both malformed axes, both out-of-range axes and map identity/unchanged projection on success. No full-client or native UI acceptance is claimed.

Fresh verification: all five assertions passed; compile/run/narrow GodotSharp4.6.3 API compile returned exit0 in1.862s total. All process groups empty, leaders reaped, no timeouts. API library was not executed. Four CS0649 warnings refer only to unassigned owner-facade fields. Source comparison confirms the successful UI locate/scroll/marker suffix is unchanged.
