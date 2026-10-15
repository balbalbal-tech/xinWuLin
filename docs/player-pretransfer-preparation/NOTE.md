# Player pre-transfer preparation leaf

Static source: fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, 4E1E32..4E1F21 and its exact helper branches. No GS binary execution.

Recovered_PlayerPreTransferPreparation.Run4e1e32 reuses the existing live memory interface. It has no Host caller and does not authorize transfer, supply missing fields, or advance checker scheduling.

Source order:
- Seven calls4DCEA8(P,mask,0) with masks80,4000,400,800,100,1,1000. The entire4DCEA8 helper is a fresh P+8720C read/bit clear/write; no other callback. Seven operations remain separate.
- If the argument is nonzero, required synchronous5175F8(P+5FD0,2). The original6406DA caller passes resolved destination world index==1; neither map105 nor map8 implies index1.
- Actual4E3452 reads P+178; nonpositive returnsnull. Positive rereads index, resolves global pointer from1E8E4C8 and NPCpool G+12A9E8, then calls4BB42E. Missing mapping is an error, not syntheticnull.
- For an actual NPC,4F25BE calls5A9398(N,80000,1), then writes N+18D4=1. The flag helper is not a plain OR: kind13 skips flag/attribute operations but still reaches18D4. Other kinds read attribute182 at N+7C8; when nonzero, read oldflags to decide notification on clear→set. Fresh flags are read again for the OR/write. Required609580(N+1C0) follows the write when indicated. Its failure leaves flags committed and prevents18D4.

Only this exact NPC mask/set branch is exposed; generic mask8 has additional business logic and is not claimed. Existing local-queue flags interfaces were abstract provider boundaries, not concrete complete setters; this leaf implements the verified finite helper body rather than treating an empty provider as success.

All three external calls are mandatory typed providers, without no-op defaults. Unknown reads throw. Callback failure preserves prior writes; no rollback. Destination-coordinate validation happens later in6406DA, so these writes can already have occurred even if that validation subsequently fails. Current accepted portal behavior is unchanged.

Tests use explicit spy memory/callbacks to check source ordering, kind13/null cases, dirty notification, and committed prefixes on exceptions. They do not establish a live region, event subsystem, or completed same-server transfer.

Validation: final driver27416 naturally exited0, Debug0 warnings/errors, 12 checks passed. First driver65401 failed to compile a test conditional with untyped integer literals; test-only UL suffix fix, production unchanged, original log retained locally.
