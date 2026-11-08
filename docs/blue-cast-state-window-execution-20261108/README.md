# Selected definition, state gate and previous-skill window

This restores reached6a1a22..6a1c6d, extending the existing window with its actual earlier definition choice and state gate. The caller has already resolved actor/target, checked level bounds and traversed earlier weapon/target branches. Those prerequisites are NOT implemented or skipped by this API. Returning true only continues6a1c6d; it is not full6a0776 success or cast permission.

The definition is the captured alternative pointer when present, otherwise the original pointer. Failure does not fall back to the other definition. The definition choice repeats before the previous-skill window. The original local copies of the corresponding levels are unused in this reached range and have no exposed managed effect.

At6a1a6c, source4b9eee must be nonzero and current definition+3C nonzero to enter state checks. It reads attributeC1 once, retaining mask3870. Nonzero requested low70 bits require overlap OR observed40; nonzero requested high3800 bits require overlap with NO40 exception. Repeated definition+3C reads are preserved, including mutations between them. After these checks the real existing BlueCastWindow runs against the selected definition and same owner. The4b9eee dependency is explicit; no synthetic player status is assigned by this component.

## Existing producer and real source rows

No new loader was written. Existing NativeSkill701/Recovered_Skill701Bindings already records ID→+08 at6a5a19, FormerSkillID→+4C at6a5d81, and SpecialStateLimit→+3C at6a61dc. Fresh static bytes confirm the FormerSkillID string/address, output+4C and default0. Frozen701 code and resources are unchanged and were not executed.

The original skills table is the existing WalkStep/Resources/skills.gbk.base64 resource embedded as OriginalSkill701Table.base64. The decoded470245bytes hash6a1d93f… is verified before reading three ordinary integer cells. Tests feed their exact source values into the reached selector/state/window composition and use actual BlueCastDeadline on the SAME synthetic owner:

- Source38 and39: FormerSkillID35876 → consumer10-bit slices36,35,0.
- Source42: FormerSkillID38951 → consumer10-bit slices39,38,0.
- All three selected source rows have SpecialStateLimit0.

This resolves those packed values only in THIS consumer context. In addition to packed slices, the consumer accepts previous==definition.ID; previous must still be signed-positive and frame<=deadline. Zero slices do not authorize zero previous. The generic source-relation index retains its original raw values and direct-reference diagnostics unchanged. This does not reverse relation directions, grant skills, prove full runtime readiness, or normalize every relation field.

## Evidence and verification

The fixed ELF hash and587-byte reached range/55-byte producer slice are pinned in source-rows.json. Native code was never executed.314 nonquarantined published snapshot heads/2095 unique relevant C# blobs yielded no address hits for this reached state gate. Snapshot/path limits remain; this is not a claim about all unpublished or renamed equivalents.

20420 checks pass under the unchanged shared lock and120s/1024MiB group/768MiB process guard,3.01seconds, peak305924KiB. Tests exhaust64 state masks×64 observed masks×three identity outcomes, verify low40 exception does not exempt high group, alternate definition without primary reads, live repeated definition reads, and actual source38/39/42 combinations with preceding write/equality/expired window. No Host/Client/VM or full native admission run. Disk2.4GiB free.

The first source projection mistakenly selected the nearby npc701 script resource rather than the table resource; the fixed length assertion rejected it before parsing. Its failure diagnostic is retained. Reading the existing project resource declaration identified the correct table path; the final projection passes exact table hash/length and no script was executed. This was an input selection error, not a guard denial or a relaxed check.

All new publication remains paused pending destination authorization. No push attempted. The smallest remaining integration boundary is the actual actor/target/level and earlier weapon gates in6a0776, not a missing arithmetic conversion.
