# Full fixed-source task contact candidate configuration

This is authoring evidence only. All 1272 task rows retain their source line and both exact raw NPC-name fields. Every matching fixed source record retains its full origin key, source map ID/revision key, virtual path, source/record hashes, offset/index, template candidates, native coordinates and raw script bytes. Names only locate candidates; they never authorize a contact.

This revision imports the final main inventory (631 strict maps, 3716 fixed records) plus explicitly UNLINKED_SOURCE_RECORDS from the remaining 62 maps (98 fixed records). The complete recovered3814 fixed records enter the candidate lookup. The 62 original geometry/strict-map blockers remain recorded, not silently healed. Candidate sourceLinkStatus distinguishes strict map records and unlinked records; unlinked candidate records keep mapBlocker, no inferred template selection or runtime contact.

A unique name match is still not proven script dispatch or a selectable runtime contact. Every sourceContact is null and automaticBindingAllowed is false. Dynamic monsters/anchors are not fixed NPC contact evidence and are deliberately not converted into contacts. The existing runtime task-map gate is unchanged.

Reproduce against the versioned strict source exporters:

    python tools/source-task-configuration/associate_contacts.py --monster-root config/source-monster-authoring --monster-verifier tools/source-monster-authoring/verify_configuration.py --task-provenance server-business/Online/StarterStory/Resources/source-task-provenance.v1.json.gz --unlinked-file config/source-monster-unlinked/unlinked-components.v1.json.gz --unlinked-receipt config/source-monster-unlinked/unlinked-components.v1.receipt.json --unlinked-verifier tools/source-monster-unlinked/verify_unlinked.py --output config/source-task-authoring/contact-candidates.v1.json.gz

Both strict importers verify encoded/decoded file pins and source-reference integrity before association. The generator checks combined origin uniqueness/count and source-revision equality. Input manifest/receipt hashes are retained in the output. Gzip is deterministic. No runtime consumer treats this candidate document as an allowlist; explicit origin selection and supported runtime semantics remain required.

Integrity result: all1272 tasks, 769 endpoints with candidates,2610 candidate occurrences,512 single-candidate endpoints still not bound. Adding98 unlinked records introduces no additional same-name task endpoint match in this pinned inventory; no task or record was dropped to obtain that result. No GUI/listener/functional test was run.
