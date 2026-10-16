# Original named informational callbacks and finite Talk

Fixed GS 5988037fa7f800370581c30c23d3b12a37655a9c. CALLBACK_GRAPH.json pins the unchanged GBK script and actual function lines. Original four unlearned choices are luaLearnLifeSkill, Info, lifeskill_Info and exit_dialog. Info and lifeskill_Info emit zero-choice Say; no source return choice exists. A new actual RPC241 reopens main. LearnNo likewise emits Say0, but this candidate does not bypass the issued learning-confirmation prerequisites to call it.

The real initial level1 branch of luaLearnLifeSkill calls GetLevel, Talk(1,"",text), then returns before skill count and confirmation. A learning confirmation needs actual level>=20, current skill0 and gathering count<6. Those facts must come from live authoritative owners, never test field edits. LearnYes additionally invokes LearnLifeSkill(0,3,1,79,0), then Talk and Msg2Player according to original Lua truthiness. These later mutations are outside this finite callback test.

## Talk source semantics

Talk registration E37EBC calls E3526A for current positive Player and E37AF7. Complete FDE E37AF7..E37EBC is included. The fixed string domain uses count1, empty callback, one text. Original body builder uses `%s%s|` at 154A7D8, permits cumulative raw text length<=2046, and builds PC0x28. This separator belongs to PC framing, not displayed mobile text.

At E37DC4 the empty-callback branch writes P875AC current count0. It then calls 4DCEA8(P,0x80,0), clearing bit80 of actual P8720C. It does not snapshot saved3 or clear current callback bytes. Actual link is read again before sending; Lua returns zero values. Nonempty callbacks take a different count1/strncpy192/snapshot branch, intentionally unsupported here.

The new core method preserves count-store then flags read/modify/write order on the already represented live Player. No shadow flags or default values are introduced. It uses existing actual paired-avatar resolution and source storage. Existing PlayerIssuedSayMenu is reused only as a NEW immutable output capability for the current mobile text projection; it does not invoke Say mutation. Its exact-registry/handle/Player/active-token validation remains in force. Oversize/NUL input is rejected before mutation as an explicit NEW safe finite domain. The fixed caller requires nonzero actual current script identity.

## Test scope

The fresh Host is built from the actual CLI parser result with explicit original-NPC mode and the real realm file. Its constructor performs the real runtime factory, switch and same-scope installation; the fixture does not manually install that first owner. Three small parser checks cover default-off, enabled realm resolution and missing realm refusal. Other historical date scenarios retain the explicit manual same-scope calendar path.

The independent MobileOriginalNpcCallbacks fixture retains the prior actual context scenarios and adds a fresh real role sequence: RPC241 → Info → RPC241 → lifeskill_Info → RPC241 → actual level1 learning rejection → RPC241 → real exit_dialog. It checks displayed text, zero options, same-Player count0, flag80 cleared, replay admission refusal and reusable owner. It does not synthesize a level20 actor or invoke an unissued LearnYes. Combined driver 82195 naturally exited 0 with FINALPASS 117; strict native diagnostics and managed Debug warnings/errors were zero. The five production/fixture files here match the actual npc-original-callback-consumer-next/source inputs recorded by BUILD_INPUTS_FIRST.json. Actual fresh CLI construction, Info and life-skill explanation Say0, the real level1 Talk rejection and final exit passed. No life-skill write or level20 confirmation is claimed.
