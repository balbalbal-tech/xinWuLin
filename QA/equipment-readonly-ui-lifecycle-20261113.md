# Equipment read-only UI lifecycle regression

- Production changes: **0**.
- Controlled execution: **12 ordered groups, 61 assertions**, csc + managed process both exit 0; 1.843 seconds total.
- Compiler output: no warnings, errors or informational diagnostics.
- Real code: whole inspection UI, display and shared DTO; exact formatter, enum, open getter, Tree and FirstButton spans.
- Collaborators: explicitly fake Godot/Prefab/equipment-state objects. No native objects, resource loading, network or server writes.
- Evidence: four original logs and the original result JSON are byte-preserved. `actual.json` is a compact projection of the original execution receipt with portable artifact names; PLAN and call projections likewise identify their original SHA and fixed public tokens. These three projections are not original bytes. DLL/PDB are not shipped.
- Source baseline: fixed `4a58e6a3d03f4e07eba09ee023925611363aeff3`, not a full build of a later main. Artifact identity is not loaded-memory identity.
- Reproduction recipe only prepares text inputs and commands; it never starts SDK. Saved-evidence validation executes Python only.
- Existing display-only 16 assertions and historical TCP/Auth/Store tests were not rerun in this batch.

The useful coverage is UI wiring across retained references, request/waiting state, scroll updates, tip replacement/closure, stale callbacks, owner/revision changes and tooltip subscriptions. Native signal order, font measurement/rendering, full inventory lifecycle and original Prefab/GetImage behavior remain untested.
