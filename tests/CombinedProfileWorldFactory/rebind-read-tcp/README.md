# Optional schema18 selected descriptor TCP route

Dependencies:396d83f5a authenticated local read gate plus NPC fixed e1156f42 full-chain rebind tests (production remains8641). This slice changes no Store/profile policy and registers no default handler.

Reserved63138/63139 carry strictly canonical, bounded JSON descriptor requests/replies. They are NOT login or equipment opcodes. Trusted server composition must first establish authentication and select the actual root on this exact Stream. The route owns the selected read gate and stream, permits only one reader, rechecks the current selection after awaiting a frame, checks exact session identity/character/revision/hash and strictly increasing request IDs, and has a15-second frame deadline. EOF, malformed or out-of-scope frames close the stream and actual Store session. A stream cannot acquire another route owner.

Replies contain actual immutable root descriptor fields; codecs reject any equipment or task execution grant. This is not a task session and cannot be passed to the schema16 equipment route. Schema18 equipment remains disabled. No extra source instance is manufactured.

The component test uses eight real loopback TCP connections and actual schema18 roots: normal, wrong opcode, replay, retired selection, foreign root, wrong identity, mismatched revision and malformed payload. It also checks duplicate/concurrent readers, EOF closure, cold root equality and forbidden reply capabilities. Credentials are checked locally and never transmitted over plaintext TCP. Thus this proves selected read transport, NOT real network login, TLS, account storage, lobby registration, map Join, UI or task execution. Those remain separate work.

Validation:119 checks pass (60 new actual TCP/codec checks plus59 existing local authentication/root lifecycle checks),13.04s, exit0. Group peak663484KiB/process478312KiB; unchanged120s/1024MiB/768MiB guard and shared lock, no trigger. Current Store/Core and route/codec source compiled; no full Host/Client build. The separately inherited NPC full-chain tests were not re-counted as rerun here.
