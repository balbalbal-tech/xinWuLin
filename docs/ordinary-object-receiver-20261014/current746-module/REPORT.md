# Current 746 ordinary receiver module revalidation

PASS: unchanged ordinary receiver production sources and original 42 tests rebuilt against all seven direct protocol dependencies at 7460246832a8100bf2bd2fad5d513769e49c72c4. Debug 42/42 and Release 42/42; both build/run processes exited zero, builds report zero warnings/errors. Independent read-only PE/PDB audit verifies four assembly bindings and 21 source documents.

Exactly one direct dependency changed from the frozen original: MobileMovementCodec.cs. Its bytes were compared against the official 746 file readback; the six other direct dependency hashes and both receiver production sources remain unchanged. INPUTS.json records the exact 12-file module input set, not a repeated parent tree. Local validation tree and full official readback remain at ordinary-receiver-current746-validation; the source is recoverable from the named official commit.

STATIC_DEPENDENCY_DRIFT.json is the pre-revalidation static report, deliberately unchanged. Its recommendation for a targeted rebuild is fulfilled by the four build/run logs here. Its statement that original tests used the old baseline remains true; these are additional current746 runs.

Parent Godot client Debug compilation remains the separately documented 4b result. No parent compiler, Godot engine, or adapter run at 746 is claimed. The Stop49 change is identifier/comments only, new receiver sources do not reference the changed field, and the checked two parent call sites use positional false; these are static findings only.

Publication lineage: original 129-file manifest 4a211a8163fe6cbb338bebeb304170f3fc5750632e80e0daad33576ef1820087 remains unchanged. V2 137-file manifest d7e49920ba99a0e81ece233caa14186cf8a13af74236a08866dc85f71142444a also remains unchanged. V3 retains those exact 137 bytesets and adds only this eight-file module evidence appendix (145 total). It introduces no new production code, no dependency overwrite, no retained build binaries or 705-file parent source copy, and no Godot adapter.
