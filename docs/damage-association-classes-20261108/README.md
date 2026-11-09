# Original corpse classification keys feed held damage execution

This finite owned classification map consumes reached NpcTemplateName byte cells and CorpseType integer values. It implements native mode-0 4b306a name hashing (ASCII lowercase only; signed GBK bytes; DWORD wrapping) and the stable-map existence-before-retrieval behavior of 5d716e. An absent key returns signed byte -1 without inserting. Repeated reached assignments replace the classification byte, as the original 95599e record copy does.

The former HeldDamageEntry.SkillId field is renamed ClassificationKey: entry+8 is the native template-name key, not a skill ID. This corrects the API meaning without changing the original classification priority or damage arithmetic.

The original corpse_revival.txt is pinned to Git blob 81fa1b4784d39b491213bea3c47a21a3a383cda2. The test projects its raw GBK/tab cells only after checking the blob, compares all 175 name hashes with independently recovered expected data, obtains 174 distinct keys, then drives the actual existing held-recipient damage component with each of the three original classes. Duplicate source names are not silently considered unique.

Boundaries: this is not the complete 94ca38 loader or all record fields. Raw file cells and explicit finite map state are used; original KTab startup/conversion, native pool lifetimes, live owner binding and full HP behavior are not claimed. Name buffers >=32 bytes are a NEW safe rejection boundary. Test recipients/HP writers remain synthetic. Damage selection deliberately does not import the identity check from the separate cleanup consumer. No Host or frozen registration changes.

Evidence: source-lane sections 168–170 (classification lookup, producer and name keys); the two hash bodies are independently compared against the derived original ELF here. Original source bytes and expected projection are retained unchanged.

Validation: 364 checks passed in 3.26 seconds under the unchanged 120s / 1024 MiB / 768 MiB guard; exit 0, no guard trigger.
