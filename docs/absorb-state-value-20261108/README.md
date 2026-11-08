# Reached STATE absorption item value preparation

This implements5c52d6..5c54d2 of complete5c4904 for effect IDs172/173 only. Input is the already-mutated record+44, NOT the original LuaZ. Selector6 values8/9 read receiver attribute4E;10/11 read4F;12/13 read4B. These paths use low32 multiplication by wrap32(100+attribute-stack18), then signed truncation /100. Other selector values instead multiply sign-extended record44 by sign-extended wrap32(100-stack18) in64 bits, divide /100, and store low32. They are observably different at overflow boundaries.

The result prepares a local effect item and does not modify target reserves. Later5c582d copies it to a local;5c5884 invokes710f22 with pointers to value/time; only a nonzero result writes the potentially changed value back at5c58a0 and accepts the item. Duration, registration, activation and their gates remain separate and are not bypassed. This component stops BEFORE that later validation/mutation. It must not be described as a final applied amount.

Tests compare the numerical slice to independent multiply-high/division instruction oracles and verify no reserve mutation occurs during preparation. A separately labelled reached-handler exercise feeds an explicit synthetic accepted value into the already restored reserve producer/consumer/removal owner; it does not claim710f22 or registration executed. The500000 test input is synthetic processed record44, despite matching the original shield Lua's Z numerically. Real script interpolation alone cannot prove equality after prior calls.

Full5c4904 FDE5197bytes is pinned with the exact implemented entry/stop. Complete caller evidence does not claim all its branches are restored. No Host or frozen NPC registration file is changed; no original GS binary is executed.

Validation:13725 checks passed in3.01 seconds, unchanged120s/1024MiB/768MiB guard. The subsequent mutable-finalization evidence is fixed by companion commitb9123666dea094a0602bbd66f9094f8571c15550; this implementation intentionally does not cross that boundary.
