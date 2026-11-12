# Mobile practice skill availability: server display projection

## Change

Three server files append a bounded, versioned informational summary to the existing combat practice Provenance text. The projection distinguishes the validated saved skill39 learning receipt from current connection capability, and explicitly says skill42 learning/casting is not integrated. It is display information only: no learning or casting authority, wire fields, packet limits, resource checks or durable-save rules are added or relaxed. Existing text is preserved; the suffix is omitted when it would exceed the bound.

The adapter requires the existing server gate, saved state, current practice session, registered Player connection, matching character generations and supported level2/Route0 profile. It calls existing receipt validation rather than maintaining a new learned-skill store. Unavailable evidence is not reported as an unlearned skill.

## Verified evidence

A fresh read-only inspection of the prior successful Host compiler artifacts verified their actual SHA256 bytes, PE/PDB linkage, the three exact source-file hashes in the portable PDB, and all 61 public embedded resources against their source bytes. The Host PDB contains 892 source documents. Host compilation did not embed these C# source files as PE resources or PDB EmbeddedSource; source attribution here uses the exact PDB SHA256 document entries and compiler inputs, not a claim of embedded source recovery.

- Host implementation SHA256: dce011b38e7c38858ca9f5442e39d496c0dd2ca17294d41ac9e9a085bee6fd7f
- Host reference SHA256: 989933ec69cc71e970cda25f4d80a20a785cbd322d1df3a4fc909c73d262b01c
- Host PDB SHA256: f3bdaa4a3f2f8055298592a1d17a14c5216bc781bf611515dc0c6f92aaa7535f

The prior pure availability/display/codec run has a successful terminal receipt and 199 recorded checks. Its actual log agrees with the result, and both execution stages exited 0. Fresh inspection matched the helper bytes to that executable's embedded private source resource and linked portable PDB. This is evidence for pure projection and bounded codec behavior, not execution of the real server adapter.

The stored complete comparison to main 686444d947ae7a9864a64b6328fc9718ea262658, freshly confirmed as main during review, has no changes to these three paths since the candidate base. The existing combat practice caller is therefore not overwritten with an older changed version by this package. Recheck if main moves before publication.

## Limits

The real server adapter was compiled but not run. No authenticated connection, real Store lifecycle, durable learn/save/reopen, full Host startup or full Host acceptance was performed. The client UI slice remains incomplete: its corrected entry compiler exited 0, but the subsequent verifier has no terminal outcome, and the planned 74 UI checks have no successful execution result. That interrupted run remains interrupted and is not used as successful proof for this release.

This server-only release does not include client UI changes or promise visible presentation on an unchanged client. It supplies informational server provenance for a later separately validated UI integration. Twelve newly prepared boundary checks are unrun and are excluded from both this package and the 199-check claim. No original-game parity or new skill42 availability is claimed.
