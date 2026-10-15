# Remote82 retains independent Smooth state

Original AppGame.SpawnGameObject975–992 refreshes the existing non-Hero object. Locatable.ReadFromCreatePacket60–65 replaces net position/direction; Unit199–212 reads PathMove; Player60–84 then reads PlayerNav. None calls Smooth.Abort. SmoothMove56–79 retains its stop target and captured max(slot9,distance/.3), while103–120 retains sync scale/remaining adjustment time. Normal path advancement reads current slot9 each frame, so a later84/82 changes base speed without recomputing the captured correction scale or stop speed.

The remote-only refresh branch now carries those independent correction values across82, replacing the path points/cursor/turn and raw attributes from the new packet. Stop correction starts from the newly received position. Idle remote path state does not consume pending sync time, matching UnitController's moving/turning update gate. Entry/creation identity is preserved only for refresh;83 followed by the same GUID creates a fresh object with no inherited correction. NPC's existing explicit replacement policy and local Hero logic are unchanged.

Original48 directly indexes points[count-start]; out-of-window counts are not safely consumable. The current finite rejection remains; no clamp/noop/epoch interpretation is introduced. Existing unsupported post-stop/no-path48 remains outside the finite domain.

Validation: driver7751 naturally exited0; Debug compilation reported0warnings/0errors and all8targeted state checks passed. No new sender, timer, rendered-engine or full original callback claim. Logs and source receipts stay local.
